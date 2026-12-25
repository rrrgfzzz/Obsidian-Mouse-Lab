using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
namespace TestSouris {
    internal sealed partial class Appli {
        static readonly int[] ordre={0,1,2,4,5,6,7,8,9,10};
        static readonly int[] couleurs={0xe0e6ff,0x68dbff,0xffb477,0xf3f3f5,0x68efd0,0xff8ea7,0xc3acff,0xe6e7ea,0xcfd6e4,0x7fe7df,0xffd97a};
        static int IdTheme(int i){return i<3?60+i:i<=6?62+i:84+i;}
        static bool EstTheme(int id){
            for(int k=0;k<ordre.Length;k++)if(IdTheme(ordre[k])==id)return true;
            return false;
        }
        static string NomImageTheme(int i){return i==7?"Sabre.jpg":i==8?"Ange.jpg":i==9?"Cristal.jpg":"Eclat.jpg";}
        static readonly Bitmap[] imagesThemes=new Bitmap[11];
        static Bitmap ImageTheme(int i){
            if(i<7||i>10)return null;
            if(imagesThemes[i]==null){
                try{
                    using(var flux=typeof(Appli).Assembly.GetManifestResourceStream(NomImageTheme(i)))
                    using(var image=new Bitmap(flux))imagesThemes[i]=new Bitmap(image);
                }catch(Exception){return null;}
            }
            return imagesThemes[i];
        }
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
            float p=Math.Min(1,(float)S(T-debutSurvol)*11f);
            p=1-(1-p)*(1-p)*(1-p);
            return id==survol?p:id==ancienSurvol?1-p:0;
        }
        void Defiler(int pas){
            int index=Array.IndexOf(ordre,theme);
            int i=ordre[(index<0?(pas>0?0:ordre.Length-1):(index+pas+ordre.Length)%ordre.Length)];
            Personnaliser(IdTheme(i));Invalidate();
        }
        void Toile(int i,double temps,bool petit){
            if(i==3&&photo!=null){
                float k=(float)Math.Sin(temps*.32)*4;
                g.DrawImage(photo,537+k,87,526,331);return;
            }
            Bitmap decor=ImageTheme(i);
            if(decor!=null){
                float k=(float)Math.Sin(temps*.32)*5;
                g.DrawImage(decor,537+k,87,526,331);return;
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
        Bitmap fondGalerie,voileGalerie,galerieImage,galerieStatique;
        int galerieL,galerieH,galerieTheme,voileL,voileH,voileTheme,statiqueL,statiqueH,statiqueTheme;
        long galerieTemps;
        bool GalerieAnimee(){return (theme==3?photo:ImageTheme(theme))==null;}
        void DessinerFondGalerie(Graphics c,int w,int h,double t,Bitmap image,bool anime){
            c.Clear(fond);
            c.SmoothingMode=SmoothingMode.AntiAlias;
            c.InterpolationMode=InterpolationMode.HighQualityBilinear;
            if(theme==0&&image==null){
                art.PeindreFenetre(c,w,h,t,anime);
            }else if(theme>=4&&theme<=6&&image==null){
                // Paysages : le décor fixe est agrandi une seule fois ; seules les
                // étoiles sont redessinées à chaque image, directement en pixels.
                if(galerieStatique==null||statiqueTheme!=theme||statiqueL!=w||statiqueH!=h){
                    Bitmap fixe=PaysageFixe(theme);
                    if(galerieStatique==null||statiqueL!=w||statiqueH!=h){
                        if(galerieStatique!=null)galerieStatique.Dispose();
                        galerieStatique=new Bitmap(w,h,PixelFormat.Format32bppPArgb);
                    }
                    using(var sg=Graphics.FromImage(galerieStatique)){
                        sg.Clear(fond);
                        sg.SmoothingMode=SmoothingMode.AntiAlias;
                        sg.InterpolationMode=InterpolationMode.HighQualityBilinear;
                        float zs=Math.Max(w/485f,h/324f);
                        sg.TranslateTransform(w*.5f,h*.5f);sg.ScaleTransform(zs,zs);sg.TranslateTransform(-800,-254);
                        sg.DrawImage(fixe,550,84,504,345);
                    }
                    statiqueTheme=theme;statiqueL=w;statiqueH=h;
                }
                c.DrawImageUnscaled(galerieStatique,0,0);
                float zd=Math.Max(w/485f,h/324f);
                Graphics exterieur=g;
                try{
                    g=c;
                    PaysageEtoiles(theme,t,w*.5f,h*.5f,zd);
                }finally{g=exterieur;}
            }else if(image!=null){
                float k=Math.Max((w+20f)/image.Width,(h+20f)/image.Height);
                float glisse=(float)(5*Math.Sin(t*.4));
                c.DrawImage(image,(w-image.Width*k)/2+glisse,(h-image.Height*k)/2,image.Width*k,image.Height*k);
            }else{
                float z=Math.Max(w/485f,h/324f);
                Graphics exterieur=g;
                try{
                    g=c;
                    var cadre=g.Save();
                    g.TranslateTransform(w*.5f,h*.5f);g.ScaleTransform(z,z);g.TranslateTransform(-800,-254);
                    Toile(theme,t,false);g.Restore(cadre);
                }finally{g=exterieur;}
            }
            if(voileGalerie==null||voileL!=w||voileH!=h||voileTheme!=theme){
                if(voileGalerie==null||voileL!=w||voileH!=h){
                    if(voileGalerie!=null)voileGalerie.Dispose();
                    voileGalerie=new Bitmap(w,h,PixelFormat.Format32bppPArgb);
                }
                using(var vg=Graphics.FromImage(voileGalerie)){
                    vg.Clear(Color.Transparent);
                    Color noir=Mix(Col(0x04060a),Ambiance,.025f);
                    using(var voile=new LinearGradientBrush(new Point(-1,0),new Point(w+1,0),noir,Color.Transparent)){
                        voile.InterpolationColors=new ColorBlend{Positions=new float[]{0,.16f,.39f,.53f,.68f,1},Colors=new[]{Color.FromArgb(153,noir),Color.FromArgb(193,noir),Color.FromArgb(190,noir),Color.FromArgb(130,noir),Color.FromArgb(9,noir),Color.FromArgb(32,noir)}};
                        vg.FillRectangle(voile,0,0,w,h);
                    }
                    using(var voile=new LinearGradientBrush(new Point(0,-1),new Point(0,h+1),noir,noir)){
                        voile.InterpolationColors=new ColorBlend{Positions=new float[]{0,.12f,.25f,.46f,.59f,.76f,1},Colors=new[]{Color.FromArgb(174,noir),Color.FromArgb(114,noir),Color.FromArgb(0,noir),Color.FromArgb(0,noir),Color.FromArgb(130,noir),Color.FromArgb(114,noir),Color.FromArgb(226,noir)}};
                        vg.FillRectangle(voile,0,0,w,h);
                    }
                }
                voileL=w;voileH=h;voileTheme=theme;
            }
            c.DrawImageUnscaled(voileGalerie,0,0);
        }
        void Galerie(){
            var st=g.Save();g.ResetClip();g.ResetTransform();
            int w=ClientSize.Width,h=ClientSize.Height;
            if(w<=0||h<=0){g.Restore(st);return;}
            double t=atmos.Elapsed.TotalSeconds;
            Bitmap image=theme==3?photo:ImageTheme(theme);
            bool animee=anime&&image==null;
            long maintenant=T;
            bool valide=fondGalerie!=null&&galerieL==w&&galerieH==h&&galerieTheme==theme&&galerieImage==image;
            long delaiFond=theme==0?F/10:F/15;
            if(!valide||(animee&&maintenant-galerieTemps>=delaiFond)){
                if(fondGalerie==null||galerieL!=w||galerieH!=h){
                    if(fondGalerie!=null)fondGalerie.Dispose();
                    fondGalerie=new Bitmap(w,h,PixelFormat.Format32bppPArgb);
                }
                using(var cg=Graphics.FromImage(fondGalerie))DessinerFondGalerie(cg,w,h,t,image,anime);
                galerieL=w;galerieH=h;galerieTheme=theme;galerieImage=image;galerieTemps=maintenant;
            }
            // Le fond est opaque et couvre toute la fenêtre : SourceCopy évite
            // le mélange alpha pixel par pixel de DrawImageUnscaled.
            var mode=g.CompositingMode;
            g.CompositingMode=CompositingMode.SourceCopy;
            g.DrawImageUnscaled(fondGalerie,0,0);
            g.CompositingMode=mode;
            g.Restore(st);
        }
        void CommandesDecor(float x,float y,float w){
            float yc=y+21;
            Bloc(x,y,w,42,Color.FromArgb(150,fond),21);Rond(x+22,yc,4,Ambiance);Texte(fonds[theme],x+38,yc-1,15,blanc,1);
            for(int j=0;j<ordre.Length;j++){
                float px=x+w-279.5f+j*17f;int i=ordre[j];
                bool hot=ZoneClic(IdTheme(i),px-8,yc-14,16,29);
                if(theme==i)Bloc(px-7,yc-2,14,5,Ambiance,2.5f);
                else Rond(px,yc,hot?4:2.6f,hot?blanc:Col(0x555966));
            }
            for(int j=0;j<2;j++){
                int px=(int)(x+w-(j==0?59:17)),id=83+j,d=j==0?-1:1;
                bool hot=ZoneClic(id,px-17,yc-16.5f,34,33);
                Rond(px,yc,15,Mix(panneau,Ambiance,presse==id?.35f:.06f+.12f*Effet(id)));
                Trait(px-2*d,yc-5,px+3*d,yc,hot?Ton:blanc,1.7f);
                Trait(px-2*d,yc+5,px+3*d,yc,hot?Ton:blanc,1.7f);
            }
        }
        void Style54(){
            Texte("Personnalisation",47,120,33,blanc,2);
            Texte("Choisis un décor",49,165,18,blanc,1);
            Texte("Survole pour animer",700,165,14,gris,0,2);
            for(int k=0;k<ordre.Length;k++){
                int i=ordre[k],id=IdTheme(i);
                float x=48+(k%5)*132.5f,y=184+(k/5)*118;
                bool hot=ZoneClic(id,x,y,122,108);
                float e=Effet(id);
                y-=(int)(e*3);
                Bloc(x,y,122,108,Mix(panneau,Col(couleurs[i]),theme==i?.1f:e*.045f),14);
                using(var forme=Forme(x,y,122,108,14)){
                    var s=g.Save();g.SetClip(forme,CombineMode.Intersect);
                    g.SetClip(new RectangleF(x,y,122,74),CombineMode.Intersect);
                    float z=.24f+.015f*e;
                    g.TranslateTransform(x+61,y+37);g.ScaleTransform(z,z);g.TranslateTransform(-800,-255);
                    if(hot&&anime)Toile(i,atmos.Elapsed.TotalSeconds,false);
                    else Couche(20+i,530,88,540,334,delegate{Toile(i,0,true);});
                    g.Restore(s);
                    using(var p=new Pen(theme==i?Col(couleurs[i]):hot?blanc:bord,theme==i?2:1))g.DrawPath(p,forme);
                }
                Texte(fonds[i],x+12,y+91,14,blanc,1);
                Rond(x+106,y+91,8,Col(couleurs[i]));
                if(i==theme){Trait(x+102,y+91,x+105,y+94,fond,1.8f);Trait(x+105,y+94,x+110,y+88,fond,1.8f);}
            }
            Texte("Fond personnel",49,448,18,blanc,1);
            Texte("Ton image reste sur ce PC.",49,480,15,gris);
            Bloc(48,504,656,56,panneau,14,true);
            if(photo!=null){
                g.DrawImage(photo,60,511,66,42);
                Bouton(63,theme==3?"Image active":"Utiliser l’image",140,512,171,theme==3,40);
                Bouton(64,"Changer",420,512,126,false,40);Bouton(65,"Retirer",554,512,137,false,40);
            }else{
                Texte("Image personnelle",67,521,16,blanc,1);
                Texte("PNG, JPG ou BMP",67,542,13,gris);
                Bouton(64,"Importer une image",488,512,201,false,40);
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
            Bloc(48,570,656,56,panneau,14,true);
            Texte("Langue de l’interface",67,598,15,blanc,1);
            Bouton(200,"Français",402,579,138,langue==0,38);
            Bouton(201,"English",548,579,138,langue==1,38);
            Bouton(80,"Style par défaut",729,596,303,false,44);
            if(etatPrefs!=""&&!etatPrefs.StartsWith("Préférences")&&!etatPrefs.StartsWith("Preferences"))Texte(etatPrefs,48,650,12,gris,0,0,950);
        }
    }
}