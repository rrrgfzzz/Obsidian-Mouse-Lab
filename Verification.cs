using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace TestSouris {
    // Ces contrôles utilisent les mêmes sources que l'application. Aucun accès
    // aux préférences personnelles et aucun mouvement physique requis.
    internal static class Verification {
        static int total;
        internal static void Verifier(bool ok, string nom) {
            if (!ok) throw new Exception(nom);
            Console.WriteLine("OK  " + nom);
            total++;
        }

        static void Frequence(int cible, int secondes) {
            var m = new Mesure(0, secondes) { Cible = cible };
            var id = new IntPtr(1);
            var autre = new IntPtr(2);
            long f = Mesure.F;
            m.Mouvement(m.Pret - 1, autre, 0, 1, 0);
            m.Mouvement(m.Pret, autre, 1, 1, 0);
            m.Mouvement(m.Pret, autre, 0, 0, 0);
            Verifier(!m.Demarree, "Filtrage avant démarrage");
            for (int i = 0; i < cible * secondes; ++i) {
                long t = m.Pret + (i * f + cible - 1) / cible;
                m.Mouvement(t, id, 0, 1, -1);
            }
            m.Mouvement(m.Pret + secondes * f - 1, autre, 0, 1, 1);
            m.Mouvement(m.Pret + secondes * f, id, 0, 1, 1);
            Verifier(m.Souris == id && m.Autres == 1 && m.Total == cible * secondes,
                "Souris et fin de fenêtre");
            Verifier(m.Moyenne == cible && m.Meilleure(m.N) == cible &&
                m.Mediane(m.N) == cible && m.Stabilite == 100 && m.Pauses() == 0,
                cible + " Hz sur " + secondes + " s");
        }

        [STAThread] public static int Main() {
            try {
                foreach (int cible in new[] {1000, 2000, 4000, 8000})
                    foreach (int secondes in new[] {5, 15}) Frequence(cible, secondes);
                var pause = new Mesure(0);
                pause.Mouvement(pause.Pret, new IntPtr(1), 0, 1, 0);
                Verifier(pause.Pauses() == 49 && pause.Moyenne == .2, "Pauses incluses");
                Application.EnableVisualStyles();
                using (var app = new Appli(null)) app.VerifierInterface();
                Console.WriteLine(total + " contrôles réussis");
                return 0;
            } catch (Exception ex) {
                Console.Error.WriteLine(ex);
                return 1;
            }
        }
    }

    internal sealed partial class Appli {
        void CapturerEcran(string nom) {
            using (var bmp = new Bitmap(ClientSize.Width, ClientSize.Height)) {
                using (var surface = Graphics.FromImage(bmp))
                    OnPaint(new PaintEventArgs(surface, ClientRectangle));
                if (nom != null) bmp.Save("build/" + nom + ".png", ImageFormat.Png);
            }
        }

        internal void VerifierInterface() {
            anime = false;
            ClientSize = new Size(920, 532);
            var id = new IntPtr(1);
            cache[id] = new Modele("Souris de démonstration", "", "Simulation");
            active = id;
            Aller(Menu);
            CapturerEcran("accueil");
            Verification.Verifier(Trouver(169,320) == 9, "Lancement du test");
            int initial = theme;
            for (int i = 0; i < ordre.Length; ++i) {
                Defiler(1);
                CapturerEcran(null);
            }
            Verification.Verifier(theme == initial, "Cycle complet des décors");
            Aller(Perso);
            CapturerEcran(null);
            Verification.Verifier(Trouver(140,278) == 60, "Choix du thème");
            Aller(Hz);
            m = new Mesure(0) { Cible = 4000 };
            for (int i = 0; i < m.N; ++i) {
                int n = 392 + (int)(6 * Math.Sin(i * .6)) - (i == 22 ? 46 : 0);
                for (int j = 0; j < n; ++j)
                    m.Mouvement(m.Pret + i * F / 10 + j * F / 4000, id, 0, 1, 0);
            }
            actif = true;
            Tick(m.Pret + m.Duree * F);
            Verification.Verifier(fini && resultats.Count == 1, "Bilan et historique");
            trancheVue = 22;
            CapturerEcran("frequence");
            Verification.Verifier(TrancheSous(996,450) == 49, "Dernière tranche");
            ClientSize = new Size(1920,1080);
            Aller(Menu);
            CapturerEcran(null);
            Verification.Verifier(Trouver(935,42) == 89, "Retour au format compact");
        }
    }
}
