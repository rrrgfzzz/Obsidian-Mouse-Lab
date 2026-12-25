using System;
using System.IO;
using System.Collections.Generic;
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
        bool ZonePresente(int id) {
            foreach (var z in zones) if (z.id == id) return true;
            return false;
        }

        internal void VerifierInterface() {
            anime = false;
            ClientSize = new Size(1320, 756);
            var id = new IntPtr(1);
            cache[id] = new Modele("Souris de démonstration", "", "Simulation");
            active = id;
            Aller(Menu);
            CapturerEcran("accueil");
            Verification.Verifier(Trouver(169,378) == 9, "Lancement du test");
            Verification.Verifier(Trouver(100,480)==2&&Trouver(850,480)==5&&Trouver(430,320)==81&&Trouver(507,320)==82,"Tuiles de tests et durée accessibles");
            Size grande=TailleInitiale(new Rectangle(0,0,1920,1080));
            Verification.Verifier(grande.Width==1320&&grande.Height==756,"Fenêtre initiale spacieuse");
            Size compacte=Compacte(new Rectangle(0,0,1920,1080));
            Verification.Verifier(compacte.Width==920&&compacte.Height==527,"Format compact conservé");
            Verification.Verifier(Trouver(753,147)==60&&Trouver(970,147)==83&&Trouver(1015,147)==84,"Sélecteur de thème du menu accessible");
            int avantTheme=theme;Executer(84);bool themeChange=theme!=avantTheme;Executer(83);
            Verification.Verifier(themeChange&&theme==avantTheme,"Flèches de thème du menu");
            Compacter();
            bool compactOk=ClientSize==Compacte(Screen.FromControl(this).WorkingArea);
            CapturerEcran("accueil-compact");
            Verification.Verifier(compactOk&&Trouver(935,42)==8&&Trouver(169,378)==9,"Réduire le menu en format compact");
            ClientSize=new Size(1320,756);Aller(Menu);
            int initial = theme;
            for (int i = 0; i < ordre.Length; ++i) {
                Defiler(1);
                CapturerEcran(null);
            }
            Verification.Verifier(theme == initial, "Cycle complet des décors");
            Aller(Perso);
            CapturerEcran("style");
            Verification.Verifier(Trouver(140,278) == 60, "Choix du thème");
            Verification.Verifier(Trouver(240,360)==91&&Trouver(620,360)==94, "Nouveaux thèmes dans la galerie");
            Personnaliser(IdTheme(7));
            Verification.Verifier(theme==7&&Ambiance.ToArgb()==Col(0xe6e7ea).ToArgb(), "Thème Sabre");
            Personnaliser(IdTheme(10));
            Verification.Verifier(theme==10&&Ambiance.ToArgb()==Col(0xffd97a).ToArgb(), "Thème Éclat");
            for(int t=7;t<=10;++t){
                Personnaliser(IdTheme(t));
                Aller(Menu);
                CapturerEcran("theme"+t);
                Verification.Verifier(theme==t&&ImageTheme(t)!=null, "Image du thème "+t);
            }
            Personnaliser(IdTheme(4));
            Aller(Hz);
            m = new Mesure(0) { Cible = 4000 };
            for (int i = 0; i < m.N; ++i) {
                int n = 392 + (int)(6 * Math.Sin(i * .6)) - (i == 22 ? 46 : 0);
                for (int j = 0; j < n; ++j)
                    m.Mouvement(m.Pret + i * F / 10 + j * F / 4000, id, 0, 1, 0);
            }
            actif = true;
            maintenant = m.Pret + 3 * F;
            CapturerEcran("immersif");
            Verification.Verifier(Immersif && zones.Count == 0 && Trouver(-54, 114) < 0 && Trouver(600, 43) < 0, "Mode immersif pendant le test");
            Tick(m.Pret + m.Duree * F);
            Verification.Verifier(fini && resultats.Count == 1, "Bilan et historique");
            trancheVue = 22;
            CapturerEcran("frequence");
            Verification.Verifier(Immersif && Trouver(-54, 114) < 0 && Trouver(600, 43) < 0 && ZonePresente(BilanScore) && ZonePresente(Comparatif) && ZonePresente(11) && ZonePresente(0) && ZonePresente(9), "Résultat immersif et actions");
            Verification.Verifier(TrancheSous(996,450) == 49, "Dernière tranche");
            Verification.Verifier(resultats[0].stabilite==98 && resultats[0].moyenne==3912, "Mesure simulée");
            Executer(BilanScore);
            CapturerEcran("partiel");
            Verification.Verifier(!Immersif && Trouver(-54, 114) == Menu, "Barre latérale hors test");
            Verification.Verifier(ScoreActuel().Nombre==1&&ScoreActuel().Note==-1, "Pas de score extrapolé");
            Verification.Verifier(Trouver(890,122)==86&&Trouver(545,317)==Dpi, "Export et étape DPI accessibles");
            Executer(Dpi);
            CapturerEcran("dpi");
            dpiChoisi=1600;cm=2;
            m=new Mesure(0){ModeDpi=true};
            m.Mouvement(m.Pret,id,0,12472,10);actif=true;FinDpi();
            Verification.Verifier(resultats[0].dpiReference==1600 && Math.Abs(resultats[0].dpiMesure-1583.944)<0.01,"DPI et référence");
            Aller(Rebond);diag=new Diagnostic(Rebond,40);m=new Mesure(0){Diagnostic=diag};actif=true;
            for(int j=0;j<21;j++){
                long instant=m.Pret+F/5*j;
                if(j==20)instant-=F*15/100;
                m.Paquet(instant,id,0,0,0,1,0);m.Paquet(instant+F/50,id,0,0,0,2,0);
            }
            FinAvance(); Executer(BilanScore);
            var synth=ScoreActuel();
            Verification.Verifier(synth.clic.paires==20&&synth.clic.alertes==1, "Intervalle de 30 ms signalé");
            Verification.Verifier(synth.Note==97, "Score composé 50 / 25 / 25");
            Verification.Verifier(new Synthese(resultats,new IntPtr(2),generation).Nombre==0,"Isolation des souris");
            Verification.Verifier(new Synthese(resultats,id,generation+1).Nombre==0,"Reconnexion sans mélange");
            Verification.Verifier(!nomPublic&&NomScore()=="Souris masquée","Nom privé par défaut");
            Executer(87);
            Verification.Verifier(NomScore()=="Souris de démonstration","Nom sur demande");
            CapturerEcran("score");
            using(var carte=CarteScore(synth)){
                Verification.Verifier(carte.Width==2160&&carte.Height==1216,"Dimensions de la carte PNG");
                carte.Save("build/carte.png",ImageFormat.Png);
            }
            using(var jpg=new Bitmap("build/carte.png"))Verification.Verifier(jpg.Width==2160,"PNG lisible");
            synth.clic.paires=18;
            Verification.Verifier(synth.Note==-1,"Pas de score avec moins de 19 intervalles");synth.clic.paires=20;
            synth.dpi.dpiReference=-1;Verification.Verifier(synth.Note==-1,"Trajet incliné exclu");synth.dpi.dpiReference=1600;
            Aller(ViePrivee);CapturerEcran("prive");
            Verification.Verifier(Trouver(876,608)==88, "Effacement accessible");
            Aller(BilanScore);Verification.Verifier(!nomPublic,"Nom masqué à la réouverture");
            Aller(Histo);CapturerEcran("historique");
            Verification.Verifier(!nomPublic,"Nom masqué par défaut dans l’historique");
            Verification.Verifier(Trouver(300,120)==87&&Trouver(448,120)==88&&Trouver(560,120)==95&&Trouver(670,120)==96&&Trouver(800,120)==14&&Trouver(960,120)==98,"Actions de l’historique accessibles");
            using(var rapport=CarteRapport()){
                Verification.Verifier(rapport.Width==2160&&rapport.Height==1216,"Dimensions du rapport PNG");
                rapport.Save("build/rapport.png",ImageFormat.Png);
            }
            BasculerAide();
            CapturerEcran("aide");
            Verification.Verifier(aide&&Trouver(300,540)==97,"Aide contextuelle avec F1");
            Executer(97);CapturerEcran(null);
            Verification.Verifier(!aide&&Trouver(560,120)==95,"Fermeture de l’aide");
            Aller(ViePrivee);BasculerAide();CapturerEcran("aide-prive");BasculerAide();
            Aller(Histo);
            Aller(Menu);CapturerEcran("session");
            Verification.Verifier(Trouver(800,260)==BilanScore,"Accès depuis le menu");
            ClientSize = new Size(1920,1080);
            Aller(Menu);
            CapturerEcran("accueil-large");
            Verification.Verifier(Trouver(935,42) == 89, "Retour au format compact");
            Aller(Perso);CapturerEcran(null);
            Verification.Verifier(Trouver(470,598)==200&&Trouver(615,598)==201,"Sélecteur de langue accessible");
            Executer(201);
            Verification.Verifier(langue==1&&Mot("Fréquence")=="Frequency"&&Mot("Qualité du capteur")=="Sensor quality","Interface anglaise active");
            Aller(Perso);CapturerEcran("style-en");
            Aller(Menu);CapturerEcran("accueil-en");
            Aller(Histo);CapturerEcran("historique-en");
            Aller(BilanScore);CapturerEcran("score-en");
            Aller(Avances);CapturerEcran("avances-en");
            Aller(Qualite);CapturerEcran("qualite-en");
            BasculerAide();CapturerEcran("aide-en");BasculerAide();
            Aller(ViePrivee);BasculerAide();CapturerEcran("aide-prive-en");BasculerAide();
            Aller(Progression);CapturerEcran("progression-en");
            Executer(200);
            Verification.Verifier(langue==0&&Mot("Fréquence")=="Fréquence","Retour au français");
            VerifierHistorique();
            VerifierProgression();
            VerifierReglagesParSouris();
            VerifierQualite();
            VerifierLangue();
        }

        internal void VerifierLangue(){
            string dossier=Path.Combine(Path.GetTempPath(),"ObsidianLangue-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dossier);
            try{
                string prefs=Path.Combine(dossier,"preferences-v5.txt");
                using(var app=new Appli(prefs)){
                    app.anime=false;app.ClientSize=new Size(920,532);app.demarre=true;app.langue=1;app.Sauver();
                }
                using(var app=new Appli(prefs)){
                    app.anime=false;app.ClientSize=new Size(920,532);
                    Verification.Verifier(app.langue==1&&app.L("Test","Test")=="Test"&&app.Mot("Historique")=="History","Langue enregistrée dans les préférences");
                    string[] enregistre=File.ReadAllLines(prefs);
                    Verification.Verifier(enregistre.Length>13&&enregistre[13]=="ESPACE57","Format de fenêtre enregistré");
                    app.Aller(Perso);app.CapturerEcran(null);
                    app.Executer(200);
                    Verification.Verifier(app.langue==0,"Bouton français");
                }
                string prefsAncienne=Path.Combine(dossier,"ancienne.txt");
                File.WriteAllLines(prefsAncienne,new[]{"OBS4","4","15986640","1","1","2","1","1","0","920","532","","END","COMPACT56"});
                Rectangle zone=Screen.FromPoint(Cursor.Position).WorkingArea;
                using(var app=new Appli(prefsAncienne)){
                    Verification.Verifier(app.langue==0,"Préférences sans langue en français");
                    Verification.Verifier(app.fenetre==TailleInitiale(zone),"Ancienne fenêtre compacte élargie");
                }
            }finally{try{Directory.Delete(dossier,true);}catch(Exception){}}
        }

        internal void VerifierQualite(){
            string dossier=Path.Combine(Path.GetTempPath(),"ObsidianQualite-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dossier);
            try{
                using(var app=new Appli(Path.Combine(dossier,"preferences-v5.txt"))){
                    app.anime=false;app.ClientSize=new Size(1320,756);
                    var id=new IntPtr(1);app.cache[id]=new Modele("Souris de démonstration","", "Simulation");app.active=id;
                    app.Aller(Avances);app.CapturerEcran(null);
                    Verification.Verifier(app.Trouver(540,573)==Qualite,"Qualité du capteur dans les tests avancés");
                    app.Executer(Qualite);
                    app.CapturerEcran("qualite");
                    Verification.Verifier(app.page==Qualite&&app.Trouver(540,505)==9,"Page Qualité et démarrage");
                    var q=new QualiteTest(0);app.qualite=q;app.actif=true;
                    long t0=q.Pret;
                    for(int i=0;i<300;i++)q.Recevoir(id,t0+i*F/100,i==0?1:(i%2==0?1:-1),0);
                    for(int i=0;i<400;i++)q.Recevoir(id,t0+3*F+F/200+i*F/100,3,2);
                    for(int i=0;i<125;i++)q.Recevoir(id,t0+7*F+F/200+i*F/50,(i%2==0?4:-4),0);
                    for(int i=0;i<125;i++)q.Recevoir(id,t0+95*F/10+F/200+i*F/50,(i%2==0?12:-12),0);
                    Verification.Verifier(q.Demarree&&q.Souris==id&&q.Phase(t0+4*F)==1&&q.Phase(t0+8*F)==2&&q.Phase(t0+11*F)==3,"Phases du test de qualité");
                    Verification.Verifier(q.Tremblement==1&&q.VerdictTremblement=="Très faible","Tremblement au repos");
                    Verification.Verifier(q.Lissage==100&&q.VerdictLissage=="Très régulier","Lissage du tracé");
                    Verification.Verifier(Math.Abs(q.VitesseLente-200)<0.01&&Math.Abs(q.VitesseRapide-600)<0.01&&Math.Abs(q.Rapport-3)<0.001,"Accélération par gain de vitesse");
                    app.maintenant=t0+4*F;app.CapturerEcran("qualite-en-cours");
                    Verification.Verifier(app.Immersif&&app.zones.Count==0&&app.Trouver(-54,114)<0,"Qualité en mode immersif");
                    q.Recevoir(new IntPtr(9),t0+4*F,1000,1000);
                    Verification.Verifier(q.Lissage==100&&q.Rapport==3,"Autre souris ignorée pendant qualité");
                    app.Tick(t0+12*F);
                    Verification.Verifier(app.fini&&app.resultats.Count==1&&app.resultats[0].titre=="Qualité du capteur"&&app.resultats[0].score=="Lissage 100 / 100","Résultat du test de qualité");
                    Verification.Verifier(app.resultats[0].detail.IndexOf("Très faible")>=0&&app.resultats[0].souris!=null,"Détail du test de qualité");
                    app.CapturerEcran("qualite-fin");
                    Verification.Verifier(app.Immersif&&app.Trouver(-54,114)<0&&app.ZonePresente(11)&&app.ZonePresente(Avances)&&app.ZonePresente(9),"Relance après qualité en mode immersif");
                    app.Aller(Avances);app.Executer(Qualite);app.qualite=new QualiteTest(0);app.actif=true;
                    app.maintenant=app.qualite.Pret;app.Tick(app.qualite.Pret+F/2);
                    Verification.Verifier(app.actif&&app.qualite.Demarree&&app.qualite.Souris==IntPtr.Zero,"Qualité lancée sans mouvement");
                    app.Tick(app.qualite.Pret+QualiteTest.Duree*F);
                    Verification.Verifier(app.fini&&app.resultats.Count==2&&app.resultats[0].score=="Tremblement Nul"&&app.resultats[0].souris!=null,"Qualité terminée sans mouvement");
                }
            }finally{try{Directory.Delete(dossier,true);}catch(Exception){}}
        }

        internal void VerifierReglagesParSouris() {
            string dossier=Path.Combine(Path.GetTempPath(),"ObsidianReglages-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dossier);
            try{
                string prefs=Path.Combine(dossier,"preferences-v5.txt");
                var a=new Modele("Souris A","1111:2222","Test",new string('A',64));
                var b=new Modele("Souris B","3333:4444","Test",new string('B',64));
                using(var app=new Appli(prefs)){
                    app.anime=false;app.ClientSize=new Size(920,532);
                    var id=new IntPtr(1);app.cache[id]=a;app.active=id;
                    app.choix=1;app.cm=3;app.dpiChoisi=3200;app.indiceSeuil=2;
                    app.MemoriserReglages();
                    Verification.Verifier(File.Exists(prefs+".reglages"),"Réglages de souris enregistrés");
                }
                using(var app=new Appli(prefs)){
                    app.anime=false;app.ClientSize=new Size(920,532);
                    var id=new IntPtr(2);app.cache[id]=a;app.active=id;
                    app.ChargerReglages(a);
                    Verification.Verifier(app.choix==1&&app.cm==3&&app.dpiChoisi==3200&&app.indiceSeuil==2,"Réglages de la souris rechargés");
                    app.ChargerReglages(b);
                    Verification.Verifier(app.choix==1&&app.cm==3&&app.indiceSeuil==2,"Souris inconnue sans changement");
                    app.Executer(42);
                    Verification.Verifier(app.cm==2,"Distance DPI mémorisée après clic");
                }
                using(var app=new Appli(prefs)){
                    app.ChargerReglages(a);
                    Verification.Verifier(app.cm==2&&app.choix==1&&app.dpiChoisi==3200,"Dernier réglage conservé pour la souris A");
                    app.ChargerReglages(b);
                    Verification.Verifier(app.cm==2&&app.choix==1,"Réglage de la souris A non appliqué à la souris B");
                }
                using(var app=new Appli(prefs)){
                    app.anime=false;app.ClientSize=new Size(920,532);
                    var idA=new IntPtr(1);var idB=new IntPtr(2);app.cache[idA]=a;app.cache[idB]=b;
                    app.active=idB;app.page=Dpi;app.fini=true;app.testSource=IntPtr.Zero;
                    app.resultats.Add(new Resultat{type=2,dpiReference=1600,source=idA,date=DateTime.Now});
                    Verification.Verifier(app.SourisReglages()==idA,"DPI de référence lié à la souris testée");
                }
            }finally{try{Directory.Delete(dossier,true);}catch(Exception){}}
        }

        internal void VerifierProgression() {
            string dossier=Path.Combine(Path.GetTempPath(),"ObsidianProgression-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dossier);
            try{
                string prefs=Path.Combine(dossier,"preferences-v5.txt"),fichier=Path.Combine(dossier,"historique-v1.txt"),export=Path.Combine(dossier,"export.txt");
                var id=new IntPtr(1);
                using(var app=new Appli(prefs)){
                    app.anime=false;app.ClientSize=new Size(1320,756);
                    app.cache[id]=new Modele("Souris de démonstration","1234:5678","Simulation","cle-demo");app.active=id;
                    app.Aller(Menu);app.Aller(Hz);
                    app.m=new Mesure(0){Cible=4000};
                    for(int i=0;i<app.m.N;++i){
                        int n=392+(int)(6*Math.Sin(i*.6))-(i==22?46:0);
                        for(int j=0;j<n;++j)app.m.Mouvement(app.m.Pret+i*F/10+j*F/4000,id,0,1,0);
                    }
                    app.actif=true;app.Tick(app.m.Pret+app.m.Duree*F);
                    Verification.Verifier(app.historique.Scores.Count==0,"Pas de score avant les trois tests");
                    app.Aller(Dpi);app.dpiChoisi=1600;app.cm=2;app.m=new Mesure(0){ModeDpi=true};
                    app.m.Mouvement(app.m.Pret,id,0,12472,10);app.actif=true;app.FinDpi();
                    app.Aller(Rebond);app.diag=new Diagnostic(Rebond,40);app.m=new Mesure(0){Diagnostic=app.diag};app.actif=true;
                    for(int j=0;j<21;j++){
                        long instant=app.m.Pret+F/5*j;if(j==20)instant-=F*15/100;
                        app.m.Paquet(instant,id,0,0,0,1,0);app.m.Paquet(instant+F/50,id,0,0,0,2,0);
                    }
                    app.FinAvance();
                    Verification.Verifier(app.historique.Scores.Count==1,"Score complet enregistré");
                    var s=app.historique.Scores[0];
                    Verification.Verifier(s.Note==97&&s.Hz==98&&s.Dpi==99&&s.Clic==95&&s.Cle=="cle-demo"&&s.Nom=="Souris de démonstration","Détail du score de progression");
                    app.Aller(Rebond);app.diag=new Diagnostic(Rebond,40);app.m=new Mesure(0){Diagnostic=app.diag};app.actif=true;
                    for(int j=0;j<21;j++){
                        long instant=app.m.Pret+F/5*j;
                        app.m.Paquet(instant,id,0,0,0,1,0);app.m.Paquet(instant+F/50,id,0,0,0,2,0);
                    }
                    app.FinAvance();
                    Verification.Verifier(app.historique.Scores.Count==2&&app.historique.Scores[1].Note==99,"Deuxième score et progression");
                    app.Aller(Rebond);app.diag=new Diagnostic(Rebond,40);app.m=new Mesure(0){Diagnostic=app.diag};app.actif=true;
                    for(int j=0;j<21;j++){
                        long instant=app.m.Pret+F/5*j;
                        app.m.Paquet(instant,id,0,0,0,1,0);app.m.Paquet(instant+F/50,id,0,0,0,2,0);
                    }
                    app.FinAvance();
                    Verification.Verifier(app.historique.Scores.Count==2,"Score identique non dupliqué");
                    app.Aller(Trace);app.diag=new Diagnostic(Trace,40);app.m=new Mesure(0){Diagnostic=app.diag};app.actif=true;
                    app.m.Paquet(app.m.Pret,id,0,5,0,0,0);app.FinAvance();
                    Verification.Verifier(app.historique.Scores.Count==2&&app.resultats.Count==6,"Test annexe sans nouveau score");
                    app.Aller(BilanScore);app.CapturerEcran(null);
                    Verification.Verifier(app.Trouver(500,125)==99,"Accès à la progression depuis le score");
                    app.Executer(99);app.CapturerEcran("progression");
                    Verification.Verifier(app.page==Progression&&app.Trouver(900,122)==BilanScore,"Page de progression");
                }
                using(var app=new Appli(prefs)){
                    app.anime=false;app.ClientSize=new Size(920,532);
                    Verification.Verifier(app.historique.Scores.Count==2&&app.historique.Scores[0].Note==97&&app.historique.Scores[1].Note==99,"Scores rechargés du disque");
                    app.Aller(Progression);app.CapturerEcran(null);
                    Verification.Verifier(app.ExporterFichierHistorique(export)&&File.Exists(export),"Historique exporté");
                }
                string dossierImport=Path.Combine(dossier,"import"),dossierBad=Path.Combine(dossier,"bad");
                Directory.CreateDirectory(dossierImport);Directory.CreateDirectory(dossierBad);
                using(var app=new Appli(Path.Combine(dossierImport,"preferences-v5.txt"))){
                    app.anime=false;app.ClientSize=new Size(920,532);
                    Verification.Verifier(app.ImporterFichierHistorique(Path.Combine(dossier,"export.txt"))&&app.resultats.Count==6&&app.historique.Scores.Count==2,"Historique importé avec ses scores");
                }
                using(var app=new Appli(Path.Combine(dossierImport,"preferences-v5.txt"))){
                    app.anime=false;app.ClientSize=new Size(920,532);
                    Verification.Verifier(app.resultats.Count==6&&app.ImporterFichierHistorique(Path.Combine(dossier,"export.txt"),false)&&app.resultats.Count==6&&app.historique.Scores.Count==2,"Import avec remplacement confirmé");
                }
                string dossierScores=Path.Combine(dossier,"scores");Directory.CreateDirectory(dossierScores);
                var seuls=new List<string>();
                foreach(string l in File.ReadAllLines(export))if(l.StartsWith("OBSH2")||l.StartsWith("S\t"))seuls.Add(l);
                string fichierScores=Path.Combine(dossierScores,"scores.txt");File.WriteAllLines(fichierScores,seuls.ToArray());
                using(var app=new Appli(Path.Combine(dossierScores,"preferences-v5.txt"))){
                    app.anime=false;app.ClientSize=new Size(920,532);
                    Verification.Verifier(app.ImporterFichierHistorique(fichierScores)&&app.resultats.Count==0&&app.historique.Scores.Count==2,"Import de scores seuls accepté");
                    app.Aller(Histo);app.CapturerEcran(null);
                    Verification.Verifier(app.Trouver(760,120)==88,"Effacement accessible avec scores seuls");
                }
                File.WriteAllText(Path.Combine(dossierBad,"bad.txt"),"pas un historique\r\n");
                using(var app=new Appli(Path.Combine(dossierBad,"preferences-v5.txt"))){
                    Verification.Verifier(!app.ImporterFichierHistorique(Path.Combine(dossierBad,"bad.txt"))&&app.resultats.Count==0,"Import illisible refusé");
                }
                string[] lignes=File.ReadAllLines(fichier);
                File.WriteAllLines(fichier,new[]{lignes[0],"S\t!!!\t0\t999\t0\t0\t0\t0\t0\tYQ==\tYQ=="});
                using(var app=new Appli(prefs))Verification.Verifier(app.historique.Scores.Count==0&&app.resultats.Count==0&&app.historique.Invalide,"Score invalide ignoré");
            }finally{try{Directory.Delete(dossier,true);}catch(Exception){}}
        }

        internal void VerifierHistorique() {
            string dossier=Path.Combine(Path.GetTempPath(),"ObsidianHistorique-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dossier);
            try{
                string prefs=Path.Combine(dossier,"preferences-v5.txt"),fichier=Path.Combine(dossier,"historique-v1.txt");
                var id=new IntPtr(1);
                using(var app=new Appli(prefs)){
                    app.anime=false;app.ClientSize=new Size(920,532);
                    app.cache[id]=new Modele("Souris de démonstration","","Simulation");app.active=id;
                    app.Aller(Menu);app.Aller(Hz);
                    app.m=new Mesure(0){Cible=4000};
                    for(int i=0;i<app.m.N;++i){
                        int n=392+(int)(6*Math.Sin(i*.6))-(i==22?46:0);
                        for(int j=0;j<n;++j)app.m.Mouvement(app.m.Pret+i*F/10+j*F/4000,id,0,1,0);
                    }
                    app.actif=true;app.Tick(app.m.Pret+app.m.Duree*F);
                    Verification.Verifier(app.fini&&app.resultats.Count==1,"Résultat de fréquence enregistré");
                    app.Aller(Dpi);app.dpiChoisi=1600;app.cm=2;
                    app.m=new Mesure(0){ModeDpi=true};
                    app.m.Mouvement(app.m.Pret,id,0,12472,10);app.actif=true;app.FinDpi();
                    Verification.Verifier(app.fini&&app.resultats.Count==2&&File.Exists(fichier),"Historique enregistré sur le disque");
                }
                using(var app=new Appli(prefs)){
                    app.anime=false;app.ClientSize=new Size(920,532);
                    Verification.Verifier(app.resultats.Count==2,"Historique rechargé au lancement");
                    var d=app.resultats[0];
                    Verification.Verifier(d.titre=="DPI réels"&&d.type==2&&d.dpiReference==1600&&Math.Abs(d.dpiMesure-1583.944)<0.01&&d.detail.StartsWith("20 cm"),"Référence DPI conservée");
                    var r=app.resultats[1];
                    Verification.Verifier(r.type==1&&r.titre=="Fréquence"&&r.score=="3 912,00 Hz"&&r.detail.StartsWith("5 s")&&r.moyenne==3912&&r.stabilite==98&&r.meilleure==3923&&r.cible==4000&&r.duree==5&&r.pauses==0&&r.volumes!=null&&r.volumes.Length==50&&r.souris!=null&&r.souris.Nom=="Souris de démonstration"&&r.texte.Contains("Stabilité"),"Champs de l’historique conservés");
                    Verification.Verifier(r.generation==-1&&r.source==IntPtr.Zero&&r.date.Date==DateTime.Today,"Historique hors session");
                    IntPtr autre=new IntPtr(7);
                    app.cache[autre]=new Modele("Souris de démonstration","","Simulation");app.active=autre;
                    app.Aller(Histo);app.CapturerEcran("historique");
                    Verification.Verifier(app.Trouver(100,220)==100&&app.Trouver(101,280)==101&&app.Trouver(20,220)<0,"Ligne de l’historique cliquable");
                    app.Aller(BilanScore);
                    Verification.Verifier(app.ScoreActuel().Nombre==0&&app.ScoreActuel().Note==-1,"Score de la nouvelle session isolé");
                    app.Aller(Avances);app.Aller(Comparatif);
                    Verification.Verifier(app.Dernier(4000)==null,"Comparateur de la nouvelle session isolé");
                    Verification.Verifier(app.Tableau().Contains("Fréquence")&&app.Tableau().Contains("DPI réels")&&app.Tableau().Contains("Souris de démonstration"),"Export CSV avec l’historique");
                }
                File.AppendAllText(fichier,"ligne invalide\r\n");
                using(var app=new Appli(prefs))Verification.Verifier(app.resultats.Count==2,"Ligne invalide ignorée");
                string[] contenu=File.ReadAllLines(fichier);
                File.WriteAllLines(fichier,new[]{"OBSH1"});
                using(var app=new Appli(prefs)){
                    Verification.Verifier(app.resultats.Count==0&&!app.historique.Invalide,"Fichier vide sans résultat");
                    app.resultats.Add(new Resultat{type=1,titre="Test;\"x\"",score="=1+1",detail="ligne1\r\nligne2",date=DateTime.Now});
                    string csv=app.Tableau();
                    Verification.Verifier(csv.Contains("\"Test;\"\"x\"\"\"")&&csv.Contains("\"'=1+1\"")&&csv.Contains("\"ligne1 ligne2\""),"Cellules CSV échappées");
                    app.resultats.Clear();
                    for(int i=0;i<105;i++)app.resultats.Add(new Resultat{type=1,titre="Fréquence",score=i+" Hz",detail="essai "+i,date=DateTime.Now.AddSeconds(-i)});
                    app.historique.Sauver(app.resultats);
                }
                using(var app=new Appli(prefs))Verification.Verifier(app.resultats.Count==100&&app.resultats[0].score=="0 Hz"&&app.resultats[99].score=="99 Hz","Limite de 100 résultats");
                using(var app=new Appli(prefs))app.historique.Effacer();
                Verification.Verifier(!File.Exists(fichier),"Effacement de l’historique");
                File.WriteAllText(fichier,"pas un historique\r\n"+String.Join("\r\n",contenu));
                using(var app=new Appli(prefs)){
                    Verification.Verifier(app.resultats.Count==0&&app.historique.Invalide,"Fichier illisible signalé");
                    app.anime=false;app.ClientSize=new Size(920,532);app.Aller(Histo);app.CapturerEcran(null);
                    Verification.Verifier(app.Trouver(760,120)==88,"Effacement d’un fichier illisible accessible");
                    app.historique.Effacer();
                    Verification.Verifier(!app.historique.Invalide&&!File.Exists(fichier),"Fichier illisible supprimé");
                }
                string prefsTheme=Path.Combine(dossier,"theme-v5.txt");
                using(var app=new Appli(prefsTheme)){
                    app.anime=false;app.ClientSize=new Size(920,532);app.demarre=true;app.theme=9;app.accent=Col(0x7fe7df);app.Sauver();
                }
                using(var app=new Appli(prefsTheme))
                    Verification.Verifier(app.theme==9&&app.accent.ToArgb()==Col(0x7fe7df).ToArgb(),"Thème illustré enregistré dans les préférences");
                File.WriteAllLines(prefsTheme,new[]{"OBS4","99","0","1","1","2","1","1","0","920","532","","END","COMPACT56"});
                using(var app=new Appli(prefsTheme))Verification.Verifier(app.theme==4,"Thème hors plage ignoré");
            }finally{try{Directory.Delete(dossier,true);}catch(Exception){}}
        }
    }
}
