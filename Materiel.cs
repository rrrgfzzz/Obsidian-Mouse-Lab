using System;
using System.IO;
using System.Management;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using System.Text;
using System.Globalization;
using Microsoft.Win32;

namespace TestSouris
{
    internal sealed class Etat
    {
        public string Cpu="Processeur", Gpu="Carte graphique", Memoire="Lecture en cours", Volume="Disque système";
        public double Ucpu=-1, Ugpu=-1, Ram=-1, Disque=-1, Tcpu=-1, Tgpu=-1;
        public string SourceCPU="", SourceGPU="";
        public string Vram="";
        public DateTime Heure;
    }

    internal sealed class Materiel
    {
        [StructLayout(LayoutKind.Sequential)] struct Memoire {public uint cb,pct; public ulong total,libre,a,b,c,d,e; }
        [StructLayout(LayoutKind.Sequential)] struct Carte {public IntPtr dc;public uint h,lo,hi,source;}
        [StructLayout(LayoutKind.Sequential)] struct Requete {public uint h,type;public IntPtr p;public uint taille;}
        [StructLayout(LayoutKind.Sequential, CharSet=CharSet.Unicode)]
        struct Ecran {
            public int cb;
            [MarshalAs(UnmanagedType.ByValTStr,SizeConst=32)]public string nom;
            [MarshalAs(UnmanagedType.ByValTStr,SizeConst=128)]public string description;
            public uint flags;
            [MarshalAs(UnmanagedType.ByValTStr,SizeConst=128)]public string id;
            [MarshalAs(UnmanagedType.ByValTStr,SizeConst=128)]public string cle;
        }
        [DllImport("kernel32.dll")]static extern bool GetSystemTimes(out long repos,out long noyau,out long application);
        [DllImport("kernel32.dll")]static extern bool GlobalMemoryStatusEx(ref Memoire m);
        [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern bool EnumDisplayDevices(string nom,int index,ref Ecran info,int flags);
        [DllImport("gdi32.dll",CharSet=CharSet.Unicode)]static extern IntPtr CreateDC(string pilote,string nom,IntPtr p,IntPtr donnees);
        [DllImport("gdi32.dll")]static extern bool DeleteDC(IntPtr dc);
        [DllImport("gdi32.dll")]static extern int D3DKMTOpenAdapterFromHdc(ref Carte a);
        [DllImport("gdi32.dll")]static extern int D3DKMTCloseAdapter(ref uint h);
        [DllImport("gdi32.dll")]static extern int D3DKMTQueryAdapterInfo(ref Requete q);

        long repos=-1, total;
        public volatile Etat Actuel=new Etat();
        int enCours;
        string cpu="Processeur";
        const double Gio=1073741824.0;
        public Materiel(){
            try {cpu=Convert.ToString(Registry.GetValue(@"HKEY_LOCAL_MACHINE\HARDWARE\DESCRIPTION\System\CentralProcessor\0","ProcessorNameString",cpu)).Trim();}
            catch(Exception){}
        }
        internal void Lancer(bool anglais=false){
            if(Interlocked.Exchange(ref enCours,1)!=0)return;
            ThreadPool.QueueUserWorkItem(delegate{
                try {Actuel=Lire(anglais);}catch(Exception){}finally{Interlocked.Exchange(ref enCours,0);}
            });
        }
        internal void Reinitialiser(){ Interlocked.Exchange(ref repos,-1); }
        internal Etat Lire(bool anglais=false){
            var s=new Etat(); s.Cpu=cpu;
            CultureInfo culture=anglais?Mesure.En:Mesure.Fr;
            if(anglais){s.Gpu="Graphics card";s.Memoire="Loading";s.Volume="System disk";s.Cpu=cpu;}
            long a,b,c;
            if(GetSystemTimes(out a,out b,out c)){
                long diff=b+c-total, precedent=Interlocked.Exchange(ref repos,a);
                if(precedent>=0&&diff>0)s.Ucpu=Math.Min(100,Math.Max(0,100.0*(diff-(a-precedent))/diff));
                total=b+c;
            }
            var ram=new Memoire{cb=(uint)Marshal.SizeOf(typeof(Memoire))};
            if(GlobalMemoryStatusEx(ref ram)&&ram.total>0){
                s.Ram=100.0*(ram.total-ram.libre)/ram.total;
                s.Memoire=String.Format(culture,anglais?"{0:0.0} / {1:0.0} Gio used":"{0:0.0} / {1:0.0} Gio utilisés",(ram.total-ram.libre)/Gio,ram.total/Gio);
            }
            try{
                DriveInfo d=new DriveInfo(Path.GetPathRoot(Environment.SystemDirectory));
                long capacite=d.TotalSize, libre=d.TotalFreeSpace;
                if(capacite>0){
                    s.Disque=100.0*(capacite-libre)/capacite;
                    s.Volume=String.Format(culture,anglais?"{0}   ·   {1:0.0} Gio free of {2:0.0}":"{0}   ·   {1:0.0} Gio libres sur {2:0.0}",d.Name.Substring(0,2),libre/Gio,capacite/Gio);
                }
            }catch(Exception){}
            string luid="";
            try {luid=CartePrincipale(s,anglais);}catch(Exception){}
            if(s.Gpu.IndexOf("NVIDIA",StringComparison.OrdinalIgnoreCase)>=0)
                try { Nvidia.Lire(s,anglais); }catch(Exception){}
            if(luid.Length>0&&s.Ugpu<0)try{
                var charges=new Dictionary<string,double>();
                Wmi(@"root\cimv2","SELECT Name,UtilizationPercentage FROM Win32_PerfFormattedData_GPUPerformanceCounters_GPUEngine",delegate(ManagementBaseObject o){
                    string nom=Convert.ToString(o["Name"]).ToLowerInvariant();
                    int pos=nom.IndexOf(luid,StringComparison.Ordinal);
                    if(pos<0||o["UtilizationPercentage"]==null)return;
                    string moteur=nom.Substring(pos);
                    double charge;charges.TryGetValue(moteur,out charge);
                    charges[moteur]=charge+Convert.ToDouble(o["UtilizationPercentage"]);
                });
                foreach(double valeur in charges.Values) s.Ugpu=Math.Min(100,Math.Max(s.Ugpu,valeur));
            }catch(Exception){}
            foreach(string nom in new[]{"LibreHardwareMonitor","OpenHardwareMonitor"}){
                try{
                    int priorite=0;
                    Wmi(@"root\"+nom,"SELECT Name,Identifier,Value FROM Sensor WHERE SensorType='Temperature'",delegate(ManagementBaseObject o){
                        string capteur=Convert.ToString(o["Identifier"]).ToLowerInvariant(),titre=Convert.ToString(o["Name"]).ToLowerInvariant();
                        double v=Convert.ToDouble(o["Value"]);if(v<=0||v>150)return;
                        if(capteur.Contains("cpu")&&capteur.Contains("/0/")){
                            int p=titre.Contains("tctl")||titre.Contains("package")?3:titre.Contains("tdie")?2:titre.Contains("core")?1:0;
                            if(p>priorite || (p==1&&priorite==1&&v>s.Tcpu)){
                                if(p>0){s.Tcpu=v;s.SourceCPU=nom+"  ·  "+(p==1?(anglais?"hottest core":"cœur le plus chaud"):Convert.ToString(o["Name"]));priorite=p;}
                            }
                        }
                    });
                }catch(Exception){}
                if(s.Tcpu>0)break;
            }
            s.Heure=DateTime.Now;
            return s;
        }

