using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Reflection;
[assembly: AssemblyTitle("Obsidian Mouse Lab")]
[assembly: AssemblyProduct("Obsidian Mouse Lab")]
[assembly: AssemblyDescription("Tests de souris hors ligne sous Windows")]
[assembly: DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
namespace TestSouris
{
    internal sealed class Resultat
    {
        public string titre, score, detail, texte;
        public IntPtr source;
        public int generation,cible,stabilite,meilleure;
        public double moyenne, dpiMesure;
        public int type, dpiReference, paires, alertes, seuil, duree, pauses;
        public int[] volumes;
        public Modele souris;
        public string Description {get{return souris==null?"Modèle non identifié":souris.Libelle;}}
        public DateTime date=DateTime.Now;
    }
    internal sealed partial class Appli:Form
    {
        [DllImport("user32.dll")]static extern bool SetProcessDPIAware();
        [DllImport("user32.dll")]static extern bool SetProcessDpiAwarenessContext(IntPtr mode);
        int dureeHz=5;
        HistoriqueLocal historique;
        [STAThread]static void Main(){
            if(!SetProcessDpiAwarenessContext(new IntPtr(-4)))SetProcessDPIAware();Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
            using(var f=new Appli())Application.Run(f);
        }
        const int Rail=108,W=1080+Rail,H=680;
        new const int Menu=0;
        const int Hz=1,Dpi=2,Cps=3,Reaction=4,Visee=5,Pc=6,Histo=7;
        static readonly string[] noms={"Tests","Fréquence","DPI réels","Vitesse de clic","Réflexes","Précision","Mon PC","Historique","","","","","","","","","","","Avancés","Style","Comparateur de fréquences","Boutons et molette","Doubles clics","Trajectoire","Mouse Lab","Ressources","","Score","Confidentialité","Progression","","","","","Qualité du capteur"};
        static readonly string[] labels={"","","Distance sur le tapis","Clics par seconde","Temps de réaction","15 cibles à toucher"};
        static readonly int[] paliers={1000,2000,4000,8000},distances={5,10,20,30};
        readonly Random hasard=new Random();
        readonly Horizon art=new Horizon();
        readonly Materiel pc=new Materiel();
        readonly Entree raw=new Entree();
        readonly Timer timer=new Timer();
        readonly List<Resultat> resultats=new List<Resultat>();
        readonly List<double> reactions=new List<double>();
        readonly List<Etat> stats=new List<Etat>();
        readonly Stopwatch atmos=Stopwatch.StartNew();
        readonly List<Zone> zones=new List<Zone>();

        struct Zone {public RectangleF rect;public int id;}
        int page,choix=2,cm=1,nb,erreurs,numero,clavier=-1;
        string remarque="";
        bool actif,fini,anime=true,signal,peindreSignal;
        long depart,maintenant,prochain,dernierPc;
        Mesure m;
        PointF cible;
        int survol=-1;
        static long T{get{return Stopwatch.GetTimestamp();}}
        static long F{get{return Mesure.F;}}
        static double S(long t){return t/(double)Mesure.F;}
        string Num(double n,int dec=0){return n.ToString("N"+dec,langue==1?Mesure.En:Mesure.Fr).Replace('\u00a0',' ').Replace('\u202f',' ');}
        internal Appli():this(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"ObsidianSouris","preferences-v5.txt")){}
        internal Appli(string destination){
            fichier=destination;profils=new Profils(destination);
            if(destination!=null&&Path.GetFileName(destination)=="preferences-v5.txt"&&!File.Exists(destination))
                fichier=Path.Combine(Path.GetDirectoryName(destination),"preferences-v4.txt");
            Charger();fichier=destination;
            historique=new HistoriqueLocal(String.IsNullOrEmpty(destination)?null:Path.Combine(Path.GetDirectoryName(destination),"historique-v1.txt"));
            historique.Charger(resultats);usage.Lire(T);
            Text=L("Obsidian   •   Souris & performances","Obsidian   •   Mouse & performance");
            BackColor=Col(0x09090b);
            Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            DoubleBuffered=true; KeyPreview=true;
            AutoScaleMode=AutoScaleMode.None;MaximizeBox=true;ResizeRedraw=true;
            FormBorderStyle=FormBorderStyle.Sizable;StartPosition=FormStartPosition.CenterScreen;
            Rectangle r=Screen.FromPoint(Cursor.Position).WorkingArea;
            MinimumSize=new Size(Math.Min(805,r.Width-10),Math.Min(490,r.Height-10));
            if(fenetre.Width==0||fenetre.Height==0)fenetre=TailleInitiale(r);
            ClientSize=new Size(Math.Min(fenetre.Width,r.Width-20),Math.Min(fenetre.Height,r.Height-50));
            fenetre=ClientSize;Redimensionner();
            timer.Interval=15;timer.Tick+=delegate{Tick(T);};timer.Start();
        }
        void Aller(int vers){
            if(vers==BilanScore){
                sourceScore=fini&&resultats.Count>0?resultats[0].source:page==Lab?CibleLab:active;
                nomPublic=false;
            }
            if(vers==Histo)nomPublic=false;
            if(page==Lab)QuitterLab();
            if(page==Qualite){raw.Ecoute=null;qualite=null;}
            if(vers==Lab)InitialiserLab();
            infos=false;aide=false;testSource=IntPtr.Zero;
            actif=fini=signal=peindreSignal=false;remarque="";m=null;page=vers;numero=0;timer.Interval=15;
            if(page==Pc){pc.Reinitialiser();stats.Clear();pc.Lancer(langue==1);dernierPc=T;}
            if((page==Menu||page==Perso)&&anime)atmos.Start();else atmos.Stop();
            Rafraichir();
        }
        void Rafraichir(){
            presse=ancienSurvol=trancheVue=-1;clavier=-1;survol=-1;Cursor=Cursors.Default;zones.Clear(); Invalidate();
        }
        void Commencer(){
            if(actif)return;
            infos=false;aide=false;clavier=-1;testSource=IntPtr.Zero;
            fini=false;remarque="";nb=erreurs=0;reactions.Clear();signal=peindreSignal=false;depart=0;
            maintenant=T;
            if(page==Qualite){
                if(!raw.Ouvrir(Handle)){remarque="Lecture de la souris indisponible.";Rafraichir();return;}
                qualite=new QualiteTest(maintenant,langue==1);raw.Ecoute=RecevoirQualite;
                actif=true;timer.Interval=15;Rafraichir();return;
            }
            if(page==Hz||page==Dpi||ModeAvance){
                if(!raw.Ouvrir(Handle)){remarque="Lecture de la souris indisponible.";Rafraichir();return;}
                m=new Mesure(page==Hz?maintenant:maintenant-2*F,page==Hz?dureeHz:5){Cible=paliers[choix],ModeDpi=page==Dpi};
                if(ModeAvance){diag=new Diagnostic(page,seuils[indiceSeuil]);m.Diagnostic=diag;}
            }
            if(page==Reaction)Attente(maintenant);
            if(page==Visee)NouvelleCible();
            actif=true;timer.Interval=page==Reaction?10:15;Rafraichir();
        }
        void Attente(long t){signal=peindreSignal=false; prochain=t+(long)(F*(1.15+hasard.NextDouble()*2.2));}
        void NouvelleCible(){
            PointF pt;
            do {pt=new PointF(hasard.Next(40,932),hasard.Next(292,532));}
            while(Math.Abs(pt.X-cible.X)+Math.Abs(pt.Y-cible.Y)<150);
            cible=pt;
        }
        void Annuler(string message){
            actif=fini=signal=peindreSignal=false;m=null;remarque=message;timer.Interval=15;
            if(page==Qualite)raw.Ecoute=null;
            Rafraichir();
        }
        void Fin(string score,string detail,string texte){
            actif=false;fini=true;timer.Interval=15;
            if(page==Qualite)raw.Ecoute=null;
            if(m!=null&&m.Demarree)testSource=m.Souris;
            if(testSource==IntPtr.Zero)testSource=active;
            Identifier(testSource);Modele identite;cache.TryGetValue(testSource,out identite);
            if(identite!=null&&surnoms.ContainsKey(testSource))identite=new Modele(surnoms[testSource]+" ("+identite.Nom+")",identite.Code,identite.Origine);
            resultats.Insert(0,new Resultat{type=page,titre=noms[page],score=score,detail=detail,source=testSource,souris=identite,generation=generation,
                texte=texte??("Obsidian  •  "+Mot(noms[page])+"\r\n"+score+"\r\n"+detail)});
            if(page==Hz&&m!=null){
                var r=resultats[0];r.cible=m.Cible;r.stabilite=m.Stabilite;r.meilleure=m.Meilleure(m.N);r.moyenne=m.Moyenne;
                r.volumes=(int[])m.Tranches.Clone();r.duree=m.Duree;r.pauses=m.Pauses();
            }
            if(page==Rebond&&diag!=null){
                var r=resultats[0];r.paires=diag.Paires;r.alertes=diag.Anomalies;r.seuil=diag.Seuil;
            }
            if(resultats.Count>HistoriqueLocal.Maximum)resultats.RemoveAt(HistoriqueLocal.Maximum);
            if(page==Hz||page==Dpi||page==Rebond)AjouterScore();
            if(!historique.Sauver(resultats))remarque="Historique non enregistré. Vérifie l’accès au dossier local.";
            Rafraichir();
        }
        void FinDpi(){
            if(!actif||page!=Dpi)return;
            if(m.Erreur){Annuler("Mesure interrompue. Vérifie la connexion.");return;}
            if(Math.Abs(m.Dx)<20){Annuler("Déplacement trop court. Déplace la souris horizontalement.");return;}
            double d=Math.Abs(m.Dx)*2.54/distances[cm];
            string exp=distances[cm]+" cm   ·   "+Num(Math.Abs(m.Dx))+L(" pas horizontaux"," horizontal counts");
            if(Math.Abs(m.Dy)>.10*Math.Abs(m.Dx))exp+=L("   ·   Trajet incliné, refais un essai.","   ·   Angled path, try again.");
            Fin(Num(d)+" DPI",exp,null);
            resultats[0].dpiMesure=d;
            resultats[0].dpiReference=Math.Abs(m.Dy)>.10*Math.Abs(m.Dx)?-1:dpiChoisi;
            AjouterScore();
            if(!historique.Sauver(resultats))remarque="Historique non enregistré. Vérifie l’accès au dossier local.";
        }
        float ligneRail=82,debutRail=82,finRail=82;
        long transitionRail,dernierHz;
        float PositionRail(float ligne){
            if(!anime||actif||!Visible){transitionRail=0;ligneRail=finRail=ligne;return ligne;}
            if(finRail!=ligne){debutRail=ligneRail;finRail=ligne;transitionRail=T;}
            if(transitionRail==0)return finRail;
            double k=Math.Min(1,S(T-transitionRail)/.085);
            if(k>=1)transitionRail=0;
            return ligneRail=debutRail+(finRail-debutRail)*(float)(k*k*(3-2*k));
        }
        void Tick(long t){
            maintenant=t;
            if(WindowState==FormWindowState.Minimized)return;
            if(Intro){
                if(S(t-lancement)>=1.18)lancement=0;
                Invalidate();return;
            }
            bool actualise=!actif&&usage.Lire(t);
            if(page==Lab)RafraichirLab(t,actualise);
            if(page==Ressources&&actualise)Invalidate();
            if(page==Pc){
                if(t-dernierPc>=F*2){pc.Lancer(langue==1);dernierPc=t;}
                Etat etat=pc.Actuel;
                if(stats.Count==0||stats[stats.Count-1]!=etat){stats.Add(etat);if(stats.Count>40)stats.RemoveAt(0);Invalidate();}
            }
            if(!actif){
                bool mobile=anime&&!infos&&ContainsFocus&&(page==Menu||page==Perso&&EstTheme(survol));
                bool animationCourte=anime&&debutSurvol!=0&&t-debutSurvol<F/10;
                bool fondAnime=anime&&!infos&&ContainsFocus&&page==Menu&&GalerieAnimee();
                if(transitionRail!=0||animationCourte)Invalidate();
                else if(page==Perso&&mobile||fondAnime)Invalidate();
                int delai=animationCourte||transitionRail!=0?33:page==Lab?15:page==Perso&&mobile?33:fondAnime?85:100;
                if(timer.Interval!=delai)timer.Interval=delai;
                return;
            }
            if(page==Trace&&m!=null&&m.Demarree&&t-m.Debut>=10*F){FinAvance();return;}
            if(page==Qualite&&qualite!=null){
                if(t>=qualite.Pret&&!qualite.Demarree)qualite.Demarrer(qualite.Pret);
                if(qualite.Demarree&&t-qualite.Debut>=QualiteTest.Duree*F){FinQualite();return;}
                Invalidate();return;
            }
            if(m!=null&&m.Erreur){Annuler("Erreur de lecture. Rebranche la souris et réessaie.");return;}
            if(page==Hz){
                if(m.TranchesFinies(t)==m.N){
                    string info=m.Duree+L(" s   ·   Meilleure seconde  "," s   ·   Best second  ")+Num(m.Meilleure(m.N))+" Hz   ·   "+L("Cible  ","Target  ")+Num(m.Cible)+" Hz   ·   "+m.Stabilite+"/100";
                    Fin(Num(m.Moyenne,2)+" Hz",info,m.Bilan(langue==1));return;
                }
                if(!m.Demarree&&t>m.Pret+10*F){Annuler("Aucun mouvement détecté. Vérifie ta souris.");return;}
            }
            if(page==Cps&&depart!=0&&t-depart>=5*F){Fin(Num(nb/5.0,1)+L(" clics/s"," clicks/s"),L(nb+" clics gauches en 5 secondes",nb+" left clicks in 5 seconds"),null);return;}
            if(page==Reaction&&!signal&&t>=prochain)peindreSignal=true;
            if(page!=Reaction||peindreSignal){
                if(page==Hz){
                    if(t-dernierHz<F/30)return;
                    dernierHz=t;
                }
                Invalidate();
            }
        }
        bool ZoneActionContient(float x,float y){
            if(Immersif)return x>=CarteImmX&&x<=CarteImmX+CarteImmL&&y>=CarteImmY&&y<=CarteImmY+CarteImmH;
            return x>=48&&x<=1032&&y>=202&&y<=550;
        }
        bool ZoneActionActive(float x,float y){
            return actif&&page>=Cps&&page<=Visee&&ZoneActionContient(x,y);
        }
        void ActionZone(float x,float y,long t){
            if(!actif||page<Cps||page>Visee||!ZoneActionContient(x,y))return;
            if(testSource==IntPtr.Zero&&page>=Cps&&page<=Visee)testSource=active;
            if(page==Cps){
                if(depart==0)depart=t;
                if(t-depart<5*F)nb++;
            }
            if(page==Reaction){
                if(!signal){erreurs++;Attente(t);remarque="Trop tôt ! Attends le vert.";}
                else{
                    reactions.Add(S(t-depart)*1000);nb++;remarque="";Attente(t);
                    if(nb==5){
                        double somme=0,mini=Double.MaxValue;var valeurs=new List<string>();
                        foreach(double v in reactions){somme+=v;mini=Math.Min(mini,v);valeurs.Add(Num(v));}
                        string score=Num(somme/5)+" ms";
                        string d=L("Meilleur temps  ","Best time  ")+Num(mini)+" ms   ·   "+L("Faux départs  ","False starts  ")+erreurs;
                        Fin(score,d,L("Réflexes  •  Moyenne ","Reaction time  •  Average ")+score+"\r\n"+d+"\r\n"+L("Essais en ms   ","Attempts in ms   ")+String.Join(" / ",valeurs.ToArray()));
                    }
                }
            }
            if(page==Visee&&depart!=0){
                double a=x-cible.X,b=y-cible.Y,rayon=Immersif?29:22;
                if(a*a+b*b<=rayon*rayon){nb++;if(nb==15){
                    Fin(Num(100.0*nb/(nb+erreurs),1)+" %",L("15 cibles en ","15 targets in ")+Num(S(t-depart),2)+" s   ·   "+erreurs+(erreurs==1?L(" clic manqué"," missed click"):L(" clics manqués"," missed clicks")),null);
                }else NouvelleCible();}
                else erreurs++;
            }
            Invalidate();
        }
        void Executer(int id){
            if(id==BilanScore||id==ViePrivee){Aller(id);return;}
            if(id==85){ReglerDpi();return;}
            if(id==86){ExporterScore();return;}
            if(id==87){nomPublic=!nomPublic;Invalidate();return;}
            if(id==88){ViderSession();return;}
            if(id==90){Aller(Hz);Commencer();return;}
            if(id==89){Compacter();return;}
            if(id==99){Aller(Progression);return;}
            if(id==97){aide=false;Rafraichir();return;}
            if(id==95){ImporterHistorique();return;}
            if(id==96){ExporterHistorique();return;}
            if(id==98){ExporterRapport();return;}
            if(id==34){Aller(Qualite);return;}
            if(id==200||id==201){int v=id-200;if(langue!=v){langue=v;infos=false;selection=IntPtr.Zero;Sauver();Rafraichir();}return;}
            if(id==81||id==82){dureeHz=id==81?5:15;Invalidate();return;}
            if(id==83||id==84){Defiler(id==83?-1:1);return;}
            if(id>=300||id>=24&&id<=26){ActionLab(id);return;}
            if(id==16){selection=active;infos=!infos;Rafraichir();return;}
            if(id==17){Surnom();return;}
            infos=false;
            if(id>=100){Copier(id-100);return;}
            if(id>=40&&id<44){cm=id-40;MemoriserReglages();Sauver();Invalidate();return;}
            if(id>=18&&id<=23){Aller(id);return;}
            if(id>=50&&id<=53){choix=id-50;MemoriserReglages();Sauver();Aller(Hz);Commencer();return;}
            if(id>=54&&id<=56){indiceSeuil=id-54;MemoriserReglages();Sauver();Invalidate();return;}
            if(id>=60&&id<=80||EstTheme(id)){Personnaliser(id);Rafraichir();return;}
            if(id>=30&&id<34){choix=id-30;MemoriserReglages();Sauver();Invalidate();return;}
            switch(id){
                case 8:anime=!anime;if(anime&&(page==Menu||page==Perso))atmos.Start();else atmos.Stop();Sauver();break;
                case 9:if(page==Menu)Aller(Hz);Commencer();break;
                case 10:Annuler("Test annulé.");break;
                case 11:Copier(0);break;
                case 12:if(numero>0)numero--;break;
                case 13:if((numero+1)*6<resultats.Count)numero++;break;
                case 14:Exporter();break;
                case 15:FinDpi();break;
                default:if(id>=0&&id<=7)Aller(id);break;
            }
            Invalidate();
        }
        void Copier(int i){
            if(i>=resultats.Count)return;
            try{Clipboard.SetText(resultats[i].texte+"\r\n"+L("Souris   ","Mouse   ")+resultats[i].Description);remarque="Résultat copié.";}catch(Exception){remarque="Copie indisponible.";}
            Invalidate();
        }
        void Exporter(){
            using(var d=new SaveFileDialog{FileName=L("Obsidian-","Obsidian-")+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".csv",Filter=L("Tableau CSV|*.csv","CSV table|*.csv"),OverwritePrompt=true}){
                if(d.ShowDialog(this)!=DialogResult.OK)return;
                try{
                    File.WriteAllText(d.FileName,Tableau(),new UTF8Encoding(true));remarque="CSV enregistré.";
                }catch(Exception){remarque="Enregistrement impossible.";}
            }
        }
        bool ExporterFichierHistorique(string chemin){
            bool ok=HistoriqueLocal.Ecrire(chemin,resultats,historique.Scores);
            remarque=ok?"Historique exporté.":"Échec de l’export. Vérifie le dossier de destination.";
            return ok;
        }
        void ExporterHistorique(){
            using(var d=new SaveFileDialog{FileName=L("Obsidian-Historique-","Obsidian-History-")+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".txt",Filter=L("Historique Obsidian|*.txt","Obsidian history|*.txt"),OverwritePrompt=true}){
                if(d.ShowDialog(this)!=DialogResult.OK)return;
                ExporterFichierHistorique(d.FileName);
            }
            Rafraichir();
        }
        bool ImporterFichierHistorique(string chemin,bool confirmer=true){
            var res=new List<Resultat>();var sc=new List<ScoreSession>();
            if(!HistoriqueLocal.Lire(chemin,res,sc)){remarque="Fichier d’historique illisible ou vide.";return false;}
            if(confirmer&&resultats.Count!=0&&MessageBox.Show(this,L("Remplacer l’historique actuel par le fichier importé ? Les exports déjà créés sont conservés.","Replace the current history with the imported file? Existing exports are kept."),
                    L("Importer l’historique","Import history"),MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes){remarque="";return false;}
            resultats.Clear();resultats.AddRange(res);
            historique.Scores.Clear();historique.Scores.AddRange(sc);
            m=null;diag=null;nomPublic=false;numero=0;sourceScore=IntPtr.Zero;
            remarque=historique.Sauver(resultats)?"Historique importé.":"Historique importé, mais non enregistré localement.";
            return true;
        }
        void ImporterHistorique(){
            using(var d=new OpenFileDialog{Title=L("Importer un historique","Import a history file"),Filter=L("Historique Obsidian|*.txt|Tous les fichiers|*.*","Obsidian history|*.txt|All files|*.*"),CheckFileExists=true}){
                if(d.ShowDialog(this)!=DialogResult.OK){Rafraichir();return;}
                ImporterFichierHistorique(d.FileName);
            }
            Rafraichir();
        }
        static string TexteCsv(string valeur){
            string s=(valeur??"").Replace("\r\n"," ").Replace('\r',' ').Replace('\n',' ').Trim();
            if(s.Length>0&&"=+-@".IndexOf(s[0])>=0)s="'"+s;
            return "\""+s.Replace("\"","\"\"")+"\"";
        }
        string Tableau(){
            var s=new StringBuilder(L("Heure;Test;Résultat;Détails;Cible Hz;Moyenne Hz;Meilleure seconde Hz;Stabilité sur 100;Souris\r\n","Time;Test;Result;Details;Target Hz;Average Hz;Best second Hz;Stability out of 100;Mouse\r\n"));
            foreach(var a in resultats){
                s.AppendLine(a.date.ToString("dd/MM/yyyy HH:mm:ss")+";"+TexteCsv(Mot(a.titre))+";"+TexteCsv(a.score)+";"+TexteCsv(a.detail)+";"+(a.cible>0?a.cible+";"+a.moyenne.ToString("0.00",Mesure.Fr)+";"+a.meilleure+";"+a.stabilite:";;;")+";"+TexteCsv(a.Description));
            }
            return s.ToString();
        }
        int Trouver(float x,float y){
            for(int i=zones.Count-1;i>=0;i--)if(zones[i].rect.Contains(x,y))return zones[i].id;
            return -1;
        }
        protected override void OnMouseMove(MouseEventArgs e){
            float lx=(e.X-origineX)/zoom-Rail,ly=(e.Y-origineY)/zoom;
            int id=Trouver(lx,ly);
            if(page==Hz&&fini){
                int tranche=TrancheSous(lx,ly);
                if(tranche!=trancheVue){trancheVue=tranche;Invalidate();}
            }
            if(id!=survol||clavier>=0){if(page==Perso&&EstTheme(id)&&timer.Interval>15)timer.Interval=15;clavier=-1;Survoler(id);Invalidate();}
            Cursor=id>=0||ZoneActionActive(lx,ly)?Cursors.Hand:Cursors.Default;
            base.OnMouseMove(e);
        }
        protected override void OnMouseLeave(EventArgs e){
            base.OnMouseLeave(e);
            if(trancheVue>=0||survol>=0){trancheVue=-1;Survoler(-1);Invalidate();}
        }
        protected override void OnMouseDown(MouseEventArgs e){
            long t=T;
            if(Intro){lancement=0;Rafraichir();return;}
            if(e.Button==MouseButtons.Left){
                float x=(e.X-origineX)/zoom-Rail,y=(e.Y-origineY)/zoom;int id=Trouver(x,y);
                if(aide&&id!=97){aide=false;Rafraichir();}
                else if(page==Lab&&listeLab&&id<0){FermerListe();}
                else if(infos&&id!=17){infos=false;Rafraichir();}
                else if(id>=0&&!actif){presse=id;Survoler(id);Invalidate();}
                else if(id>=0)Executer(id);else ActionZone(x,y,t);
            }
            base.OnMouseDown(e);
        }
        protected override void OnMouseUp(MouseEventArgs e){
            if(e.Button==MouseButtons.Left&&presse>=0){
                int id=presse;presse=-1;Invalidate();
                if(id==Trouver((e.X-origineX)/zoom-Rail,(e.Y-origineY)/zoom))Executer(id);
            }
            base.OnMouseUp(e);
        }
        protected override void OnMouseCaptureChanged(EventArgs e){
            if(!Capture&&presse>=0){presse=-1;Invalidate();}
            base.OnMouseCaptureChanged(e);
        }
        protected override bool ProcessCmdKey(ref Message e,Keys key){
            if((e.LParam.ToInt64()&0x40000000)!=0&&(key==Keys.Enter||key==Keys.Space||key==Keys.F11))return true;
            if(Intro&&(key==Keys.Escape||key==Keys.Enter||key==Keys.Space)){lancement=0;Rafraichir();return true;}
            if(key==Keys.F1&&!actif&&!Immersif){BasculerAide();return true;}
            if(aide&&key==Keys.Escape){BasculerAide();return true;}
            if(page==Lab&&listeLab&&key==Keys.Escape){FermerListe();return true;}
            if(!Intro&&!infos&&(page==Menu||page==Perso)&&(key==Keys.Left||key==Keys.Right)&&clavier<0){
                Defiler(key==Keys.Left?-1:1);return true;
            }
            if(!actif&&(key==(Keys.Control|Keys.D0)||key==(Keys.Control|Keys.NumPad0))){lancement=0;Compacter();return true;}
            if(key==Keys.F11&&!actif){lancement=0;BasculerEcran();return true;}
            if(ModeAvance&&actif&&(key==Keys.Space||key==Keys.Enter)){FinAvance();return true;}
            if(infos&&(key==Keys.Escape||key==Keys.Enter||key==Keys.Space)){if(key!=Keys.Escape&&clavier>=0&&clavier<zones.Count&&zones[clavier].id==17)Surnom();else{infos=false;Rafraichir();}return true;}
            if(key==Keys.Escape){if(actif)Annuler("Test annulé.");else if(ModeAvance||page==Comparatif)Aller(Avances);else if(page==Progression)Aller(BilanScore);else if(page==Menu&&plein)BasculerEcran();else Aller(Menu);return true;}
            if(key==Keys.Space&&page==Dpi&&actif){FinDpi();return true;}
            if(page==BilanScore&&key==(Keys.Control|Keys.S)){ExporterScore();return true;}
            if(key==(Keys.Control|Keys.C)&&fini){Copier(0);return true;}
            if(key==Keys.Tab||key==(Keys.Shift|Keys.Tab)){
                if(zones.Count>0){clavier=(clavier+(key==Keys.Tab?1:-1)+zones.Count)%zones.Count;Invalidate();}return true;
            }
            if(key==Keys.Enter||key==Keys.Space){
                if(clavier>=0&&clavier<zones.Count)Executer(zones[clavier].id);
                else if(!actif&&(page<=Visee||ModeAvance))Executer(9);
                return true;
            }
            return base.ProcessCmdKey(ref e,key);
        }
        protected override void WndProc(ref Message msg){
            if(msg.Msg==0xff&&raw!=null){
                raw.Lire(msg.LParam,actif?m:null);
                Observer(raw.Derniere);
            }
            if(msg.Msg==0xfe&&raw!=null){
                generation++;nomPublic=false;sourceScore=IntPtr.Zero;cache.Remove(msg.LParam);recherches.Clear();surnoms.Remove(msg.LParam);
                if(active==msg.LParam)active=IntPtr.Zero;
                selection=IntPtr.Zero;infos=false;
                PeripheriqueLab(msg.LParam,msg.WParam.ToInt64()==2);
                if(actif&&msg.WParam.ToInt64()==2&&(testSource==msg.LParam||m!=null&&m.Demarree&&m.Souris==msg.LParam))Annuler("Souris déconnectée.");
                Detecter();Invalidate();
            }
            base.WndProc(ref msg);
        }
        protected override void OnDeactivate(EventArgs e){
            presse=-1;foreach(var p in mesuresLab.Values)p.Relacher();
            if(actif)Annuler("Garde cette fenêtre au premier plan pendant le test.");
            base.OnDeactivate(e);
        }
        protected override void Dispose(bool disposing){
            if(disposing){timer.Dispose();raw.Dispose();usage.Dispose();FermerCaches();art.Dispose();if(photo!=null)photo.Dispose();if(fondGalerie!=null)fondGalerie.Dispose();if(voileGalerie!=null)voileGalerie.Dispose();if(galerieStatique!=null)galerieStatique.Dispose();if(fondImmersif!=null)fondImmersif.Dispose();}
            base.Dispose(disposing);
        }
    }
}
