using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Collections.Generic;
using System.Windows.Forms;
namespace TestSouris
{
    internal sealed class Diagnostic
    {
        internal readonly int Mode,Seuil;
        internal readonly bool[] Enfonce=new bool[5];
        internal readonly int[] Clics=new int[5],Alertes=new int[5];
        internal readonly long[] Relache=new long[5];
        internal readonly double[] Ecart={-1,-1,-1,-1,-1};
        internal int Total,Anomalies;
        internal long Haut,Bas,Gauche,Droite;
        internal double Min=Double.PositiveInfinity;
        internal readonly List<PointF> Points=new List<PointF>(2600);
        internal long X,Y,Prochain,Pas;
        internal double Distance;
        internal readonly Queue<string> Recents=new Queue<string>();
        internal readonly string[] Titres={"Gauche","Droit","Molette","Latéral 1","Latéral 2"};
        internal Diagnostic(int mode,int seuil){ Mode=mode;Seuil=seuil;Points.Add(PointF.Empty); }
        internal bool Retient(int dx,int dy,int touches){
            if(Mode==23)return dx!=0||dy!=0;
            return (touches&(Mode==22?1023:4095))!=0&&(Total>0||(touches&0xd55)!=0);
        }
        internal void Ajouter(long t,int x,int y,int touches,int roue){
            if(Mode==23){
                X+=x;Y+=y;Pas++;
                Distance+=Math.Sqrt((double)x*x+(double)y*y);
                if(t>=Prochain){Points.Add(new PointF(X,Y));Prochain=t+Mesure.F/240;}
                return;
            }
            for(int i=0;i<5;i++){
                int masque=1<<(2*i);
                if((touches&masque)!=0&&!Enfonce[i]){
                    if(Relache[i]>0 && t>=Relache[i]){
                        double ms=(t-Relache[i])*1000.0/Mesure.F;
                        Ecart[i]=ms;Min=Math.Min(Min,ms);
                        if(ms<=Seuil){Alertes[i]++;Anomalies++;}
                        if(Recents.Count==5)Recents.Dequeue();
                        Recents.Enqueue(Titres[i]+"   ·   "+ms.ToString("0.0",Mesure.Fr)+" ms");
                    }
                    Enfonce[i]=true;Clics[i]++;Total++;
                }
                if((touches&(masque<<1))!=0&&Enfonce[i]){
                    Relache[i]=t;Enfonce[i]=false;
                }
            }
            if(Mode==21){
                if((touches&1024)!=0){if(roue>0)Haut+=roue;else Bas-=roue;}
                if((touches&2048)!=0){if(roue>0)Droite+=roue;else Gauche-=roue;}
            }
        }
        internal string Liste(){
            string s="";
            for(int i=0;i<5;i++)s+=Titres[i]+"   "+Clics[i]+(Mode==22?"  ·  "+Alertes[i]+" alerte(s)":"")+"\r\n";
            return s;
        }
    }

