using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
namespace TestSouris
{
    internal sealed class Compteurs {
        internal readonly long[] Clics=new long[5],Lue=new long[5];
        internal readonly bool[] Bas=new bool[5];
        readonly int[] volumes=new int[11];
        readonly long[] epoque=new long[11];
        internal long Vertical,Horizontal;
        internal void Reception(long t,int x,int y,int touches,int delta){
            if(x!=0||y!=0){
                long n=t/(Mesure.F/20);int i=(int)(n%11);
                if(epoque[i]!=n){volumes[i]=0;epoque[i]=n;}volumes[i]++;
            }
            if(touches==0)return;
            for(int j=0;j<5;j++){
                if((touches&(1<<(j*2)))!=0){
                    if(!Bas[j])Clics[j]++;
                    Bas[j]=true;Lue[j]=t;
                }
                if((touches&(2<<(j*2)))!=0)Bas[j]=false;
            }
            if((touches&1024)!=0){Vertical+=delta;Lue[2]=t;}
            if((touches&2048)!=0){Horizontal+=delta;Lue[2]=t;}
        }
        internal int Hertz(long t){
            long n=t/(Mesure.F/20);int s=0;
            for(int i=0;i<11;i++)if(epoque[i]<n&&epoque[i]>=n-10)s+=volumes[i];
            return s*2;
        }
        internal int Allume(long t){
            int a=0;
            for(int i=0;i<5;i++)if(Bas[i]||Lue[i]!=0&&t-Lue[i]<Mesure.F/5)a|=1<<i;
            return a;
        }
        internal void Relacher(){Array.Clear(Bas,0,5);Array.Clear(Lue,0,5);}
    }

    internal sealed partial class Appli {
        const int Lab=24;
        Profils profils;
        readonly Dictionary<IntPtr,Compteurs> mesuresLab=new Dictionary<IntPtr,Compteurs>();
        IntPtr epingle;
        bool listeLab;
        int positionListe;
        long derniereVue,finMessage;
        string messageLab="";
        readonly List<IntPtr> appareils=new List<IntPtr>();
        static readonly string[] touchesLab={"Clic gauche","Clic droit","Clic molette","Latéral 1","Latéral 2"};
        IntPtr CibleLab {get{return epingle==IntPtr.Zero?active:epingle;}}
        void RetrouverProfil(IntPtr h,Modele a){
            if(profils==null)return;
            string nom=profils.Lire(a);
            if(nom!="")surnoms[h]=nom;
        }
        void RenommerLab(IntPtr h,Modele a,string nom){
            nom=Souris.Nettoyer(nom);
            if(nom=="")surnoms.Remove(h);else surnoms[h]=nom;
            messageLab=profils.Ecrire(a,nom)?(nom==""?"Nom Windows rétabli":"Nom enregistré"):"Nom temporaire";
            finMessage=T+3*F;
        }
        void InitialiserLab(){
            if(!cache.ContainsKey(epingle))epingle=IntPtr.Zero;
            if(active==IntPtr.Zero)foreach(var a in cache)if(!Profils.Clavier(a.Value.Nom)){active=a.Key;break;}
            raw.Ecoute=RecevoirLab;
            derniereVue=0;messageLab="";
        }
        void FermerListe(){listeLab=false;Rafraichir();}
        void QuitterLab(){
            raw.Ecoute=null;
            foreach(var p in mesuresLab.Values)p.Relacher();
            listeLab=false;
        }
        void PeripheriqueLab(IntPtr h,bool retire){
            if(retire){
                mesuresLab.Remove(h);
                if(epingle==h)epingle=IntPtr.Zero;
            }
            if(page==Lab){
                FermerListe();messageLab=retire?"Périphérique déconnecté":"Périphérique connecté";finMessage=T+3*F;
            }
        }
        Compteurs Compte(IntPtr id){
            Compteurs c;
            if(!mesuresLab.TryGetValue(id,out c)){c=new Compteurs();mesuresLab[id]=c;}
            return c;
        }
        void RecevoirLab(IntPtr id,long t,int x,int y,int boutons,int roue){
            if(listeLab)return;
            Compte(id).Reception(t,x,y,boutons,roue);
        }
        void RafraichirLab(long t,bool releve){
            if(page!=Lab)return;
            if(t>=finMessage&&messageLab!=""){messageLab="";Invalidate();}
            var c=Compte(CibleLab);
            if(releve||t-derniereVue>=F/80&&
               (c.Hertz(t)!=derniereFrequence||c.Allume(t)!=dernierMasque||CibleLab!=derniereSource||c.Vertical!=dernierV||c.Horizontal!=dernierH||c.Clics[0]+c.Clics[1]+c.Clics[2]+c.Clics[3]+c.Clics[4]!=derniersClics))Invalidate();
        }
        int dernierMasque,derniereFrequence;
        long dernierV,dernierH,derniersClics;
        IntPtr derniereSource;
        void ListerLab(){
            listeLab=true;positionListe=0;appareils.Clear();
            foreach(IntPtr h in cache.Keys)appareils.Add(h);
            appareils.Sort(delegate(IntPtr h,IntPtr k){return string.Compare(cache[h].Nom,cache[k].Nom,StringComparison.OrdinalIgnoreCase);});
            foreach(var p in mesuresLab.Values)p.Relacher();
        }
        void ActionLab(int id){
            Modele a;cache.TryGetValue(CibleLab,out a);
            if(id==Lab){Aller(Lab);return;}
            if(id==Ressources){pagePrec=page==Pc?Pc:Lab;Aller(Ressources);return;}
            if(id==26){Aller(pagePrec);return;}
            if(page!=Lab)return;
            if(id==300){ListerLab();}
            if(id==301){epingle=IntPtr.Zero;FermerListe();messageLab="";}
            if(id==302)FermerListe();
            if(id==303&&positionListe>=5)positionListe-=5;
            if(id==304&&positionListe+5<appareils.Count)positionListe+=5;
            if(id>=310&&id<=314&&listeLab&&positionListe+id-310<appareils.Count){
                epingle=appareils[positionListe+id-310];messageLab="";FermerListe();
            }
            if(id==320&&a!=null){
                selection=CibleLab;Surnom();selection=IntPtr.Zero;
            }
            if(id==323){mesuresLab[CibleLab]=new Compteurs();messageLab="";}
            Rafraichir();
        }
        protected override void OnMouseWheel(MouseEventArgs e){
            if(page==Lab&&listeLab)ActionLab(e.Delta>0?303:304);
            base.OnMouseWheel(e);
        }