        // Le pilote NVIDIA est optionnel. Seule la bibliothèque fournie par le
        // système est acceptée. Pas de sondage du répertoire de l’application.
        static class Nvidia
        {
            [StructLayout(LayoutKind.Sequential)]struct Charges { public uint gpu, mem; }
            [StructLayout(LayoutKind.Sequential)]struct Vram { public ulong total, libre, utilise; }
            [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
            [DllImport("nvml.dll")]static extern int nvmlInit_v2();
            [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
            [DllImport("nvml.dll")]static extern int nvmlShutdown();
            [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
            [DllImport("nvml.dll")]static extern int nvmlDeviceGetCount_v2(out uint nombre);
            [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
            [DllImport("nvml.dll")]static extern int nvmlDeviceGetHandleByIndex_v2(uint i,out IntPtr d);
            [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
            [DllImport("nvml.dll",ExactSpelling=true,CharSet=CharSet.Ansi)]static extern int nvmlDeviceGetName(IntPtr d,StringBuilder b,uint longueur);
            [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
            [DllImport("nvml.dll")]static extern int nvmlDeviceGetUtilizationRates(IntPtr d,out Charges c);
            [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
            [DllImport("nvml.dll")]static extern int nvmlDeviceGetMemoryInfo(IntPtr d,out Vram c);
            [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
            [DllImport("nvml.dll")]static extern int nvmlDeviceGetTemperature(IntPtr d,uint capteur,out uint t);
            internal static void Lire(Etat s,bool anglais=false){
                if(nvmlInit_v2()!=0)return;
                try{
                    uint n;if(nvmlDeviceGetCount_v2(out n)!=0||n!=1)return;
                    IntPtr d;if(nvmlDeviceGetHandleByIndex_v2(0,out d)!=0)return;
                    var nom=new StringBuilder(160);
                    if(nvmlDeviceGetName(d,nom,160)!=0||!nom.ToString().Trim().Equals(s.Gpu.Trim(),StringComparison.OrdinalIgnoreCase))return;
                    Charges u;uint t;Vram mem;
                    if(nvmlDeviceGetUtilizationRates(d,out u)==0&&u.gpu<=100)s.Ugpu=u.gpu;
                    if(s.Tgpu<0&&nvmlDeviceGetTemperature(d,0,out t)==0&&t>0&&t<150){s.Tgpu=t;s.SourceGPU=anglais?"NVIDIA driver":"Pilote NVIDIA";}
                    if(nvmlDeviceGetMemoryInfo(d,out mem)==0&&mem.total>0&&mem.utilise<=mem.total)
                        s.Vram=String.Format(Mesure.Fr,"   ·   VRAM {0:0.0} / {1:0.0} Gio",mem.utilise/Gio,mem.total/Gio);
                }finally{nvmlShutdown();}
            }
        }
        static void Wmi(string scope,string sql,Action<ManagementBaseObject> lire){
            using(var q=new ManagementObjectSearcher(scope,sql)){
                q.Options.Timeout=TimeSpan.FromSeconds(2);
                using(var liste=q.Get())foreach(ManagementBaseObject o in liste) using(o)lire(o);
            }
        }
        static string CartePrincipale(Etat s,bool anglais=false){
            var e=new Ecran {cb=Marshal.SizeOf(typeof(Ecran))};
            for(int i=0;i<32&&EnumDisplayDevices(null,i,ref e,0);i++){
                if((e.flags&4)==0)continue;
                s.Gpu=e.description;
                var carte=new Carte{dc=CreateDC("DISPLAY",e.nom,IntPtr.Zero,IntPtr.Zero)};
                if(carte.dc==IntPtr.Zero)break;
                try{
                    if(D3DKMTOpenAdapterFromHdc(ref carte)!=0)break;
                    try{
                        string luid=String.Format("luid_0x{0:x8}_0x{1:x8}_phys_0_",carte.hi,carte.lo);
                        // KMTQAITYPE_ADAPTERPERFDATA, structure de 64 octets sur Windows x64.
                        var buffer=Marshal.AllocHGlobal(64);
                        try{
                            Marshal.Copy(new byte[64],0,buffer,64);
                            var q=new Requete{h=carte.h,type=62,p=buffer,taille=64};
                            if(D3DKMTQueryAdapterInfo(ref q)==0){
                                double valeur=Marshal.ReadInt32(buffer,56)/10.0;
                                if(valeur>0&&valeur<150){s.Tgpu=valeur;s.SourceGPU=anglais?"Windows graphics driver":"Pilote graphique Windows";}
                            }
                        }finally{Marshal.FreeHGlobal(buffer);}
                        return luid;
                    }finally{D3DKMTCloseAdapter(ref carte.h);}
                }finally{DeleteDC(carte.dc);}
            }
            return "";
        }
    }
}