    internal sealed partial class Appli
    {
        const int Avances=18,Perso=19,Comparatif=20,Boutons=21,Rebond=22,Trace=23;
        readonly int[] seuils={20,40,60};
        int indiceSeuil=1;
        bool ModeAvance {get{return page>=Boutons&&page<=Trace;}}
        Diagnostic diag;
        void FinAvance(){
            if(!actif||!ModeAvance)return;
            if(m.Erreur){Annuler("Erreur de lecture. Rebranche la souris et recommence.");return;}
            if(!m.Demarree){Annuler("Aucune donnée reçue. Relance le test.");return;}
            string score,detail,extra="";
            if(page==Trace){
                score=Num(diag.Pas)+" rapports";
                detail="Déplacement net    X "+Num(diag.X)+"   ·   Y "+Num(diag.Y)+" pas";
                extra="Longueur cumulée   "+Num(diag.Distance)+" pas";
            }else if(page==Rebond){
                score=diag.Anomalies+(diag.Anomalies>1?" alertes":" alerte");
                detail=diag.Total+" clics   ·   Seuil "+diag.Seuil+" ms   ·   Minimum "+MinimumRebond();
                extra=diag.Liste();
            }else{
                score=diag.Total+" clics";
                detail="Molette    Haut "+Cran(diag.Haut)+"   ·   Bas "+Cran(diag.Bas)+"   ·   Gauche "+Cran(diag.Gauche)+"   ·   Droite "+Cran(diag.Droite);
                extra=diag.Liste();
            }
            Fin(score,detail,"Obsidian  •  "+noms[page]+"\r\n"+score+"\r\n"+detail+"\r\n"+extra);
        }
        static string Cran(long delta){return (delta/120.0).ToString("0.##",Mesure.Fr);}
        string MinimumRebond(){return Double.IsInfinity(diag.Min)?"—":Num(diag.Min,1)+" ms";}
        void Symbole(int id,float x,float y,Color c){
            if(id==Boutons){SourisIcone(x,y,1.3f,c);return;}
            if(id==Rebond){Rond(x-5,y,9,c,2);Rond(x+5,y,9,c,2);return;}
            if(id==Trace){
                using(var p=new Pen(c,2))g.DrawBezier(p,x-14,y+8,x-8,y-32,x+11,y+29,x+13,y-8);
                Rond(x-14,y+8,2.7f,c);Rond(x+13,y-8,2.7f,c);return;
            }
            for(int i=0;i<4;i++){float a=x-12+i*8;Trait(a,y+9,a,y+9-new[]{8,19,14,25}[i],c,3);}
        }
        void Laboratoire(){
            Texte("Tests avancés",47,120,36,blanc,2);
            Texte("Mesure le comportement de la souris active à partir des données reçues par Windows.",49,166,17,gris);
            string[] descr={"Compare les moyennes et les scores de stabilité à 1K, 2K, 4K et 8K.",
                "Vérifie cinq boutons et les deux axes de la molette.",
                "Repère les pressions très rapprochées sur un même bouton.",
                "Dessine le chemin du capteur sans l’accélération du pointeur."};
            for(int i=0;i<4;i++){
                int id=20+i,y=202+i*106;
                bool hot=ZoneClic(id,48,y,984,92);
                Bloc(48,y,984,92,hot?Col(0x25272e):panneau,16,true);
                Bloc(68,y+17,58,58,Color.FromArgb(21,accent),14);
                Symbole(id,97,y+46,accent);
                Texte(noms[id],150,y+29,20,blanc,1);
                Texte(descr[i],150,y+60,16,gris);
                Texte("→",986,y+43,26,hot?accent:gris,1,1);
            }
            Texte("Les mesures sont enregistrées dans l’historique de la session.",49,648,14,gris);
        }
        Resultat Dernier(int hz){
            foreach(var r in resultats)if(r.cible==hz&&r.source==active&&r.generation==generation)return r;
            return null;
        }
        void Comparaison(){
            Texte("Comparateur de fréquences",47,123,33,blanc,2);
            Texte("Choisis d’abord le bon taux dans le logiciel de ta souris. Garde les mêmes DPI pour chaque test.",49,168,16,gris);
            Texte("Cible",69,221,15,gris,1);Texte("Moyenne",219,221,15,gris,1);Texte("Meilleure seconde",410,221,15,gris,1);
            Texte("Stabilité",623,221,15,gris,1);
            for(int i=0;i<4;i++){
                int y=246+i*76;
                var r=Dernier(paliers[i]);
                Bloc(48,y,984,66,panneau,13,true);
                Texte(paliers[i]/1000+"K",68,y+32,23,accent,2);
                Texte(r==null?"—":Num(r.moyenne,1)+" Hz",219,y+32,18,blanc,1);
                Texte(r==null?"—":Num(r.meilleure)+" Hz",410,y+32,18,blanc,1);
                Texte(r==null?"—":r.stabilite+" / 100",623,y+32,17,blanc,1);
                Bloc(716,y+30,106,7,bord,3);
                if(r!=null&&r.stabilite>0)Bloc(716,y+30,1.06f*r.stabilite,7,accent,Math.Min(3,.52f*r.stabilite));
                Bouton(50+i,r==null?"Mesurer":"Refaire",862,y+13,148,false,40);
            }
            Texte("Dernier essai par cible pour la souris active. Un tiret indique qu’aucun essai n’est disponible.",49,573,15,gris);
            Texte("Score sur 100   ·   Part des 50 intervalles de 100 ms à ±5 % de la cible, pauses comprises.",49,602,15,gris);
            Texte("Seules les fréquences prises en charge par ta souris peuvent être mesurées.",49,632,15,gris);
        }
        void PageAvance(){
            Texte(noms[page],47,122,35,blanc,2);
            string consigne=page==Trace?"Le tracé dure 10 secondes à partir du premier mouvement. Appuie sur Espace pour finir plus tôt.":
                page==Boutons?"Teste les cinq boutons et la molette. Une fois le test lancé, appuie sur Espace pour enregistrer.":
                "Fais des clics simples et espacés. Le délai mesuré va du relâchement à la pression suivante sur le même bouton.";
            Texte(consigne,49,164,16,gris,0,0,982);
            Bloc(48,198,984,355,panneau,18,true);
            if(!actif&&!fini){
                Symbole(page,540,259,accent);
                Texte(page==Rebond?"Délai maximal à signaler":page==Trace?"Trajectoire du capteur":"Boutons et défilement",540,315,24,blanc,1,1);
                if(page==Rebond){
                    for(int i=0;i<3;i++)Bouton(54+i,seuils[i]+" ms",371+i*115,354,108,indiceSeuil==i,41);
                    Texte("Une alerte signale un intervalle court. Elle ne prouve pas une panne.",540,427,15,gris,0,1);
                }else Texte(page==Trace?"Le point de départ se place au premier mouvement.":"La première pression ou rotation sélectionne la souris.",540,378,17,gris,0,1);
                Bouton(9,"Démarrer",444,462,192,true);
            }else if(page==Trace)DessinerTrace();
            else if(page==Rebond)DessinerRebond();
            else DessinerBoutons();
            if(!actif){
                Bouton(Avances,"Tests avancés",48,586,182);
                if(fini){Bouton(11,"Copier",690,586,144);Bouton(9,"Recommencer",849,586,183,true);}
                Texte(remarque!=""?remarque:fini?"Bilan dans l’historique":"Entrée pour démarrer",253,609,15,gris,0,0,420);
            }else{
                Texte("Espace pour terminer et enregistrer",49,606,19,accent,1);
                Texte(page==Trace?"Les axes sont à la même échelle.":page==Rebond?"Les rapports groupés peuvent réduire le délai affiché.":"Un cran correspond à 120 unités de défilement.",1028,607,15,gris,0,2);
            }
        }