        // Schéma vectoriel plat, indépendant du périphérique sélectionné.
        bool Appuye(int i){return (dernierMasque&(1<<i))!=0;}
        void Legende(int i,int x,int y,int coude,int bout,int ligne,string texte){
            Color c=Appuye(i)?menthe:Col(0x737b88);
            Trait(x,y,coude,ligne,c,1.35f);Trait(coude,ligne,bout,ligne,c,1.35f);
            Rond(x,y,3.8f,Appuye(i)?fond:blanc);
            Texte(texte,bout,ligne-17,15,Appuye(i)?menthe:Col(0xd0d5df),1,bout<x?0:2);
        }
        void SchemaBoutons(){
            Bloc(48,164,580,409,Col(0x141519),18,true);
            Texte("Boutons",71,197,20,blanc,2);
            Texte(messageLab!=""?messageLab:"Appuie sur un bouton pour le repérer",605,198,14,messageLab!=""?menthe:gris,0,2);
            Trait(71,227,605,227,bord);
            Color coque=Col(0x20232b),filet=Col(0x626979);
            Bloc(258,251,160,240,coque,72);
            using(var contour=Forme(258,251,160,240,72))using(var stylo=new Pen(filet,1.7f))
                g.DrawPath(stylo,contour);
            for(int i=0;i<2;i++){
                var et=g.Save();
                if(i==1){g.TranslateTransform(676,0);g.ScaleTransform(-1,1);}
                using(var palette=new GraphicsPath()){
                    palette.AddArc(264,257,132,132,180,90);
                    palette.AddLine(330,257,335,257);palette.AddLine(335,257,335,350);
                    palette.AddLine(335,350,264,350);palette.CloseFigure();
                    using(var pinceau=new SolidBrush(Appuye(i)?menthe:Col(0x3c424f)))g.FillPath(pinceau,palette);
                }
                g.Restore(et);
            }
            Bloc(321,267,34,72,Col(0x141519),16);
            Bloc(328,274,20,58,Appuye(2)?menthe:Col(0x8992a3),10);
            for(int y=287;y<=320;y+=6)Trait(332,y,344,y,Col(0x333944),1.6f);
            Trait(266,355,410,355,Col(0x505664),1.3f);
            for(int i=0;i<2;i++){
                int y=371-i*47;
                Bloc(247,y,16,40,Col(0x141519),7);
                Bloc(249,y+2,12,36,Appuye(i+3)?menthe:Col(0x778195),6);
            }
            Trait(338,392,338,407,filet,2);
            Legende(0,296,300,256,106,279,"Gauche");
            Legende(1,380,300,420,569,279,"Droit");
            Legende(2,338,313,452,569,370,"Molette");
            Legende(3,255,391,217,106,431,"Latéral 1");
            Legende(4,255,344,224,106,355,"Latéral 2");
            Trait(71,507,605,507,bord);
        }
        void MouseLab(){
            long t=T;
            IntPtr h=CibleLab;Modele a;cache.TryGetValue(h,out a);
            var c=Compte(h);
            dernierMasque=c.Allume(t);derniereSource=h;derniereVue=t;derniereFrequence=c.Hertz(t);
            dernierV=c.Vertical;dernierH=c.Horizontal;
            derniersClics=0;foreach(long n in c.Clics)derniersClics+=n;
            Texte("Mouse Lab",47,122,34,blanc,2);
            Trait(246,108,246,139,bord);
            string titre=a==null?"Bouge ta souris":surnoms.ContainsKey(h)?surnoms[h]:a.Nom;
            Texte(titre,267,122,22,blanc,1,0,524);
            Bouton(300,epingle==IntPtr.Zero?"Suivi auto    ⌄":"Souris fixe    ⌄",852,102,180,false,42);
            SchemaBoutons();
            Texte(a==null?"En attente d’un mouvement":a.Code==""?a.Origine:"VID / PID    "+a.Code,71,539,14,gris,1,0,340);
            if(a!=null)Bouton(320,"Renommer",457,520,148,false,38);
            Bloc(646,164,386,409,panneau,18,true);
            Texte("En direct",669,197,20,blanc,2);
            Rond(789,199,4,a==null?gris:menthe);
            bool hot=ZoneClic(323,867,178,148,37);
            Texte("Remettre à zéro",1009,198,14,hot?blanc:gris,1,2);
            Trait(670,227,1008,227,bord);
            for(int i=0;i<5;i++){
                int y=252+i*38;bool allume=(dernierMasque&(1<<i))!=0;
                if(allume)Bloc(661,y-17,356,35,Col(0x19312e),9);
                Rond(678,y,4,allume?menthe:Col(0x585f6a));
                Texte(touchesLab[i],696,y-1,16,allume?menthe:blanc,1);
                Texte(Num(c.Clics[i]),1007,y-1,17,allume?menthe:blanc,1,2);
            }
            Trait(670,428,1008,428,bord);
            Texte("Fréquence",670,455,14,gris,1);
            Texte("Molette",856,455,14,gris,1);
            Texte(Num(derniereFrequence)+" Hz",670,487,24,menthe,2);
            Texte(Cran(c.Vertical)+"  /  "+Cran(c.Horizontal),856,487,20,blanc,1,0,152);
            Texte("Sur 0,5 s",670,517,13,gris);
            Texte("Verticale / horizontale",856,517,13,gris);
            Texte(a==null?"Utilise la souris à afficher.":Profils.Clavier(a.Nom)?"Interface de clavier détectée.":a.Nom,670,548,13,gris,1,0,340);
            BarreRessources();
            if(listeLab)ListeSouris();
        }
        void ListeSouris(){
            zones.Clear();
            using(var voile=new SolidBrush(Color.FromArgb(188,0,0,0)))g.FillRectangle(voile,-Rail,0,W,H);
            Bloc(202,72,676,534,Col(0x191a1e),22,true);
            Texte("Souris connectées",232,114,25,blanc,2);
            Bouton(302,"Fermer",730,96,118,false,38);
            Texte("Sélectionne une interface Windows ou suis la dernière souris utilisée.",232,160,16,gris);
            bool hot=ZoneClic(301,232,189,616,52);
            Bloc(232,189,616,52,hot?Col(0x2a4640):Col(0x1c3631),11);
            Texte("Suivi automatique",249,214,17,menthe,1);
            if(epingle==IntPtr.Zero)Texte("Activé",830,214,15,menthe,1,2);
            for(int i=0;i<5&&i+positionListe<appareils.Count;i++){
                IntPtr h=appareils[i+positionListe];Modele a;
                if(!cache.TryGetValue(h,out a))continue;
                int y=252+i*54;
                hot=ZoneClic(310+i,232,y,616,50);
                Bloc(232,y,616,50,hot?bord:Col(0x222328),10);
                string n=surnoms.ContainsKey(h)?surnoms[h]+"  ·  "+a.Nom:a.Nom;
                Texte(n,248,y+24,16,blanc,1,0,387);
                Texte(h==epingle?"Sélectionnée":Profils.Clavier(a.Nom)?"Interface de clavier":a.Code,828,y+24,14,h==epingle?menthe:gris,1,2);
            }
            if(appareils.Count==0)Texte("Aucune interface détectée pour le moment.",540,328,18,gris,0,1);
            if(positionListe>0)Bouton(303,"Précédent",232,543,126,false,39);
            if(positionListe+5<appareils.Count)Bouton(304,"Suivant",722,543,126,false,39);
            Texte("Certains récepteurs affichent leur propre nom.",540,560,14,gris,0,1);
        }
    }
}
