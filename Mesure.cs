using System;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;

namespace TestSouris
{
    // Fenêtres demi-ouvertes de 100 ms. Le décompte et l'attente du premier
    // déplacement sont exclus, mais les pauses pendant la mesure sont incluses.
    internal sealed class Mesure
    {
        internal const int ParSeconde = 10;
        internal readonly int Duree,N;
        internal int Cible = 4000;
        internal bool ModeDpi;
        internal Diagnostic Diagnostic;
        internal int Stabilite {
            get {
                int ok=0;
                foreach(int n in Tranches)if(Math.Abs(n*ParSeconde-Cible)*20<=Cible)ok++;
                return (100*ok+N/2)/N;
            }
        }
        internal void Paquet(long t,IntPtr id,int flags,int dx,int dy,int boutons,int roue){
            if(Diagnostic==null){Mouvement(t,id,flags,dx,dy);return;}
            if(id==IntPtr.Zero||t<Pret||(flags&1)!=0)return;
            if(!Diagnostic.Retient(dx,dy,boutons))return;
            if(!Demarree){Souris=id;Debut=t;Demarree=true;}
            if(Souris!=id){Autres++;return;}
            if(Diagnostic.Mode==23&&t-Debut>=10*F)return;
            Diagnostic.Ajouter(t,dx,dy,boutons,roue);
        }
        internal long Dx, Dy;
        internal static readonly long F = Stopwatch.Frequency;
        internal static readonly CultureInfo Fr = CultureInfo.GetCultureInfo("fr-FR");
        internal static readonly CultureInfo En = CultureInfo.InvariantCulture;
        internal readonly int[] Tranches;
        internal readonly long Pret;
        internal long Debut { get; private set; }
        internal IntPtr Souris { get; private set; }
        internal bool Demarree { get; private set; }
        internal int PlusGrandLot;
        internal int Total { get; private set; }
        internal int Autres { get; private set; }
        internal bool Erreur;

        internal Mesure(long maintenant,int secondes=5) { Duree=secondes; N=secondes*ParSeconde;Tranches=new int[N]; Pret = maintenant + 2 * F; }

        internal int TranchesFinies(long t)
        {
            if (!Demarree || t <= Debut) return 0;
            if (t - Debut >= Duree * F) return N;
            return (int)((t - Debut) * ParSeconde / F);
        }

        internal void Mouvement(long t, IntPtr source, int flags, int dx, int dy)
        {
            if (t < Pret || (dx == 0 && dy == 0) || (flags & 1) != 0 || source == IntPtr.Zero) return;
            if (!Demarree)
            {
                Souris = source;
                Debut = t;
                Demarree = true;
            }
            if (t < Debut) return;
            int i = TranchesFinies(t);
            if (i == N && !ModeDpi) return;
            if (source != Souris) { Autres++; return; }
            if (ModeDpi) { Dx += dx; Dy += dy; return; }
            Tranches[i]++;
            Total++;
        }

        // En direct : les cinq dernières tranches complètes ou, au début,
        // toutes celles déjà complètes. Ne pas inverser des délais individuels.
        internal double Direct(int n)
        {
            if (n <= 0) return 0;
            int k = Math.Min(5, n), somme = 0;
            for (int i = n - k; i < n; ++i) somme += Tranches[i];
            return somme * (double)ParSeconde / k;
        }

        internal double Moyenne { get { return Total / (double)Duree; } }

        internal int Meilleure(int n)
        {
            int somme = 0, pic = 0;
            for (int i = 0; i < n; i++)
            {
                somme += Tranches[i];
                if (i >= ParSeconde) somme -= Tranches[i - ParSeconde];
                if (i >= ParSeconde - 1) pic = Math.Max(pic, somme);
            }
            return pic;
        }

        internal int Pauses()
        {
            int nb = 0;
            for (int i = 0; i < N; ++i) if (Tranches[i] == 0) nb++;
            return nb;
        }

        internal double Mediane(int n){
            if(n<=0)return 0;
            var valeurs=new int[n]; Array.Copy(Tranches,valeurs,n);Array.Sort(valeurs);
            return (valeurs[n/2]+valeurs[(n-1)/2])*5.0;
        }
        internal string Bilan(bool anglais=false)
        {
            if(anglais)return String.Format(En, "Mouse test • Windows Raw Input • {0} s\r\n" +
                "Average: {1:N2} Hz\r\nBest second: {2:N0} Hz\r\n" +
                "Movement reports: {3:N0}\r\n100 ms windows without movement: {4}/{5}\r\n" +
                "Comparison target: {6:N0} Hz", Duree, Moyenne, Meilleure(N), Total, Pauses(), N, Cible)
                + "\r\nMedian per 100 ms   "+Mediane(N).ToString("N0",En)+" Hz\r\nStability (±5% of target)   "+Stabilite+"/100" + (PlusGrandLot>1?"\r\nLargest batch of movements read at once   "+PlusGrandLot:"") + (Autres == 0 ? "" : "\r\nMovements from another mouse excluded.");
            return String.Format(Fr, "Test souris • Windows Raw Input • {0} s\r\n" +
                "Moyenne : {1:N2} Hz\r\nMeilleure seconde : {2:N0} Hz\r\n" +
                "Rapports de mouvement : {3:N0}\r\nTranches de 100 ms sans mouvement : {4}/{5}\r\n" +
                "Cible de comparaison : {6:N0} Hz", Duree, Moyenne, Meilleure(N), Total, Pauses(), N, Cible)
                + "\r\nMédiane par 100 ms   "+Mediane(N).ToString("N0",Fr)+" Hz\r\nStabilité (±5 % de la cible)   "+Stabilite+"/100" + (PlusGrandLot>1?"\r\nPlus grand lot de mouvements lu en une fois   "+PlusGrandLot:"") + (Autres == 0 ? "" : "\r\nMouvements d'une autre souris exclus.");
        }
    }