        void DessinerBoutons(){
            int x=144,y=236;
            Bloc(x,y,142,250,Col(0x0c0d10),68,true);
            for(int i=0;i<5;i++){
                bool on=diag.Enfonce[i]&&actif;
                Color c=on?accent:diag.Clics[i]>0?menthe:gris;
                if(i==0||i==1)Bloc(x+14+i*65,y+21,49,80,on?accent:Color.FromArgb(38,c),23);
                if(i==2)Bloc(x+64,y+39,14,39,on?accent:Color.FromArgb(128,c),7);
                if(i>=3)Bloc(x-5,y+102+(i-3)*42,9,34,on?accent:Color.FromArgb(110,c),4);
                int yy=248+56*i;
                Rond(365,yy,5,c);
                Texte(diag.Titres[i],385,yy,17,blanc,1);
                Texte(on?"Enfoncé":diag.Clics[i]>0?"Testé":"—",509,yy,15,c);
                Texte(Num(diag.Clics[i]),655,yy,18,blanc,1,2);
            }
            Texte(Num(diag.Total)+" clics",215,512,16,gris,1,1);
            Trait(688,234,688,512,bord);
            Texte("Molette",723,250,20,blanc,1);
            string[] tt={"Vers le haut","Vers le bas","Vers la gauche","Vers la droite"};
            long[] vv={diag.Haut,diag.Bas,diag.Gauche,diag.Droite};
            for(int i=0;i<4;i++){Texte(tt[i],723,310+50*i,16,gris);Texte(Cran(vv[i]),988,310+50*i,19,vv[i]>0?accent:blanc,1,2);}
            Texte("En équivalents de crans",724,512,14,gris);
        }
        void DessinerRebond(){
            string[] cle={"Pressions","Intervalles ≤ "+diag.Seuil+" ms","Délai minimal"};
            string[] val={Num(diag.Total),Num(diag.Anomalies),MinimumRebond()};
            for(int i=0;i<3;i++){Texte(cle[i],80+317*i,238,16,gris,1);Texte(val[i],80+317*i,281,34,i==1&&diag.Anomalies>0?Col(0xffbf89):accent,2);}
            Trait(81,322,997,322,bord);
            for(int i=0;i<5;i++){
                int x=80+i*186;
                Texte(diag.Titres[i],x,363,16,gris,1);
                Texte(diag.Clics[i]+" clics",x,403,20,blanc,1);
                Texte(diag.Alertes[i]+(diag.Alertes[i]>1?" alertes":" alerte"),x,438,15,diag.Alertes[i]>0?Col(0xffbf89):gris);
            }
            Texte("Dernier délai par bouton",80,479,14,gris);
            for(int i=0;i<5;i++)Texte(diag.Ecart[i]<0?"—":Num(diag.Ecart[i],1)+" ms",80+i*186,514,16,blanc,1);
        }
        void DessinerTrace(){
            if(!m.Demarree){Texte("Bouge la souris pour commencer",540,373,23,blanc,1,1);return;}
            float x0=0,y0=0,x1=0,y1=0;
            var pts=new PointF[diag.Points.Count+1];diag.Points.CopyTo(pts);pts[pts.Length-1]=new PointF(diag.X,diag.Y);
            foreach(var pt in pts){x0=Math.Min(x0,pt.X);y0=Math.Min(y0,pt.Y);x1=Math.Max(x1,pt.X);y1=Math.Max(y1,pt.Y);}
            float facteur=Math.Min(895/Math.Max(25,x1-x0),238/Math.Max(25,y1-y0));
            for(int i=0;i<pts.Length;i++)pts[i]=new PointF(540+(pts[i].X-(x1+x0)/2)*facteur,350+(pts[i].Y-(y1+y0)/2)*facteur);
            for(int i=0;i<9;i++)Trait(88,230+30*i,991,230+30*i,Col(0x27282b));
            for(int i=0;i<16;i++)Trait(90+60*i,224,90+60*i,476,Col(0x27282b));
            using(var p=new Pen(accent,1.8f)){p.LineJoin=LineJoin.Round;g.DrawLines(p,pts);}
            Rond(pts[0].X,pts[0].Y,6,menthe,2);Rond(pts[pts.Length-1].X,pts[pts.Length-1].Y,5,Col(0xffaf7b));
            Rond(89,516,4,menthe);Texte("Départ",101,515,15,gris);
            Rond(198,516,4,Col(0xffaf7b));Texte(fini?"Fin":"Position",210,515,15,gris);
            Texte("X  "+Num(diag.X)+"     Y  "+Num(diag.Y)+"    ·    "+Num(diag.Pas)+" rapports",539,515,15,blanc,1,1);
            Texte(fini?"Terminé":Num(Math.Max(0,10-S(maintenant-m.Debut)),1)+" s",990,515,17,accent,1,2);
        }
    }
}
