using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace TestSouris {
    internal sealed partial class Appli {
        // Carte en verre : ombre douce, dégradé discret et reflet supérieur.
        void Verre(float x,float y,float w,float h,float r,float hover){
            using(var p=Forme(x+1,y+5,w,h,r))using(var ombre=new SolidBrush(Color.FromArgb(64,0,0,0)))g.FillPath(ombre,p);
            using(var path=Forme(x,y,w,h,r))
            using(var bg=new LinearGradientBrush(new PointF(x,y),new PointF(x+w,y+h),
                Color.FromArgb(236,Mix(panneau,Ambiance,.085f+.09f*hover)),Color.FromArgb(214,Col(0x070b12))))
            using(var pen=new Pen(Color.FromArgb(58+(int)(110*hover),hover>0?Ton:bord),1.2f)){
                g.FillPath(bg,path);g.DrawPath(pen,path);
            }
            using(var reflet=new Pen(Color.FromArgb(22,blanc),1f))g.DrawLine(reflet,x+r,y+1.2f,x+w-r,y+1.2f);
        }
        // Accueil « bento » : une grande carte Fréquence, le Mouse Score à droite
        // et quatre tuiles de tests rapides en bas.
        void Accueil(){
            var s=new Synthese(resultats,active,generation);
            var h=s.hz;
            Trait(50,111,74,111,Ton,3);Texte("WINDOWS RAW INPUT",87,110,14,Ton,2);
            Texte("Tests & scores",46,154,44,blanc,2);
            CommandesDecor(560,126,472);

            // Grande carte Fréquence, teintée et agrémentée d’un tracé d’onde.
            Verre(48,190,620,236,24,0);
            using(var teinte=Forme(48,190,620,236,24))
            using(var lueur=new LinearGradientBrush(new PointF(48,190),new PointF(668,190),Color.FromArgb(44,Ambiance),Color.FromArgb(0,Ambiance))){
                g.FillPath(lueur,teinte);
            }
            using(var p=new Pen(Color.FromArgb(74,Ton),2f)){
                p.StartCap=p.EndCap=LineCap.Round;p.LineJoin=LineJoin.Round;
                g.DrawLines(p,new[]{new PointF(526,384),new PointF(548,384),new PointF(562,362),new PointF(576,402),new PointF(590,371),new PointF(604,384),new PointF(648,384)});
            }
            Rond(648,384,3.5f,Ton);
            Texte("Fréquence",74,223,30,blanc,2);
            Texte("Mesure la fréquence de polling de ta souris.",74,253,15,gris);
            Texte("Cible",74,285,14,gris,1);
            Texte("Durée",392,285,14,gris,1);
            Choix(false,74,299);
            Bloc(392,299,162,46,panneau,12,true);
            for(int j=0;j<2;j++){
                int x=396+j*77;
                bool hot=ZoneClic(81+j,x,303,77,38),sel=dureeHz==(j==0?5:15);
                if(sel||hot)Bloc(x,303,77,38,sel?accent:bord,9);
                Texte(j==0?"5 s":"15 s",x+38,321,16,sel?Encre:blanc,1,1);
            }
            Bouton(9,"Lancer le test    →",74,360,223,true,48);
            Texte(Num(paliers[choix])+" Hz    /    "+dureeHz+" s",318,385,17,blanc,1);

            // Carte Mouse Score.
            bool clic=ZoneClic(BilanScore,684,190,348,236);
            float e=Effet(BilanScore);
            int y=190+(presse==BilanScore?1:-(int)(2.5f*e));
            Verre(684,y,348,236,24,e);
            Texte("Mouse Score",710,y+33,21,blanc,2);
            Texte("↗",1008,y+33,20,clic?blanc:Ton,1,1);
            Anneau(762,y+115,42,s.Note<0?s.Nombre/3.0:s.Note/100.0,Ton,6);
            Texte(s.Note<0?s.Nombre+"/3":s.Note.ToString(),762,y+114,25,blanc,2,1);
            if(h==null){
                Texte(s.Nombre==0?"Premier bilan":"Bilan en cours",820,y+92,18,Ton,1);
                Texte("Fréquence, DPI",820,y+119,14.5f,blanc);
                Texte("et doubles clics",820,y+139,14.5f,blanc);
            }else{
                Texte(Num(h.moyenne,1)+" Hz",820,y+90,20,blanc,2);
                MiniCourbe(h,820,y+115,186,36);
            }
            Trait(710,y+172,1008,y+172,Color.FromArgb(48,blanc));
            Texte(s.Note<0?"Compléter les tests":"Voir ma carte",710,y+198,15,Ton,1);
            Texte("PNG",1008,y+198,12,gris,2,2);

            // Quatre tuiles de tests rapides.
            for(int i=0;i<4;i++){
                int id=i+2,x=48+250*i;
                bool hot=ZoneClic(id,x,444,234,128);
                float t=Effet(id);int yy=presse==id?445:444-(int)(t*4);
                Verre(x,yy,234,128,19,t);
                Bloc(x+16,yy+16,44,44,Mix(panneau,Ambiance,.09f+.06f*t),13);
                Picto(id,x+38,yy+38,Ton);
                Texte("↗",x+204,yy+32,17,hot?blanc:gris,1,1);
                Texte(noms[id],x+17,yy+79,19,hot?Ton:blanc,1);
                Texte(labels[id],x+17,yy+105,15,gris,0,0,205);
            }
            Trait(48,596,1032,596,Color.FromArgb(60,blanc));
            if(resultats.Count==0)Texte("Entrée pour lancer le test",50,628,16,gris);
            else Texte(L("Dernier résultat     ","Latest result     ")+Mot(resultats[0].titre)+"   ·   "+resultats[0].score,50,628,16,blanc,1,0,700);
            bool go=ZoneClic(Avances,777,602,256,52);
            Texte("Tests avancés   →",1030,628,17,go?blanc:Ton,1,2);
        }
    }
}
