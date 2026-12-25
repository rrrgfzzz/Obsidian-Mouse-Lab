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
        internal int Total,Anomalies,Paires;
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
                        Paires++;Ecart[i]=ms;Min=Math.Min(Min,ms);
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
        internal string Liste(bool anglais=false){
            string[] t=anglais?new[]{"Left","Right","Wheel","Side 1","Side 2"}:Titres;
            string s="";
            for(int i=0;i<5;i++)s+=t[i]+"   "+Clics[i]+(Mode==22?"  ·  "+Alertes[i]+(anglais?(Alertes[i]>1?" alerts":" alert"):" alerte(s)"):"")+"\r\n";
            return s;
        }
    }

    internal sealed partial class Appli
    {
        const int Avances=18,Perso=19,Comparatif=20,Boutons=21,Rebond=22,Trace=23;
        readonly int[] seuils={20,40,60};
        int indiceSeuil=1;
        bool ModeAvance {get{return page>=Boutons&&page<=Trace||page==Qualite;}}
        Diagnostic diag;
        void FinAvance(){
            if(page==Qualite){FinQualite();return;}
            if(!actif||!ModeAvance)return;
            if(m.Erreur){Annuler("Erreur de lecture. Rebranche la souris et recommence.");return;}
            if(!m.Demarree){Annuler("Aucune donnée reçue. Relance le test.");return;}
            string score,detail,extra="";
            if(page==Trace){
                score=Num(diag.Pas)+L(" rapports"," reports");
                detail=L("Déplacement net    X ","Net movement    X ")+Num(diag.X)+"   ·   Y "+Num(diag.Y)+L(" pas"," counts");
                extra=L("Longueur cumulée   ","Total length   ")+Num(diag.Distance)+L(" pas"," counts");
            }else if(page==Rebond){
                score=diag.Anomalies+(diag.Anomalies>1?L(" alertes"," alerts"):L(" alerte"," alert"));
                detail=diag.Total+L(" clics   ·   Seuil "," clicks   ·   Threshold ")+diag.Seuil+L(" ms   ·   Minimum "," ms   ·   Minimum ")+MinimumRebond();
                extra=diag.Liste(langue==1);
            }else{
                score=diag.Total+L(" clics"," clicks");
                detail=L("Molette    Haut ","Wheel    Up ")+Cran(diag.Haut)+L("   ·   Bas ","   ·   Down ")+Cran(diag.Bas)+L("   ·   Gauche ","   ·   Left ")+Cran(diag.Gauche)+L("   ·   Droite ","   ·   Right ")+Cran(diag.Droite);
                extra=diag.Liste(langue==1);
            }
            Fin(score,detail,"Obsidian  •  "+Mot(noms[page])+"\r\n"+score+"\r\n"+detail+"\r\n"+extra);
        }
        string Cran(long delta){return (delta/120.0).ToString("0.##",langue==1?Mesure.En:Mesure.Fr);}
        string MinimumRebond(){return Double.IsInfinity(diag.Min)?"—":Num(diag.Min,1)+" ms";}
        void Symbole(int id,float x,float y,Color c){
            if(id==Boutons){SourisIcone(x,y,1.3f,c);return;}
            if(id==Rebond){Rond(x-5,y,9,c,2);Rond(x+5,y,9,c,2);return;}
            if(id==Trace){
                using(var p=new Pen(c,2))g.DrawBezier(p,x-14,y+8,x-8,y-32,x+11,y+29,x+13,y-8);
                Rond(x-14,y+8,2.7f,c);Rond(x+13,y-8,2.7f,c);return;
            }
            if(id==Qualite){
                using(var p=new Pen(c,2)){p.StartCap=p.EndCap=LineCap.Round;p.LineJoin=LineJoin.Round;
                    g.DrawLines(p,new[]{new PointF(x-15,y+2),new PointF(x-9,y-3),new PointF(x-4,y+6),new PointF(x+2,y-10),new PointF(x+7,y+5),new PointF(x+11,y-2),new PointF(x+15,y+1)});}
                return;
            }
            for(int i=0;i<4;i++){float a=x-12+i*8;Trait(a,y+9,a,y+9-new[]{8,19,14,25}[i],c,3);}
        }
        void Laboratoire(){
            Texte("Tests avancés",47,120,36,blanc,2);
            Texte("Mesure le comportement de la souris active à partir des données reçues par Windows.",49,166,17,gris);
            string[] descr={"Compare les moyennes et les scores de stabilité à 1K, 2K, 4K et 8K.",
                "Vérifie cinq boutons et les deux axes de la molette.",
                "Repère les pressions très rapprochées sur un même bouton.",
                "Dessine le chemin du capteur sans l’accélération du pointeur.",
                "Mesure le tremblement au repos, la régularité du tracé et le gain de vitesse."};
            int[] ids={Comparatif,Boutons,Rebond,Trace,Qualite};
            for(int i=0;i<5;i++){
                int id=ids[i],y=190+i*86;
                bool hot=ZoneClic(id,48,y,984,78);
                Bloc(48,y,984,78,hot?Col(0x25272e):panneau,14,true);
                Bloc(68,y+13,52,52,Color.FromArgb(21,accent),13);
                Symbole(id,94,y+39,accent);
                Texte(noms[id],140,y+25,19,blanc,1);
                Texte(descr[i],140,y+51,15,gris);
                Texte("→",986,y+36,24,hot?accent:gris,1,1);
            }
            Texte("Les mesures sont enregistrées dans l’historique de la session.",49,640,14,gris);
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
            Texte("Score sur 100   ·   Part des intervalles de 100 ms à ±5 % de la cible, pauses comprises.",49,602,15,gris);
            Texte("Seules les fréquences prises en charge par ta souris peuvent être mesurées.",49,632,15,gris);
        }
        // Écran d’attente des tests avancés ; Immersif.cs affiche la mesure et
        // le résultat.
        void PageAvance(){
            Texte(noms[page],47,122,35,blanc,2);
            string consigne=page==Trace?"Le tracé dure 10 secondes à partir du premier mouvement. Appuie sur Espace pour finir plus tôt.":
                page==Boutons?"Teste les cinq boutons et la molette. Une fois le test lancé, appuie sur Espace pour enregistrer.":
                "Fais des clics simples et espacés. Le délai mesuré va du relâchement à la pression suivante sur le même bouton.";
            Texte(consigne,49,164,16,gris,0,0,982);
            Bloc(48,198,984,355,panneau,18,true);
            Symbole(page,540,259,accent);
            Texte(page==Rebond?"Délai maximal à signaler":page==Trace?"Trajectoire du capteur":"Boutons et défilement",540,315,24,blanc,1,1);
            if(page==Rebond){
                for(int i=0;i<3;i++)Bouton(54+i,seuils[i]+" ms",371+i*115,354,108,indiceSeuil==i,41);
                Texte("Pour le score, fais au moins 20 clics simples et espacés sur le même bouton.",540,427,15,gris,0,1);
            }else Texte(page==Trace?"Le point de départ se place au premier mouvement.":"La première pression ou rotation sélectionne la souris.",540,378,17,gris,0,1);
            Bouton(9,"Démarrer",444,462,192,true);
            Texte(remarque!=""?remarque:"Entrée pour démarrer",253,609,15,gris,0,0,300);
        }

    }
}
