using System;
using System.Drawing;
using System.Diagnostics;
using System.Collections.Generic;

namespace TestSouris
{
    internal sealed class Conso : IDisposable {
        internal readonly List<double> Charge=new List<double>(61),Ram=new List<double>(61);
        internal double Cpu=-1,Mio=-1,Prive=-1,MaxCpu=-1,MaxRam=-1;
        internal long date;
        long avant=-1;
        Process processus;
        internal static double Part(double ms,double duree,int coeurs){
            if(duree<=0||coeurs<1||ms<0)return -1;
            return Math.Min(100,ms/(10*duree*coeurs));
        }
        internal bool Lire(long t){
            if(date!=0&&t-date<Stopwatch.Frequency)return false;
            try{
                if(processus==null)processus=Process.GetCurrentProcess();
                processus.Refresh();
                long total=processus.TotalProcessorTime.Ticks;
                double physique=processus.WorkingSet64/1048576.0;
                double prive=processus.PrivateMemorySize64/1048576.0;
                Cpu=date==0||avant<0?-1:Part((total-avant)/10000.0,(t-date)/(double)Stopwatch.Frequency,Environment.ProcessorCount);
                avant=total;Mio=physique;Prive=prive;
                MaxCpu=Math.Max(MaxCpu,Cpu);MaxRam=Math.Max(MaxRam,Mio);
            }catch(Exception){Cpu=Mio=Prive=-1;avant=-1;}
            date=t;
            Charge.Add(Cpu);Ram.Add(Mio);
            if(Charge.Count>60){Charge.RemoveAt(0);Ram.RemoveAt(0);}
            return true;
        }
        public void Dispose(){if(processus!=null)processus.Dispose();}
    }

    internal sealed partial class Appli {
        const int Ressources=25;
        readonly Conso usage=new Conso();
        int pagePrec=Lab;
        string Unite(double v,string u){return v<0?"—":Num(v,1)+" "+u;}
        void Courbe(List<double> serie,int x,int y,int w,int h,Color couleur,bool fondGrille){
            double max=1;
            foreach(double n in serie)if(n>max)max=n;
            max=Math.Ceiling(max*1.15);
            if(fondGrille){
                for(int i=0;i<5;i++)Trait(x,y+h*i/4,x+w,y+h*i/4,bord);
                Texte(Num(max),x+w,y-14,12,gris,0,2);
            }
            float precX=0,precY=0;
            for(int i=0;i<serie.Count;i++){
                float xx=x+w*(serie.Count<=1?1f:i/(float)(serie.Count-1)),yy=y+h-(float)(serie[i]*h/max);
                if(serie[i]>=0){
                    if(i>0&&serie[i-1]>=0)Trait(precX,precY,xx,yy,couleur,2);
                    if(i==serie.Count-1)Rond(xx,yy,3,couleur);
                }
                precX=xx;precY=yy;
            }
        }
        void BarreRessources(){
            Bloc(48,590,984,65,Col(0x15161a),15,true);
            Marque(g,68,610,25);Texte("Obsidian",107,621,17,blanc,1);
            Trait(214,607,214,638,bord);
            Texte("CPU",240,621,14,gris,1);
            Texte(Unite(usage.Cpu,"%"),288,621,17,blanc,1);
            Courbe(usage.Charge,373,608,118,26,menthe,false);
            Trait(516,607,516,638,bord);
            Texte("RAM",543,621,14,gris,1);
            Texte(Unite(usage.Mio,"Mio"),593,621,17,blanc,1);
            Courbe(usage.Ram,713,608,118,26,Col(0x9eafff),false);
            Bouton(Ressources,"Détails    ↗",873,603,138,false,39);
        }
        void MesRessources(){
            Texte("Consommation d’Obsidian",47,120,33,blanc,2);
            Bouton(26,pagePrec==Pc?"Retour à Mon PC":"Retour à Mouse Lab",815,101,217,false,41);
            Texte("Ce programme uniquement    ·    60 derniers relevés    ·    Un relevé par seconde hors test",49,170,16,gris);
            for(int i=0;i<2;i++){
                int x=48+500*i;
                Color teinte=i==0?menthe:Col(0xa6b6ff);
                string unit=i==0?"%":"Mio";
                Bloc(x,208,484,310,panneau,17,true);
                Texte(i==0?"Processeur":"Mémoire résidente",x+24,243,18,blanc,1);
                Texte(Unite(i==0?usage.Cpu:usage.Mio,unit),x+24,297,35,teinte,2);
                Texte(L("Pic   ","Peak   ")+Unite(i==0?usage.MaxCpu:usage.MaxRam,unit),x+457,299,15,gris,1,2);
                Courbe(i==0?usage.Charge:usage.Ram,x+25,361,432,102,teinte,true);
                Texte("Ancien",x+25,490,14,gris);Texte("Maintenant",x+457,490,14,gris,0,2);
            }
            Texte(L("Mémoire privée engagée     ","Private committed memory     ")+Unite(usage.Prive,"Mio"),49,560,18,blanc,1);
            Texte("Le pourcentage CPU correspond à la part de la capacité totale utilisée par Obsidian.",49,603,15,gris);
            Texte("La mémoire résidente comprend les pages partagées. Les pics sont les maxima relevés depuis le lancement.",49,632,15,gris);
        }
    }
}
