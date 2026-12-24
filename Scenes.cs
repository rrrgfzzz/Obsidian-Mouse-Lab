using System;
using System.Drawing;
using System.Drawing.Drawing2D;
namespace TestSouris {
    internal sealed partial class Appli {
        static readonly int[] ordre={0,1,2,4,5,6};
        static readonly int[] couleurs={0xe0e6ff,0x68dbff,0xffb477,0xf3f3f5,0x68efd0,0xff8ea7,0xc3acff};
        Color Ambiance{get{return Col(couleurs[theme]);}}
        static Color Mix(Color a,Color b,float t){
            return Color.FromArgb((int)(a.R+(b.R-a.R)*t),(int)(a.G+(b.G-a.G)*t),(int)(a.B+(b.B-a.B)*t));
        }
        Color panneau {get{return Mix(Col(0x101115),Ambiance,.048f);}}
        Color bord {get{return Mix(Col(0x202126),Ambiance,.105f);}}
        int presse=-1,ancienSurvol=-1;
        long debutSurvol;
        void Survoler(int id){
            if(id==survol)return;
            ancienSurvol=survol;survol=id;debutSurvol=T;
            if(anime&&!actif&&timer.Interval>15)timer.Interval=15;
        }
        float Effet(int id){
            if(!anime||actif)return survol==id?1:0;
            float p=Math.Min(1,(float)S(T-debutSurvol)*6.8f);
            p=1-(1-p)*(1-p)*(1-p);
            return id==survol?p:id==ancienSurvol?1-p:0;
        }
        void Defiler(int pas){
            int index=Array.IndexOf(ordre,theme);
            int i=ordre[(index<0?(pas>0?0:ordre.Length-1):(index+pas+ordre.Length)%ordre.Length)];
            Personnaliser(i<3?60+i:62+i);Invalidate();
        }
        void Toile(int i,double temps,bool petit){
            if(i==3&&photo!=null){
                float k=(float)Math.Sin(temps*.32)*4;
                g.DrawImage(photo,537+k,87,526,331);return;
            }
            if(i==2){
                var cadre=g.Save();
                g.TranslateTransform(800,252);g.ScaleTransform(.91f,.91f);g.TranslateTransform(-800,-252);
                Fond(i,temps,petit);g.Restore(cadre);
            }else Fond(i,temps,petit);
            if(i<3){
                for(int j=0;j<57;j++){
                    float x=555+j*131%496,y=100+j*89%308;
                    double f=Math.Sin(j*21+temps*.88);
                    if(Math.Abs(x-795)>164||Math.Abs(y-250)>126)
                        Rond(x,y+(float)f*3,j%4==0?1.4f:.74f,Color.FromArgb((int)(106+79*f),Col(couleurs[i])));
                }
            }
        }
        void Galerie(){
            var st=g.Save();g.ResetClip();g.ResetTransform();
            int w=ClientSize.Width,h=ClientSize.Height;
            if(w<=0||h<=0){g.Restore(st);return;}
            double t=atmos.Elapsed.TotalSeconds;
            if(theme==3&&photo!=null){
                float k=Math.Max((w+20f)/photo.Width,(h+20f)/photo.Height);
                g.DrawImage(photo,(w-photo.Width*k)/2+5*(float)Math.Sin(t*.4),(h-photo.Height*k)/2,photo.Width*k,photo.Height*k);
            }else{
                float z=Math.Max(w/485f,h/324f);
                var cadre=g.Save();
                g.TranslateTransform(w*.5f,h*.5f);g.ScaleTransform(z,z);g.TranslateTransform(-800,-254);
                Toile(theme,t,false);g.Restore(cadre);
            }
            Color noir=Mix(Col(0x04060a),Ambiance,.025f);
            using(var voile=new LinearGradientBrush(new Point(-1,0),new Point(w+1,0),noir,Color.Transparent)){
                voile.InterpolationColors=new ColorBlend{Positions=new float[]{0,.16f,.39f,.53f,.68f,1},Colors=new[]{Color.FromArgb(153,noir),Color.FromArgb(193,noir),Color.FromArgb(190,noir),Color.FromArgb(130,noir),Color.FromArgb(9,noir),Color.FromArgb(32,noir)}};
                g.FillRectangle(voile,0,0,w,h);
            }
            using(var voile=new LinearGradientBrush(new Point(0,-1),new Point(0,h+1),noir,noir)){
                voile.InterpolationColors=new ColorBlend{Positions=new float[]{0,.12f,.25f,.46f,.59f,.76f,1},Colors=new[]{Color.FromArgb(174,noir),Color.FromArgb(114,noir),Color.FromArgb(0,noir),Color.FromArgb(0,noir),Color.FromArgb(130,noir),Color.FromArgb(114,noir),Color.FromArgb(226,noir)}};
                g.FillRectangle(voile,0,0,w,h);
            }
            g.Restore(st);
        }
        void CommandesDecor(){
            Bloc(560,380,472,41,Color.FromArgb(142,fond),20);Rond(580,401,4,Ambiance);Texte(fonds[theme],595,400,15,blanc,1);
            for(int j=0;j<ordre.Length;j++){
                int x=779+j*20,i=ordre[j];
                bool hot=ZoneClic(i<3?60+i:62+i,x-9,386,18,29);
                if(theme==i)Bloc(x-7,398,14,5,Ambiance,2.5f);
                else Rond(x,400.5f,hot?4:2.6f,hot?blanc:Col(0x555966));
            }
            for(int j=0;j<2;j++){
                int x=973+42*j,id=83+j,d=j==0?-1:1;
                bool hot=ZoneClic(id,x-17,384,34,33);
                Rond(x,400,15,Mix(panneau,Ambiance,presse==id?.35f:.06f+.12f*Effet(id)));
                Trait(x-2*d,395,x+3*d,400,hot?Ton:blanc,1.7f);
                Trait(x-2*d,405,x+3*d,400,hot?Ton:blanc,1.7f);
            }
        }
        void Style54(){
            Texte("Personnalisation",47,120,33,blanc,2);
            Texte("Choisis un décor",49,165,18,blanc,1);
            Texte("Survole pour animer",704,165,14,gris,0,2);
            for(int k=0;k<6;k++){
                int i=ordre[k],id=i<3?60+i:62+i,x=48+223*(k%3),y=184+k/3*145;
                bool hot=ZoneClic(id,x,y,210,134);
                float e=Effet(id);
                y-=(int)(e*3);
                Bloc(x,y,210,134,Mix(panneau,Col(couleurs[i]),theme==i?.1f:e*.045f),16);
                using(var forme=Forme(x,y,210,134,16)){
                    var s=g.Save();g.SetClip(forme,CombineMode.Intersect);
                    g.SetClip(new RectangleF(x,y,210,96),CombineMode.Intersect);
                    float z=.406f+.02f*e;
                    g.TranslateTransform(x+105,y+48);g.ScaleTransform(z,z);g.TranslateTransform(-800,-255);
                    if(hot&&anime)Toile(i,atmos.Elapsed.TotalSeconds,false);
                    else Couche(4+i,530,88,540,334,delegate{Toile(i,0,true);});
                    g.Restore(s);
                    using(var p=new Pen(theme==i?Col(couleurs[i]):hot?blanc:bord,theme==i?2:1))g.DrawPath(p,forme);
                }
                Texte(fonds[i],x+15,y+115,16,blanc,1);
                Rond(x+186,y+116,9,Col(couleurs[i]));
                if(i==theme){Trait(x+182,y+116,x+185,y+119,fond,2);Trait(x+185,y+119,x+190,y+113,fond,2);}
            }
            Texte("Fond personnel",49,523,18,blanc,1);
            Texte("Ton image reste sur ce PC.",49,556,15,gris);
            Bloc(48,596,656,56,panneau,14,true);
            if(photo!=null){
                g.DrawImage(photo,60,603,66,42);
                Bouton(63,theme==3?"Image active":"Utiliser l’image",140,604,171,theme==3,40);
                Bouton(64,"Changer",420,604,126,false,40);Bouton(65,"Retirer",554,604,137,false,40);
            }else{
                Texte("Image personnelle",67,613,16,blanc,1);
                Texte("PNG, JPG ou BMP",67,634,13,gris);
                Bouton(64,"Importer une image",488,604,201,false,40);
            }
            Texte("Couleur d’accent",729,173,18,blanc,1);
            Bloc(729,197,303,125,panneau,15,true);
            for(int i=0;i<nuances.Length;i++){
                int x=764+i*39;bool hot=ZoneClic(70+i,x-18,208,36,41);
                if(accent.ToArgb()==nuances[i].ToArgb()||hot)Rond(x,229,16,blanc,1.5f);
                Rond(x,229,12+Effet(70+i),nuances[i]);
            }
            Bouton(77,"Autre couleur",743,261,275,false,44);
            Texte("Affichage",729,349,18,blanc,1);
            Option(8,"Fond animé",anime,729,372,303);
            Option(78,"Logo au lancement",ouverture,729,437,303);
            Option(79,"Plein écran   ·   F11",plein,729,502,303);
            Bouton(80,"Style par défaut",729,596,303,false,44);
            if(etatPrefs!=""&&!etatPrefs.StartsWith("Préférences"))Texte(etatPrefs,48,664,12,gris,0,0,950);
        }
    }
}