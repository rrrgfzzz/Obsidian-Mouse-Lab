using System;
using System.Drawing;

namespace TestSouris {
    // Analyse du comportement brut du capteur en trois temps :
    // immobilité (tremblement), diagonale lente (régularité) et allers-retours
    // lents puis rapides (gain de vitesse). Les seuils sont indicatifs.
    internal sealed class QualiteTest {
        internal const int Duree=12;
        internal static readonly double[] Bornes={3,7,9.5,12};
        internal readonly bool En;
        internal string TitrePhase(int i){
            switch(i){case 0:return En?"Stillness":"Immobilité";case 1:return En?"Slow diagonal":"Diagonale lente";case 2:return En?"Slow back and forth":"Aller-retour lent";default:return En?"Fast back and forth":"Aller-retour rapide";}
        }
        internal string Consigne(int i){
            switch(i){
                case 0:return En?"Keep the mouse still on the mat without touching it.":"Garde la souris immobile sur le tapis, sans la toucher.";
                case 1:return En?"Trace a slow, steady diagonal without stopping.":"Trace une diagonale lente et régulière, sans t’arrêter.";
                case 2:return En?"Move back and forth horizontally at a moderate speed.":"Fais des allers-retours horizontaux à vitesse modérée.";
                default:return En?"Move back and forth horizontally faster.":"Fais des allers-retours horizontaux plus rapides.";
            }
        }
        internal readonly long Pret;
        internal long Debut;
        internal IntPtr Souris;
        internal bool Demarree;
        long x0,y0;
        int tremblement;
        double cheminLent,netX,netY;
        int paquetsLents,alignesLents;
        long deplacementLent,deplacementRapide;
        internal QualiteTest(long maintenant,bool anglais=false){Pret=maintenant+2*Mesure.F;En=anglais;}
        internal int Tremblement {get{return tremblement;}}
        internal void Demarrer(long t){if(Demarree)return;Demarree=true;Debut=t;}
        internal double VitesseLente {get{return deplacementLent/2.5;}}
        internal double VitesseRapide {get{return deplacementRapide/2.5;}}
        internal double Rapport {
            get {
                double l=VitesseLente;
                return l<1?0:VitesseRapide/l;
            }
        }
        internal int Lissage {
            get {
                if(cheminLent<1)return -1;
                double droit=Math.Sqrt(netX*netX+netY*netY)/cheminLent;
                double aligne=paquetsLents==0?0:alignesLents/(double)paquetsLents;
                return (int)Math.Max(0,Math.Min(100,Math.Round(100*(0.45*droit+0.55*aligne))));
            }
        }
        internal string VerdictTremblement {
            get {
                if(!Demarree)return "—";
                if(tremblement==0)return En?"None":"Nul";
                if(tremblement<=2)return En?"Very low":"Très faible";
                if(tremblement<=8)return En?"Low":"Faible";
                if(tremblement<=25)return En?"Moderate":"Modéré";
                return En?"High":"Élevé";
            }
        }
        internal string VerdictLissage {
            get {
                int l=Lissage;
                if(l<0)return "—";
                if(l>=85)return En?"Very regular":"Très régulier";
                if(l>=70)return En?"Regular":"Régulier";
                if(l>=50)return En?"Irregular":"Irrégulier";
                return En?"Very irregular":"Très irrégulier";
            }
        }
        internal int Phase(long t){
            if(!Demarree)return -1;
            double s=(t-Debut)/(double)Mesure.F;
            return s<Bornes[0]?0:s<Bornes[1]?1:s<Bornes[2]?2:3;
        }
        internal void Recevoir(IntPtr id,long t,int dx,int dy){
            if(id==IntPtr.Zero||t<Pret)return;
            if(!Demarree){Demarree=true;Debut=Pret;}
            if(Souris==IntPtr.Zero)Souris=id;
            if(id!=Souris)return;
            double s=(t-Debut)/(double)Mesure.F;
            if(s<0||s>=Duree)return;
            if(s<Bornes[0]){
                if(dx!=0||dy!=0){
                    x0+=dx;y0+=dy;
                    int ex=(int)Math.Max(Math.Abs(x0),Math.Abs(y0));
                    if(ex>tremblement)tremblement=ex;
                }
            }else if(s<Bornes[1]){
                if(dx!=0||dy!=0){
                    cheminLent+=Math.Sqrt((double)dx*dx+(double)dy*dy);
                    netX+=dx;netY+=dy;paquetsLents++;
                    if((long)dx*dy>=0)alignesLents++;
                }
            }else if(s<Bornes[2]){
                if(dx!=0||dy!=0)deplacementLent+=Math.Abs(dx)+Math.Abs(dy);
            }else{
                if(dx!=0||dy!=0)deplacementRapide+=Math.Abs(dx)+Math.Abs(dy);
            }
        }
    }

