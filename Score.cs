using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Windows.Forms;
using System.Collections.Generic;

namespace TestSouris {
    // Mesures de la session, uniquement pour une même interface restée connectée.
    internal sealed class Synthese {
        public Resultat hz, dpi, clic;
        public int Nombre {get{return (hz!=null?1:0)+(DpiValide?1:0)+(ClicValide?1:0);}}
        public bool DpiValide {get{return dpi!=null&&dpi.dpiReference>0&&dpi.dpiMesure>0;}}
        public bool ClicValide {get{return clic!=null&&clic.paires>=19;}}
        public double Fidelite {get{return DpiValide?Math.Max(0,100-100*Math.Abs(dpi.dpiMesure/dpi.dpiReference-1)):0;}}
        public double Regulier {get{return ClicValide?100.0*(clic.paires-clic.alertes)/clic.paires:0;}}
        public int Note {get{return Nombre==3?(int)Math.Round(.50*hz.stabilite+.25*Fidelite+.25*Regulier,MidpointRounding.AwayFromZero):-1;}}
        internal Synthese(List<Resultat> data, IntPtr source, int generation){
            if(source==IntPtr.Zero)return;
            foreach(var r in data) {
                if(r.generation!=generation||r.source!=source)continue;
                if(r.type==1&&hz==null)hz=r;
                if(r.type==2&&dpi==null)dpi=r;
                if(r.type==22&&clic==null)clic=r;
            }
        }
        public string Conseil {
            get {
                if(hz==null)return "Commence par la fréquence. Choisis la même cible que dans le logiciel de ta souris.";
                if(hz.pauses>0)return "Des tranches sont vides. Refais le test en bougeant sans t’arrêter.";
                if(!DpiValide)return dpi!=null&&dpi.dpiReference<0?"Trajet incliné. Recommence le test DPI en ligne droite.":"Renseigne les DPI réglés sur ta souris, puis mesure la distance avec une règle.";
                if(!ClicValide)return "Fais 20 clics simples et espacés sur le même bouton, puis appuie sur Espace.";
                if(clic.alertes>0)return "Des clics rapprochés ont été relevés. Répète le test avant de conclure à un défaut.";
                if(hz.stabilite<90)return "Vérifie la cible et recommence sur 15 s avec des mouvements réguliers.";
                if(Fidelite<95)return "Vérifie tes DPI et utilise une distance de 20 cm pour réduire l’erreur de placement.";
                return "Les trois tests sont terminés. Compare plusieurs essais avec les mêmes réglages.";
            }
        }
    }