    // Win32 x64. La souris est le seul usage HID demandé. Aucun INPUTSINK,
    // aucun hook, aucun accès au clavier. Lecture au premier plan uniquement.
    internal sealed class Entree : IDisposable
    {
        [StructLayout(LayoutKind.Sequential)]
        private struct Peripherique
        {
            public ushort Page, Usage;
            public uint Options;
            public IntPtr Fenetre;
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool RegisterRawInputDevices([In] Peripherique[] p, uint n, uint taille);
        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint GetRawInputData(IntPtr h, uint commande, IntPtr data, ref uint taille, uint entete);
        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint GetRawInputBuffer(IntPtr data, ref uint taille, uint entete);

        private const uint Entete = 24, Capacite = 65536;
        private IntPtr tampon;
        private bool inscrit;
        internal IntPtr Derniere;
        internal Action<IntPtr,long,int,int,int,int> Ecoute;

        internal Entree()
        {
            if (IntPtr.Size != 8) throw new PlatformNotSupportedException("Windows x64 requis.");
            tampon = Marshal.AllocHGlobal((int)Capacite);
        }

        private static bool Inscrire(IntPtr fenetre, uint options)
        {
            Peripherique p = new Peripherique { Page = 1, Usage = 2, Options = options, Fenetre = fenetre };
            return RegisterRawInputDevices(new [] { p }, 1, (uint)Marshal.SizeOf(p));
        }
        internal bool Ouvrir(IntPtr fenetre)
        {
            if (fenetre == IntPtr.Zero || tampon == IntPtr.Zero) return false;
            if(inscrit)return true;
            inscrit = Inscrire(fenetre, 0x2000); // RIDEV_DEVNOTIFY
            return inscrit;
        }
        internal void Fermer()
        {
            if (inscrit && Inscrire(IntPtr.Zero, 1)) inscrit = false;
        }
        public void Dispose()
        {
            Fermer();
            if (tampon != IntPtr.Zero) Marshal.FreeHGlobal(tampon);
            tampon = IntPtr.Zero;
        }

        // Formats RAWINPUTHEADER (24 octets) et RAWMOUSE (24 octets) en x64.
        // NEXTRAWINPUTBLOCK arrondit chaque nouvelle adresse à 8 octets.
        internal bool Decoder(IntPtr p, int capacite, uint nombre, long t, Mesure m)
        {
            int avant=m==null?0:m.Total;
            int position = 0;
            for (uint j = 0; j < nombre; ++j)
            {
                if (position > capacite - 24) return false;
                int taille = Marshal.ReadInt32(p, position + 4);
                if (taille < 24 || taille > capacite - position) return false;
                if (Marshal.ReadInt32(p, position) == 0)
                {
                    if (taille < 48) return false;
                    IntPtr id=Marshal.ReadIntPtr(p, position + 8);
                    int flags=Marshal.ReadInt16(p,position+24), x=Marshal.ReadInt32(p,position+36), y=Marshal.ReadInt32(p,position+40);
                    if(id!=IntPtr.Zero && (flags&1)==0 && (x!=0 || y!=0 || (Marshal.ReadInt16(p,position+28)&0x0d55)!=0))Derniere=id;
                    if(m!=null)m.Paquet(t,id,flags,x,y,Marshal.ReadInt16(p,position+28),Marshal.ReadInt16(p,position+30));
                    else if(Ecoute!=null&&id!=IntPtr.Zero&&(flags&1)==0)Ecoute(id,t,x,y,Marshal.ReadInt16(p,position+28),Marshal.ReadInt16(p,position+30));
                }
                position += (taille + 7) & ~7;
            }
            if(m!=null)m.PlusGrandLot=Math.Max(m.PlusGrandLot,m.Total-avant);
            return true;
        }

        internal void Lire(IntPtr message, Mesure m)
        {
            Derniere=IntPtr.Zero;
            if (!inscrit || tampon == IntPtr.Zero || (m!=null&&m.Erreur)) return;
            // Le message courant a déjà été retiré de la file par GetMessage.
            // Lire d'abord celui-ci, puis tous les paquets encore en attente.
            uint taille = Capacite;
            long recu=Stopwatch.GetTimestamp();
            uint lus = GetRawInputData(message, 0x10000003, tampon, ref taille, Entete);
            if (lus > Capacite || !Decoder(tampon, (int)lus, 1, recu, m))
            {
                if(m!=null)m.Erreur = true;
                return;
            }
            while (true)
            {
                taille = Capacite;
                uint n = GetRawInputBuffer(tampon, ref taille, Entete);
                if (n == 0) break;
                if (n == UInt32.MaxValue || !Decoder(tampon, (int)Capacite, n, Stopwatch.GetTimestamp(), m))
                {
                    if(m!=null)m.Erreur = true;
                    return;
                }
            }
        }
    }
}