    internal sealed partial class Appli {
        const int Qualite=34;
        QualiteTest qualite;
        void RecevoirQualite(IntPtr id,long t,int x,int y,int boutons,int roue){
            if(!actif||page!=Qualite||qualite==null)return;
            qualite.Recevoir(id,t,x,y);
        }
        void FinQualite(){
            if(qualite==null||page!=Qualite)return;
            var q=qualite;
            raw.Ecoute=null;
            bool en=q.En;
            int l=q.Lissage;double r=q.Rapport;
            string score=l>=0?Trad.L(en,"Lissage ","Smoothing ")+l+" / 100":Trad.L(en,"Tremblement ","Tremor ")+(q.Demarree?q.VerdictTremblement:"—");
            string detail=Trad.L(en,"Tremblement ","Tremor ")+q.VerdictTremblement+Trad.L(en,"   ·   Lissage ","   ·   Smoothing ")+(l>=0?l+" / 100":"—")+Trad.L(en,"   ·   Vitesse ","   ·   Speed ")+(r>0?"×"+Num(r,1):"—");
            string texte="Obsidian  •  "+Trad.L(en,"Qualité du capteur","Sensor quality")+"\r\n"+score+"\r\n"+detail+
                "\r\n"+Trad.L(en,"Tremblement (3 s immobile)   ","Tremor (3 s still)   ")+(q.Demarree?q.Tremblement+Trad.L(en," pas   ·   "," counts   ·   ")+q.VerdictTremblement:"—")+
                "\r\n"+Trad.L(en,"Lissage (diagonale lente)   ","Smoothing (slow diagonal)   ")+(l>=0?l+" / 100   ·   "+q.VerdictLissage:"—")+
                "\r\n"+Trad.L(en,"Vitesse lente   ","Slow speed   ")+Num(q.VitesseLente)+Trad.L(en," pas/s   ·   Vitesse rapide   "," counts/s   ·   Fast speed   ")+Num(q.VitesseRapide)+Trad.L(en," pas/s"," counts/s")+
                (r>0?Trad.L(en,"   ·   Rapport ×","   ·   Ratio ×")+Num(r,2):"")+
                "\r\n"+Trad.L(en,"Mesure indicative sur les données brutes du capteur, sans diagnostic de panne.","Indicative measurement from raw sensor data, without diagnosing a fault.");
            testSource=q.Souris;
            Fin(score,detail,texte);
        }
        // Écran d’attente ; Immersif.cs affiche la mesure et le résultat.
        void PageQualite(){
            Texte("Qualité du capteur",47,122,34,blanc,2);
            Texte("Analyse le comportement du capteur à partir des données brutes reçues par Windows.",49,166,16,gris,0,0,982);
            Bloc(48,198,984,355,panneau,18,true);
            Symbole(Qualite,540,242,accent);
            Texte("Trois mesures en 12 secondes, sans réglage",540,292,24,blanc,1,1);
            string[] lignes={"3 s immobile   ·   tremblement","4 s en diagonale lente   ·   lissage","2,5 s d’allers-retours lents","2,5 s d’allers-retours rapides   ·   accélération"};
            for(int i=0;i<4;i++)Texte(lignes[i],540,336+i*27,16,i==3?gris:blanc,0,1);
            Bouton(9,"Démarrer",444,484,192,true,44);
            Bouton(Avances,"Tests avancés",48,586,182);
            Texte(remarque!=""?remarque:"Entrée pour démarrer",253,609,15,gris,0,0,300);
        }

    }
}
