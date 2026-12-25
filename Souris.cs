using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ThreadPool=System.Threading.ThreadPool;
using Microsoft.Win32.SafeHandles;
namespace TestSouris
{
    internal sealed class Modele
    {
        internal readonly string Nom, Code, Origine, Cle;
        internal Modele(string titre,string code,string source,string cle=null){Nom=titre;Code=code;Origine=source;Cle=cle??Profils.IdLocal(code+"|"+titre);}
        internal string Libelle { get {return Nom+(Code==""?"":"  ·  "+Code);} }
    }

    // Pas de catalogue de modèles. On part du hDevice de l'événement réel.
    // Les chemins PnP restent internes et ne sont jamais exportés.
    internal static class Souris
    {
        [StructLayout(LayoutKind.Sequential)]struct Cle {
            public Guid guid;public uint id;
            public Cle(string g,uint pid){guid=new Guid(g);id=pid;}
        }
        [StructLayout(LayoutKind.Sequential)]struct EntreeListe { public IntPtr h;public uint type; }
        [DllImport("user32.dll")]static extern uint GetRawInputDeviceList([Out] EntreeListe[] p,ref uint n,uint taille);
        [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern uint GetRawInputDeviceInfoW(IntPtr source,uint info,StringBuilder donnees,ref uint taille);
        [DllImport("kernel32.dll",CharSet=CharSet.Unicode)]static extern SafeFileHandle CreateFileW(string nom,uint acces,uint partage,IntPtr sec,uint mode,uint flags,IntPtr modele);
        [DllImport("hid.dll")][return:MarshalAs(UnmanagedType.U1)]
        static extern bool HidD_GetProductString(SafeFileHandle h,[Out]byte[] nom,int taille);
        [DllImport("cfgmgr32.dll",CharSet=CharSet.Unicode)]
        static extern uint CM_Get_Device_Interface_PropertyW(string chemin,ref Cle cle,out uint type,[Out]byte[] sortie,ref uint taille,uint options);
        [DllImport("cfgmgr32.dll",CharSet=CharSet.Unicode)]
        static extern uint CM_Locate_DevNodeW(out uint node,string chemin,uint f);
        [DllImport("cfgmgr32.dll")]static extern uint CM_Get_Parent(out uint parent,uint enfant,uint f);
        [DllImport("cfgmgr32.dll",CharSet=CharSet.Unicode)]
        static extern uint CM_Get_DevNode_PropertyW(uint node,ref Cle cle,out uint type,[Out]byte[] sortie,ref uint taille,uint options);
        [DllImport("cfgmgr32.dll",CharSet=CharSet.Unicode)]
        static extern uint CM_Get_Device_IDW(uint node,StringBuilder id,uint taille,uint options);
        internal static IntPtr[] Connectees(){
            var liste=new List<IntPtr>();
            try{
                uint n=0,taille=(uint)Marshal.SizeOf(typeof(EntreeListe));
                if(GetRawInputDeviceList(null,ref n,taille)!=0||n>8192)return liste.ToArray();
                var lignes=new EntreeListe[n+12];n=(uint)lignes.Length;
                uint l=GetRawInputDeviceList(lignes,ref n,taille);
                if(l<=lignes.Length)for(int i=0;i<l;i++)
                    if(lignes[i].type==0&&lignes[i].h!=IntPtr.Zero)liste.Add(lignes[i].h);
            }catch(Exception){}
            return liste.ToArray();
        }
        static string Convertir(byte[] b){
            string s=Encoding.Unicode.GetString(b);int n=s.IndexOf('\0');return n<0?s:s.Substring(0,n);
        }
        static string Propriete(uint node,Cle k){
            uint t,taille=1024;var b=new byte[taille];
            return CM_Get_DevNode_PropertyW(node,ref k,out t,b,ref taille,0)==0&&t==18?Convertir(b):"";
        }
        internal static string Nettoyer(string texte){
            string s=Regex.Replace(texte??"",@"[\p{C}\s]+"," ").Trim();
            if(s.Length>90)s=s.Substring(0,89)+"…";
            if(s.Contains("#")&&s.Contains("VID_"))return "";
            return s;
        }
        internal static int Note(string nom){
            string s=nom.ToLowerInvariant();
            if(nom.Length<2||s.StartsWith("@")||s.Contains("composite")||s.Contains("concentrateur")||s.Contains("root hub")||s.Contains("input device")||s.Contains("entrée usb")||s.Contains("standard")||s.Contains("hid-compliant")||s.Contains("compatible hid"))return 0;
            if(Regex.IsMatch(s,@"^(usb |bluetooth |hid |wireless |gaming |optical |2[.,]4g(hz)? )*(usb|device|mouse|souris|receiver|récepteur|dongle|keyboard|hid|périphérique)( usb| hid)?$"))return 1;
            if(s.Contains("receiver")||s.Contains("dongle")||s.Contains("récepteur"))return 3;
            return 5;
        }
        internal static Modele Lire(IntPtr source){
            string cleLocale="",nom="",origine="Identifiant matériel",code="";
            int note=0;
            Action<string,string> essayer=delegate(string candidat,string info){
                candidat=Nettoyer(candidat);int n=Note(candidat);
                if(n>note){nom=candidat;origine=info;note=n;}
            };
            try{
                uint len=0;GetRawInputDeviceInfoW(source,0x20000007,null,ref len);
                if(len==0||len>8191)return new Modele("Souris non identifiée","","Nom indisponible","");
                var buf=new StringBuilder((int)len+1);
                if(GetRawInputDeviceInfoW(source,0x20000007,buf,ref len)==uint.MaxValue)throw new InvalidOperationException();
                string path=buf.ToString();
                if(!path.StartsWith(@"\\?\",StringComparison.Ordinal))throw new InvalidOperationException();
                cleLocale=Profils.IdLocal(path);
                var match=Regex.Match(path,@"VID_([A-F0-9]{4})&PID_([A-F0-9]{4})",RegexOptions.IgnoreCase);
                if(match.Success)code=(match.Groups[1].Value+":"+match.Groups[2].Value).ToUpperInvariant();
                // Ouverture en mode informations uniquement, sans accès lecture/écriture.
                try{
                    using(var h=CreateFileW(path,0,3,IntPtr.Zero,3,0,IntPtr.Zero)){
                        byte[] nomHid=new byte[1024];
                        if(!h.IsInvalid&&HidD_GetProductString(h,nomHid,nomHid.Length))essayer(Convertir(nomHid),"Nom du produit HID");
                    }
                }catch(Exception){}
                var cle=new Cle("78C34FC8-104A-4ACA-9EA4-524D52996E57",256);
                var b=new byte[4096];uint t,taille=(uint)b.Length;
                string id="";
                if(CM_Get_Device_Interface_PropertyW(path,ref cle,out t,b,ref taille,0)==0&&t==18)id=Convertir(b);
                if(id==""){
                    int fin=path.LastIndexOf("#{",StringComparison.Ordinal);
                    if(fin>4)id=path.Substring(4,fin-4).Replace('#','\\');
                }
                uint node;
                if(id.Length>0&&CM_Locate_DevNodeW(out node,id,0)==0){
                    for(int i=0;i<5;i++){
                        if(i>0){
                            var parentId=new StringBuilder(1024);
                            if(CM_Get_Device_IDW(node,parentId,1024,0)!=0)break;
                            string pid=parentId.ToString().ToUpperInvariant();
                            if(pid.StartsWith("PCI\\")||pid.Contains("ROOT_HUB")||pid.StartsWith("HTREE\\")||pid.StartsWith("ROOT\\"))break;
                            if(match.Success&&(!pid.Contains("VID_"+match.Groups[1].Value.ToUpperInvariant())||!pid.Contains("PID_"+match.Groups[2].Value.ToUpperInvariant())))break;
                        }
                        essayer(Propriete(node,new Cle("540B947E-8B40-45BC-A8A2-6A0B894CBDA2",4)),"Nom fourni par le périphérique");
                        essayer(Propriete(node,new Cle("A45C254E-DF1C-4EFD-8020-67D146A850E0",14)),"Nom Windows");
                        essayer(Propriete(node,new Cle("A45C254E-DF1C-4EFD-8020-67D146A850E0",2)),"Description Windows");
                        uint parent;if(CM_Get_Parent(out parent,node,0)!=0)break;node=parent;
                    }
                }
            }catch(Exception){}
            if(nom=="")nom="Souris HID";
            return new Modele(nom,code,origine,cleLocale);
        }
    }

    internal sealed partial class Appli
    {
        readonly Dictionary<IntPtr,Modele> cache=new Dictionary<IntPtr,Modele>();
        readonly Dictionary<IntPtr,string> surnoms=new Dictionary<IntPtr,string>();
        IntPtr selection;
        readonly HashSet<IntPtr> recherches=new HashSet<IntPtr>();
        int generation;
        IntPtr active,testSource;
        bool infos;
        Modele Affiche {
            get {
                if(fini&&resultats.Count>0)return resultats[0].souris??new Modele("Modèle non identifié","","Nom indisponible");
                IntPtr h=page==BilanScore?sourceScore:page==Lab?CibleLab:actif&&testSource!=IntPtr.Zero?testSource:active;
                Modele nom;
                if(h!=IntPtr.Zero&&cache.TryGetValue(h,out nom))return nom;
                return h==IntPtr.Zero?new Modele("Bouge ta souris","","En attente d’un mouvement"):new Modele("Identification…","","Lecture du nom Windows");
            }
        }
        void Identifier(IntPtr h){
            if(h==IntPtr.Zero||cache.ContainsKey(h)||!recherches.Add(h))return;
            int no=generation;
            ThreadPool.QueueUserWorkItem(delegate{
                Modele a=Souris.Lire(h);
                try{BeginInvoke((Action)delegate{
                    if(no!=generation)return;
                    recherches.Remove(h);cache[h]=a;RetrouverProfil(h,a);
                    if(page==Lab&&active==IntPtr.Zero&&!Profils.Clavier(a.Nom))active=h;
                    if(!actif&&h==active)ChargerReglages(a);
                    if(page==Lab&&listeLab&&!appareils.Contains(h))appareils.Add(h);
                    bool maj=false;
                    foreach(Resultat r in resultats)if(r.generation==no&&r.source==h&&r.souris==null){r.souris=a;maj=true;}
                    if(maj)historique.Sauver(resultats);
                    Invalidate();
                });}catch(InvalidOperationException){}
            });
        }
        void Detecter(){
            IntPtr[] list=Souris.Connectees();
            if(list.Length==1)active=list[0];
            foreach(IntPtr h in list)Identifier(h);
        }
        void Surnom(){
            Modele a;
            if(selection==IntPtr.Zero||!cache.TryGetValue(selection,out a))return;
            using(var f=new Form{Text=L("Nom de la souris","Mouse name"),BackColor=fond,ForeColor=blanc,
                StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,
                ClientSize=new System.Drawing.Size(444,202),MinimizeBox=false,MaximizeBox=false,ShowInTaskbar=false})
            using(var police=new System.Drawing.Font("Segoe UI",10)){
                f.Font=police;
                var titre=new Label{Text=a.Nom,Left=20,Top=16,Width=400,Height=25,AutoEllipsis=true};
                var zone=new TextBox{Left=20,Top=53,Width=400,MaxLength=44,Text=surnoms.ContainsKey(selection)?surnoms[selection]:""};
                var aide=new Label{Text=page==Lab?L("Nom mémorisé sur ce PC. Laisse vide pour retrouver le nom Windows.","Name saved on this PC. Leave empty to restore the Windows name."):L("Surnom pour cette session. Laisse vide pour retrouver le nom Windows.","Nickname for this session. Leave empty to restore the Windows name."),Left=20,Top=88,Width=400,Height=48,ForeColor=gris};
                var ok=new Button{Text=L("Enregistrer","Save"),Left=286,Top=146,Width=135,Height=38,BackColor=blanc,ForeColor=fond,FlatStyle=FlatStyle.Flat,DialogResult=DialogResult.OK};
                var non=new Button{Text=L("Annuler","Cancel"),Left=152,Top=146,Width=120,Height=38,BackColor=panneau,ForeColor=blanc,FlatStyle=FlatStyle.Flat,DialogResult=DialogResult.Cancel};
                f.Controls.AddRange(new Control[]{titre,zone,aide,ok,non});f.AcceptButton=ok;f.CancelButton=non;
                f.ActiveControl=zone;
                try{
                    if(f.ShowDialog(this)==DialogResult.OK&&selection!=IntPtr.Zero&&cache.ContainsKey(selection)){
                        string val=Souris.Nettoyer(zone.Text);
                        if(page==Lab)RenommerLab(selection,a,val);
                        else if(val=="")surnoms.Remove(selection);else surnoms[selection]=val;
                        if(page==Menu)active=selection;
                    }
                }finally{infos=false;Rafraichir();}
            }
        }
        void Observer(IntPtr id){
            if(id==IntPtr.Zero)return;
            if(page==BilanScore&&sourceScore==IntPtr.Zero){sourceScore=id;Invalidate();}
            if(active!=id){
                active=id;Identifier(id);
                Modele a;
                if(!actif&&cache.TryGetValue(id,out a))ChargerReglages(a);
                if(!actif&&page!=Lab)Invalidate();
            }
            if(actif&&(page==Dpi||page==Hz||ModeAvance)&&m!=null&&m.Demarree&&testSource!=m.Souris){
                testSource=m.Souris;Identifier(testSource);
            }
        }
        protected override void OnHandleCreated(EventArgs e){
            base.OnHandleCreated(e);if(raw!=null){raw.Ouvrir(Handle);Detecter();}
        }
        protected override void OnHandleDestroyed(EventArgs e){if(raw!=null)raw.Fermer();base.OnHandleDestroyed(e);}
    }
}