    internal sealed partial class Appli {
        const int BilanScore=27,ViePrivee=28,Progression=29;
        IntPtr sourceScore;
        bool nomPublic;
        int dpiChoisi;
        Synthese ScoreActuel(){return new Synthese(resultats,sourceScore,generation);}
        string NomScore(){
            if(!nomPublic)return "Souris masquée";
            Modele a;
            if(surnoms.ContainsKey(sourceScore))return surnoms[sourceScore];
            return cache.TryGetValue(sourceScore,out a)?a.Nom:"Souris non identifiée";
        }
        void ReglerDpi(){
            using(var f=new Form{Text=L("DPI de référence","Reference DPI"),ClientSize=new Size(435,185),StartPosition=FormStartPosition.CenterParent,
                FormBorderStyle=FormBorderStyle.FixedDialog,BackColor=fond,ForeColor=blanc,MinimizeBox=false,MaximizeBox=false,ShowInTaskbar=false})
            using(var font=new Font("Segoe UI",10)){
                f.Font=font;
                var label=new Label{Text=L("Entre la valeur configurée dans le logiciel de ta souris.\nCe réglage sert uniquement à calculer ton score.","Enter the value set in your mouse software.\nThis setting is only used to compute your score."),Left=18,Top=12,Width=400,Height=50};
                var val=new NumericUpDown{Minimum=1,Maximum=200000,Value=dpiChoisi==0?800:dpiChoisi,Left=18,Top=71,Width=396};
                var ok=new Button{Text=L("Confirmer","Confirm"),BackColor=Ton,ForeColor=fond,FlatStyle=FlatStyle.Flat,Left=265,Top=125,Width=149,Height=38,DialogResult=DialogResult.OK};
                var cancel=new Button{Text=L("Annuler","Cancel"),BackColor=panneau,ForeColor=blanc,FlatStyle=FlatStyle.Flat,Left=126,Top=125,Width=130,Height=38,DialogResult=DialogResult.Cancel};
                f.Controls.AddRange(new Control[]{label,val,ok,cancel});f.ActiveControl=val;
                f.AcceptButton=ok;f.CancelButton=cancel;val.Select(0,val.Text.Length);
                if(f.ShowDialog(this)==DialogResult.OK){
                    bool change=(int)val.Value!=dpiChoisi;
                    dpiChoisi=(int)val.Value;MemoriserReglages();
                    if(page==Dpi&&fini&&resultats.Count>0&&resultats[0].dpiReference>=0){
                        resultats[0].dpiReference=dpiChoisi;
                        if(change)AjouterScore();
                        remarque=historique.Sauver(resultats)?"":"Historique non enregistré. Vérifie l’accès au dossier local.";
                    }
                }
            }
            Rafraichir();
        }
        void ViderSession(){
            bool vide=resultats.Count==0&&historique.Scores.Count==0;
            if(vide&&!historique.Invalide)return;
            string question=vide?L("Effacer l’historique enregistré sur ce PC ? Les exports sont conservés.","Clear the history saved on this PC? Exports are kept."):
                L("Effacer l’historique enregistré et le Mouse Score de cette session ? Les exports sont conservés.","Clear the saved history and this session’s Mouse Score? Exports are kept.");
            if(MessageBox.Show(this,question,
                    L("Vider l’historique","Clear history"),MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
            resultats.Clear();m=null;diag=null;nomPublic=false;numero=0;
            if(!historique.Effacer())remarque="Le fichier d’historique n’a pas pu être supprimé.";
            Rafraichir();
        }
        void Anneau(float x,float y,float r,double part,Color c,float e){
            Rond(x,y,r,Color.FromArgb(36,c),e);
            if(part<=0)return;
            using(var p=new Pen(c,e)){
                p.StartCap=p.EndCap=LineCap.Round;
                g.DrawArc(p,x-r,y-r,2*r,2*r,-90,(float)Math.Min(360,360*part));
            }
        }
        void MiniCourbe(Resultat a,float x,float y,float w,float h){
            if(a==null||a.volumes==null)return;
            float max=a.cible*1.12f;
            foreach(int n in a.volumes)max=Math.Max(max,n*10.4f);
            float dx=w/a.volumes.Length;
            using(var bon=new SolidBrush(Color.FromArgb(185,Ton)))
            using(var hors=new SolidBrush(Color.FromArgb(185,Col(0xffbf89)))){
                for(int i=0;i<a.volumes.Length;i++){
                    float v=a.volumes[i]*10;
                    float barre=Math.Max(2,h*v/max);
                    g.FillRectangle(Math.Abs(v-a.cible)>.05*a.cible?hors:bon,x+i*dx,y+h-barre,Math.Max(1,dx*.73f),barre);
                }
            }
            using(var p=new Pen(blanc,1)){p.DashStyle=DashStyle.Dash;g.DrawLine(p,x,y+h-h*a.cible/max,x+w,y+h-h*a.cible/max);}
        }
        void DessinerScore(Synthese s,bool export){
            var h=s.hz;var d=s.dpi;var b=s.clic;
            Texte("Mouse Score",47,126,37,blanc,2);
            if(export){
                Marque(g,46,16,54);Texte("OBSIDIAN",112,42,22,blanc,2);
                Texte("MOUSE LAB     /     WINDOWS RAW INPUT",1030,42,15,Ton,1,2);
                Texte(NomScore(),500,125,18,blanc,1,2,529);
            }else{
                Bouton(99,"Progression",455,103,160,false,45);
                Bouton(87,nomPublic?"Masquer le nom":"Afficher le nom",628,103,179,false,45);
                if(h!=null||d!=null||b!=null)Bouton(86,"Exporter en PNG",820,103,212,true,45);
            }
            Bloc(48,170,345,334,panneau,22,true);
            Anneau(220,301,96,s.Note<0?s.Nombre/3.0:s.Note/100.0,Ton,10);
            Texte(s.Note<0?s.Nombre+" / 3":s.Note.ToString(),220,286,s.Note<0?46:65,blanc,2,1);
            Texte(s.Note<0?"TESTS VALIDES":"SUR 100",220,339,14,Ton,2,1);
            Texte(s.Note<0?"Bilan incomplet":"Score de session",220,440,20,blanc,1,1);
            Texte(export?"Dernières mesures":NomScore(),61,471,15,gris,0,1,319);
            string[] titres={"Fréquence","DPI réels","Doubles clics"};
            string[] info={
                h==null?"Cible 1K, 2K, 4K ou 8K":Num(h.moyenne,1)+" Hz  /  "+Num(h.cible)+" Hz   ·   "+h.duree+" s",
                d==null?"Mesure avec une règle":s.DpiValide?Num(d.dpiMesure)+" DPI  /  "+Num(d.dpiReference)+" DPI":d.dpiReference<0?"Trajet incliné":"Référence à renseigner",
                b==null?"20 clics espacés":b.alertes+(b.alertes>1?L(" alertes sur "," alerts out of "):L(" alerte sur "," alert out of "))+b.paires+L(" intervalles   ·   "," intervals   ·   ")+b.seuil+" ms"};
            string[] notes={h==null?"—":h.stabilite+" %",s.DpiValide?Num(s.Fidelite,1)+" %":"—",s.ClicValide?Num(s.Regulier,1)+" %":"—"};
            int[] ids={90,Dpi,Rebond};
            for(int i=0;i<3;i++){
                int y=170+i*115;
                bool hot=!export&&ZoneClic(ids[i],411,y,621,104);
                Bloc(411,y,621,104,hot?Mix(panneau,Ton,.10f):panneau,17,true);
                Texte(titres[i],433,y+32,20,blanc,1);
                Texte(i==0?"50 %":"25 %",629,y+32,14,gris,1);
                Texte(info[i],433,y+71,16,gris,0,0,365);
                Texte(notes[i],975,y+50,27,Ton,2,2);
                if(!export)Texte("↗",1001,y+49,21,hot?blanc:gris,1,1);
            }
            if(export){
                Texte("Score indicatif    /    50 % stabilité   ·   25 % fidélité DPI   ·   25 % intervalles sans alerte",49,545,17,blanc,1);
                Texte("github.com/rrrgfzzz/Obsidian-Mouse-Lab",49,579,15,Ton,1);
                Texte("Tests de session",1031,579,15,gris,1,2);
                return;
            }
            Texte("50 % stabilité à ±5 %    ·    25 % fidélité DPI    ·    25 % intervalles sans alerte",48,539,16,blanc,1);
            Texte("Dernier essai par test et par souris connectée. Un clic sur une ligne lance ou ouvre le test.",48,569,15,gris);
            Bloc(48,596,984,54,Color.FromArgb(21,Ton),12,true);
            Texte(remarque!=""?remarque:s.Conseil,66,622,16,Ton,1,0,946);
        }
        Bitmap CarteScore(Synthese s){
            var image=new Bitmap(2160,1216,PixelFormat.Format24bppRgb);
            Graphics old=g;
            try{
                using(var gr=Graphics.FromImage(image)){
                    g=gr;gr.ScaleTransform(2,2);gr.SmoothingMode=SmoothingMode.AntiAlias;gr.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
                    using(var bg=new LinearGradientBrush(new Point(0,0),new Point(1080,608),Mix(fond,Ton,.16f),fond))gr.FillRectangle(bg,0,0,1080,608);
                    Trait(48,83,1032,83,bord);DessinerScore(s,true);
                }
                return image;
            }catch{image.Dispose();throw;}finally{g=old;}
        }
        void ExporterScore(){
            var s=ScoreActuel();
            if(s.hz==null&&s.dpi==null&&s.clic==null)return;
            using(var dialog=new SaveFileDialog{FileName="Mouse-Score-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".png",Filter=L("Image PNG|*.png","PNG image|*.png"),OverwritePrompt=true}){
                if(dialog.ShowDialog(this)!=DialogResult.OK)return;
                try{using(var image=CarteScore(s))image.Save(dialog.FileName,ImageFormat.Png);remarque="Carte PNG enregistrée.";}
                catch(Exception){remarque="Échec de l’export. Vérifie le dossier de destination.";}
            }
            Rafraichir();
        }
        void AjouterScore(){
            if(historique==null||resultats.Count==0)return;
            var s=new Synthese(resultats,testSource,generation);
            if(s.Nombre!=3||s.Note<0)return;
            Modele a=null;cache.TryGetValue(testSource,out a);
            if(a==null)a=resultats[0].souris;
            var n=new ScoreSession{Date=DateTime.Now,Cle=a==null?"":a.Cle,Nom=a==null?"":a.Nom,Code=a==null?"":a.Code,
                Note=s.Note,Hz=s.hz.stabilite,Cible=s.hz.cible,Moyenne=s.hz.moyenne,Dpi=(int)Math.Round(s.Fidelite),Clic=(int)Math.Round(s.Regulier)};
            if(historique.Scores.Count>0){
                var d=historique.Scores[historique.Scores.Count-1];
                if(d.Cle==n.Cle&&d.Note==n.Note&&d.Hz==n.Hz&&d.Cible==n.Cible&&Math.Abs(d.Moyenne-n.Moyenne)<0.005&&d.Dpi==n.Dpi&&d.Clic==n.Clic)return;
            }
            historique.Scores.Add(n);
            if(historique.Scores.Count>HistoriqueLocal.MaximumScores)historique.Scores.RemoveAt(0);
        }
        string CleProgression(){
            Modele a=null;
            string cle=active!=IntPtr.Zero&&cache.TryGetValue(active,out a)&&a!=null?a.Cle:"";
            if(cle=="")return "";
            foreach(var s in historique.Scores)if(s.Cle==cle)return cle;
            return "";
        }
        void PageProgression(){
            Texte("Progression",47,121,36,blanc,2);
            Bouton(BilanScore,"Retour au score",838,101,194,false,41);
            string cle=CleProgression();
            var serie=new List<ScoreSession>();
            foreach(var s in historique.Scores)if(cle==""||s.Cle==cle)serie.Add(s);
            Modele actif=null;string nomSouris="";
            if(cle!=""&&cache.TryGetValue(active,out actif)&&actif!=null)nomSouris=surnoms.ContainsKey(active)?surnoms[active]:actif.Nom;
            Texte(cle==""?"Tous les scores complets enregistrés sur ce PC.":L("Scores complets de ","Complete scores for ")+nomSouris+L(", enregistrés sur ce PC.",", saved on this PC."),49,167,16,gris,0,0,860);
            if(serie.Count==0){
                Bloc(48,202,984,348,panneau,20,true);
                Texte("Aucun score complet",540,300,26,blanc,1,1);
                Texte("Termine les trois tests — fréquence, DPI et doubles clics — avec la même souris.",540,350,16,gris,0,1);
                Bouton(BilanScore,"Ouvrir le Score",440,410,200,true);
                Texte("Chaque score complet est ajouté ici automatiquement à la fin d’un test.",49,606,15,gris,0,0,960);
                Texte("Les scores restent dans %LOCALAPPDATA%\\ObsidianSouris jusqu’à l’effacement de l’historique.",49,634,14,gris);
                return;
            }
            ScoreSession dernier=serie[serie.Count-1];
            int meilleur=0;double somme=0;
            foreach(var s in serie)meilleur=Math.Max(meilleur,s.Note);
            int debut5=Math.Max(0,serie.Count-5);
            for(int i=debut5;i<serie.Count;i++)somme+=serie[i].Note;
            int moyenne=(int)Math.Round(somme/(serie.Count-debut5));
            int ecart=serie.Count>1?dernier.Note-serie[serie.Count-2].Note:0;
            string[] titres={"Dernier score","Meilleur score","Moyenne des 5 derniers","Évolution"};
            string[] valeurs={dernier.Note.ToString(),meilleur.ToString(),moyenne.ToString(),serie.Count>1?(ecart>0?"+":"")+ecart:"—"};
            for(int i=0;i<4;i++){
                int x=48+250*i;
                Bloc(x,200,234,96,i==0?Color.FromArgb(25,Ton):panneau,15,true);
                Texte(titres[i],x+18,226,15,i==0?Ton:gris,1);
                Texte(valeurs[i],x+18,265,30,i==0?Ton:blanc,2);
            }
            Bloc(48,314,984,232,panneau,16,true);
            Texte("Note sur 100",71,340,16,blanc,1);
            Texte(serie.Count+(serie.Count>1?" scores":" score"),1006,340,15,gris,0,2);
            for(int i=0;i<=4;i++){
                int y=514-i*38;
                Texte((i*25).ToString(),125,y,13,gris,0,2);
                Trait(140,y,997,y,bord);
            }
            int n=Math.Min(serie.Count,30),debut=serie.Count-n;
            var pts=new PointF[n];
            for(int i=0;i<n;i++){
                float x=n==1?568:140+857f*i/(n-1);
                pts[i]=new PointF(x,514-152f*serie[debut+i].Note/100f);
            }
            if(n>1)using(var p=new Pen(Ton,2.2f)){p.LineJoin=LineJoin.Round;g.DrawLines(p,pts);}
            for(int i=0;i<n;i++)Rond(pts[i].X,pts[i].Y,i==n-1?5.5f:3.2f,i==n-1?blanc:Ton);
            if(n>1)Rond(pts[n-1].X,pts[n-1].Y,2.5f,Ton);
            Texte(serie[debut].Date.ToString("dd/MM HH:mm"),140,530,12,gris);
            Texte(dernier.Date.ToString("dd/MM HH:mm"),997,530,12,gris,0,2);
            Texte(L("Dernier   Fréquence ","Latest   Frequency ")+dernier.Hz+" %   ·   DPI "+dernier.Dpi+" %   ·   "+L("Doubles clics ","Double clicks ")+dernier.Clic+" %",49,573,15,blanc,1);
            Texte("Chaque point est enregistré à la fin d’un test, quand les trois mesures forment un score complet.",49,603,15,gris);
            Texte("Les scores restent dans %LOCALAPPDATA%\\ObsidianSouris jusqu’à l’effacement de l’historique.",49,631,14,gris);
        }
        void ExporterRapport(){
            if(resultats.Count==0)return;
            using(var d=new SaveFileDialog{FileName="Obsidian-Session-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".png",Filter=L("Image PNG|*.png","PNG image|*.png"),OverwritePrompt=true}){
                if(d.ShowDialog(this)!=DialogResult.OK)return;
                try{using(var image=CarteRapport())image.Save(d.FileName,ImageFormat.Png);remarque="Rapport PNG enregistré.";}
                catch(Exception){remarque="Échec de l’export. Vérifie le dossier de destination.";}
            }
            Rafraichir();
        }
        Bitmap CarteRapport(){
            var image=new Bitmap(2160,1216,PixelFormat.Format24bppRgb);
            Graphics ancien=g;
            try{
                using(var gr=Graphics.FromImage(image)){
                    g=gr;gr.ScaleTransform(2,2);gr.SmoothingMode=SmoothingMode.AntiAlias;gr.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
                    using(var bg=new LinearGradientBrush(new Point(0,0),new Point(1080,608),Mix(fond,Ton,.16f),fond))gr.FillRectangle(bg,0,0,1080,608);
                    Marque(g,46,16,54);
                    Texte("OBSIDIAN",112,42,22,blanc,2);
                    Texte("MOUSE LAB     /     RAPPORT DE SESSION",1030,42,15,Ton,1,2);
                    Trait(48,83,1032,83,bord);
                    Texte("Rapport de session",47,130,37,blanc,2);
                    string nomsSouris="";
                    if(nomPublic){
                        var vus=new List<string>();
                        for(int i=0;i<resultats.Count;i++){string d=resultats[i].Description;if(d!=""&&!vus.Contains(d))vus.Add(d);}
                        for(int i=0;i<vus.Count&&i<3;i++)nomsSouris+=(i>0?"  ·  ":"")+vus[i];
                        if(vus.Count>3)nomsSouris+="  ·  …";
                    }
                    Texte(nomPublic?(nomsSouris==""?"Souris non identifiée":nomsSouris):"Souris masquée",1032,133,15,nomPublic?blanc:gris,1,2);
                    Texte(DateTime.Now.ToString("dd/MM/yyyy HH:mm")+"     ·     "+resultats.Count+(resultats.Count>1?L(" résultats enregistrés"," saved results"):L(" résultat enregistré"," saved result")),49,172,15,gris);
                    Bloc(48,194,984,32,Color.FromArgb(24,Ton),10);
                    Texte("Date",66,211,13,Ton,1);
                    Texte("Test",190,211,13,Ton,1);
                    Texte("Résultat",395,211,13,Ton,1);
                    Texte("Détails",570,211,13,Ton,1);
                    int n=Math.Min(resultats.Count,8);
                    for(int i=0;i<n;i++){
                        var a=resultats[i];int y=232+i*40;
                        Bloc(48,y,984,35,i%2==0?panneau:Color.FromArgb(14,blanc),9,true);
                        Texte(a.date.ToString("dd/MM HH:mm"),66,y+18,13,gris);
                        Texte(a.titre,190,y+18,14,blanc,1,0,196);
                        Texte(a.score,395,y+18,14,Ton,1,0,165);
                        Texte(a.detail,570,y+18,13,gris,0,0,444);
                    }
                    Trait(48,556,1032,556,bord);
                    Texte(resultats.Count>n?"Rapport indicatif  ·  "+n+L(" derniers résultats sur "," latest results out of ")+resultats.Count:"Rapport indicatif",49,580,13,gris);
                    Texte("github.com/rrrgfzzz/Obsidian-Mouse-Lab",1032,580,13,Ton,1,2);
                }
                return image;
            }catch{image.Dispose();throw;}finally{g=ancien;}
        }
        void Confidentialite(){
            Texte("Confidentialité",47,125,36,blanc,2);
            Texte("Ce que l’application lit, conserve et partage.",49,173,18,gris);
            string[] titres={"Pendant les tests","Sur ton PC","Quand tu exportes","Historique conservé"};
            string[] desc={
                "La souris est suivie au premier plan. Un changement de fenêtre interrompt le test.",
                "Les préférences, le fond, les surnoms, les réglages par souris et l’historique restent dans %LOCALAPPDATA%\\ObsidianSouris.",
                "Le CSV et la copie incluent le nom de la souris. Sur la carte PNG, le nom est masqué par défaut.",
                "Les 100 derniers résultats sont conservés sur ce PC jusqu’à l’effacement manuel."};
            for(int i=0;i<4;i++){
                int y=209+i*93;
                Bloc(48,y,984,80,panneau,15,true);Texte(titres[i],70,y+24,18,Ton,1);Texte(desc[i],70,y+54,16,blanc);
            }
            Texte("Aucun compte, aucune télémétrie ni mise en ligne automatique.",49,619,16,gris);
            if(resultats.Count!=0||historique.Invalide||historique.Scores.Count>0)Bouton(88,"Vider l’historique",821,597,211);
        }
    }
}
