using System;
using System.IO;
using System.Text;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
namespace TestSouris
{
    internal sealed partial class Appli
    {
        int theme=4;
        Color accent=Col(0x68efd0);
        static readonly Color[] nuances={Col(0xf3f3f5),Col(0x82e0ff),Col(0x81edbd),Col(0xb598ff),Col(0xff97c6),Col(0xff875d),Col(0xf7de6d)};
        static readonly string[] fonds={"Obsidian","Flux","Éclipse","Mon image","Boréale","Rétro","Lunaire","Sabre","Ange","Cristal","Éclat"};
        string chemin="",fichier,etatPrefs="";
        bool plein,pleinAuDepart,ouverture=true,demarre,transition,maxAvant;
        long lancement;
        Bitmap photo;
        Rectangle avant;
        Size fenetre;
        float zoom=1,origineX,origineY;
        bool Intro { get{return lancement!=0;} }
        Color Encre {get{return (accent.R*299+accent.G*587+accent.B*114)>142000?fond:blanc;}}
        Color Ton {get{return accent.GetBrightness()<.41f?Color.FromArgb((accent.R+218)/2,(accent.G+228)/2,(accent.B+236)/2):accent;}}
        const string FormatFenetre="ESPACE57",AncienFormatFenetre="COMPACT56";
        static double Echelle(Rectangle r,double largeurMax,double margeLargeur,double margeHauteur){
            return Math.Min(largeurMax/W,Math.Min((r.Width-margeLargeur)/W,(r.Height-margeHauteur)/H));
        }
        static Size Dimensions(Rectangle r,double k){return new Size((int)Math.Round(W*k),(int)Math.Round(H*k));}
        static Size Compacte(Rectangle r){return Dimensions(r,Echelle(r,920.0,32.0,74.0));}
        static Size TailleInitiale(Rectangle r){
            double k=Echelle(r,1320.0,48.0,90.0);
            double mini=Echelle(r,920.0,32.0,74.0);
            if(k<mini)k=mini;
            return Dimensions(r,k);
        }
        void Compacter(){
            var zone=Screen.FromControl(this).WorkingArea;
            if(plein)BasculerEcran();
            transition=true;
            WindowState=FormWindowState.Normal;
            ClientSize=Compacte(zone);
            Location=new Point(zone.Left+(zone.Width-Width)/2,zone.Top+(zone.Height-Height)/2);
            fenetre=ClientSize;transition=false;
            Redimensionner();Rafraichir();Sauver();
        }
        void Redimensionner(){
            if(ClientSize.Width<10||ClientSize.Height<10)return;
            zoom=Math.Min(ClientSize.Width/(float)W,ClientSize.Height/(float)H);
            origineX=(ClientSize.Width-W*zoom)/2;origineY=(ClientSize.Height-H*zoom)/2;
        }
        protected override void OnResize(EventArgs e){
            base.OnResize(e);Redimensionner();
            if(demarre&&!transition&&!plein&&WindowState==FormWindowState.Normal)fenetre=ClientSize;
            Invalidate();
        }
        protected override void OnResizeEnd(EventArgs e){base.OnResizeEnd(e);Sauver();}
        protected override void OnShown(EventArgs e){
            base.OnShown(e);demarre=true;
            if(pleinAuDepart)BasculerEcran();
            if(ouverture)lancement=T;
            Invalidate();
        }
        void BasculerEcran(){
            transition=true;
            if(!plein){
                maxAvant=WindowState==FormWindowState.Maximized;
                var ecran=Screen.FromControl(this).Bounds;
                avant=maxAvant?RestoreBounds:Bounds;
                plein=true;WindowState=FormWindowState.Normal;FormBorderStyle=FormBorderStyle.None;Bounds=ecran;
            }else{
                FormBorderStyle=FormBorderStyle.Sizable;Bounds=avant;plein=false;
                if(maxAvant)WindowState=FormWindowState.Maximized;
            }
            transition=false;Redimensionner();Sauver();Rafraichir();
        }
        protected override void OnFormClosed(FormClosedEventArgs e){
            Sauver();base.OnFormClosed(e);
        }
        static int Entier(string s,int min,int max,int def){
            int x;return Int32.TryParse(s,out x)&&x>=min&&x<=max?x:def;
        }
        void Charger(){
            try{
                if(!File.Exists(fichier)||new FileInfo(fichier).Length>20000)return;
                string[] s=File.ReadAllLines(fichier,Encoding.UTF8);
                if(s.Length<13||s[0]!="OBS4")return;
                theme=Entier(s[1],0,10,4);
                langue=s.Length>14?Entier(s[14],0,1,0):0;
                accent=Col(Entier(s[2],0,16777215,0xf3f3f5));
                anime=s[3]=="1";ouverture=s[4]=="1";choix=Entier(s[5],0,3,2);
                cm=Entier(s[6],0,3,1);indiceSeuil=Entier(s[7],0,2,1);
                bool ancienne=s.Length>13&&s[13]==AncienFormatFenetre;
                bool nouvelleTaille=s.Length>13&&(s[13]==AncienFormatFenetre||s[13]==FormatFenetre);
                pleinAuDepart=nouvelleTaille&&s[8]=="1";
                fenetre=new Size(Entier(s[9],640,16384,0),Entier(s[10],360,16384,0));
                if(!nouvelleTaille&&(fenetre.Width>920||fenetre.Height>532))fenetre=Size.Empty;
                // Les anciennes préférences enregistrées au format compact par défaut
                // s’ouvrent une fois dans la fenêtre plus spacieuse.
                if(ancienne&&fenetre.Width<=920&&fenetre.Height<=532)fenetre=Size.Empty;
                if(s[11]!=""&&!Photo(s[11])&&theme==3){theme=0;etatPrefs="Image introuvable. Thème Obsidian activé.";}
                if(!anime)atmos.Stop();
            }catch(Exception){theme=0;etatPrefs="Réglages illisibles. Les valeurs par défaut restent disponibles.";}
        }
        void Sauver(){
            if(!demarre||transition||String.IsNullOrEmpty(fichier))return;
            try{
                Directory.CreateDirectory(Path.GetDirectoryName(fichier));
                string[] data={"OBS4",theme.ToString(),(accent.ToArgb()&0xffffff).ToString(),anime?"1":"0",ouverture?"1":"0",
                    choix.ToString(),cm.ToString(),indiceSeuil.ToString(),plein?"1":"0",fenetre.Width.ToString(),fenetre.Height.ToString(),chemin,"END",FormatFenetre,langue.ToString()};
                File.WriteAllLines(fichier,data,new UTF8Encoding(false));
                etatPrefs="Préférences enregistrées sur ce PC.";
            }catch(Exception){etatPrefs="Enregistrement impossible. Tes réglages restent actifs pour cette session.";}
        }
        bool Photo(string cheminLocal){
            try{
                if(!Path.IsPathRooted(cheminLocal)||cheminLocal.StartsWith(@"\\")||!File.Exists(cheminLocal))return false;
                string ext=Path.GetExtension(cheminLocal).ToLowerInvariant();
                if(ext!=".png"&&ext!=".jpg"&&ext!=".jpeg"&&ext!=".bmp")return false;
                if(new FileInfo(cheminLocal).Length>60L*1024*1024)return false;
                using(var fs=File.OpenRead(cheminLocal))
                using(var image=Image.FromStream(fs,false,false)){
                    if((long)image.Width*image.Height>64000000)return false;
                    var nouvelle=new Bitmap(1620,1020,PixelFormat.Format32bppPArgb);
                    using(var gr=Graphics.FromImage(nouvelle)){
                        float f=Math.Max(1620f/image.Width,1020f/image.Height);
                        gr.InterpolationMode=InterpolationMode.HighQualityBicubic;
                        gr.DrawImage(image,(1620-f*image.Width)*.5f,(1020-f*image.Height)*.5f,f*image.Width,f*image.Height);
                    }
                    if(photo!=null)photo.Dispose();photo=nouvelle;chemin=cheminLocal;return true;
                }
            }catch(Exception){return false;}
        }
        void OuvrirImage(){
            using(var choixFichier=new OpenFileDialog{Title=L("Choisir le fond du menu","Choose the menu background"),Filter=L("Images locales|*.png;*.jpg;*.jpeg;*.bmp","Local images|*.png;*.jpg;*.jpeg;*.bmp"),Multiselect=false,CheckFileExists=true}){
                if(choixFichier.ShowDialog(this)!=DialogResult.OK)return;
                if(!Photo(choixFichier.FileName)){etatPrefs="Choisis un PNG, JPEG ou BMP local de moins de 60 Mo et 64 mégapixels.";return;}
                theme=3;Sauver();
            }
        }
        void Personnaliser(int id){
            int themeChoisi=-1;
            for(int k=0;k<ordre.Length;k++)if(IdTheme(ordre[k])==id)themeChoisi=ordre[k];
            if(themeChoisi>=0){theme=themeChoisi;accent=Ambiance;}
            else if(id==63){if(photo==null){OuvrirImage();return;}theme=3;}
            else if(id==64){OuvrirImage();return;}
            else if(id==65){chemin="";if(photo!=null)photo.Dispose();photo=null;if(theme==3)theme=0;}
            else if(id>=70&&id<77)accent=nuances[id-70];
            else if(id==77){
                using(var d=new ColorDialog{Color=accent,FullOpen=true,AnyColor=true}){
                    if(d.ShowDialog(this)==DialogResult.OK)accent=d.Color;else return;
                }
            }else if(id==78)ouverture=!ouverture;
            else if(id==79){BasculerEcran();return;}
            else if(id==80){theme=0;accent=argent;ouverture=true;anime=true;atmos.Start();}
            Sauver();
        }
        void Lancement(double t){
            zones.Clear();g.Clear(fond);
            float a=(float)Math.Min(1,t/.65);
            float taille=55+25*(1-(1-a)*(1-a));
            Marque(g,492-taille/2,277-taille/2,taille);
            Texte("OBSIDIAN",492,365,31,Color.FromArgb((int)(255*a),blanc),2,1);
            Trait(395,413,589,413,bord,2);Trait(395,413,395+194*(float)Math.Min(1,t/1.05),413,Ton,2);
            Texte("Cliquer pour passer",492,618,14,gris,0,1);
        }
        readonly Bitmap[] fondsFixes=new Bitmap[32];
        Bitmap ConstruireCouche(int index,int x,int y,int w,int h,Action dessiner){
            Bitmap cache=fondsFixes[index];
            if(cache==null){
                cache=new Bitmap(w,h,PixelFormat.Format32bppPArgb);
                Graphics sortie=g;
                try{
                    using(var decor=Graphics.FromImage(cache)){
                        decor.SmoothingMode=SmoothingMode.AntiAlias;decor.TranslateTransform(-x,-y);
                        g=decor;dessiner();
                    }
                }finally{g=sortie;}
                fondsFixes[index]=cache;
            }
            return cache;
        }
        void Couche(int index,int x,int y,int w,int h,Action dessiner){
            g.DrawImage(ConstruireCouche(index,x,y,w,h,dessiner),x,y,w,h);
        }
        void Halo(float x,float y,float a,float b,Color c){
            using(var contour=new GraphicsPath()){
                contour.AddEllipse(x-a,y-b,2*a,2*b);
                using(var h=new PathGradientBrush(contour)){
                    h.CenterColor=c;h.SurroundColors=new[]{Color.FromArgb(0,c)};g.FillPath(h,contour);
                }
            }
        }
        readonly PointF[] pointsFlux=new PointF[65];
        // Décor fixe du paysage (sans les étoiles animées), mis en cache par Couche.
        void PaysageDecor(int id){
            Color lumiere=id==4?Col(0x5dffe1):id==5?Col(0xff8664):Col(0xe4bbff);
            Color ciel=id==4?Col(0x205486):id==5?Col(0x92236b):Col(0x5246a5);
            {
                using(var sky=new LinearGradientBrush(new Point(0,83),new Point(0,328),Col(0x08091d),id==4?Col(0x297583):id==5?Col(0xf45176):Col(0xbd85bf)))
                    g.FillRectangle(sky,550,84,504,242);
                Halo(801,254,248,172,Color.FromArgb(156,ciel));
                Halo(799,248,175,139,Color.FromArgb(100,lumiere));
                Random r=new Random(930);
                for(int i=0;i<130;i++)Rond(575+r.Next(455),99+r.Next(204),i%8==0?1.2f:.65f,Color.FromArgb(r.Next(40,190),blanc));
                if(id==4){
                    for(int layer=0;layer<2;layer++)for(int i=0;i<458;i++){
                        float x=565+i;
                        float z=(float)Math.Sin(i*.019+layer*2.7);
                        float y=216+layer*37+z*32+(float)Math.Cos(i*.044)*16;
                        int a=(int)(Math.Sin(i*Math.PI/458)*(170+48*Math.Sin(i*.34)));
                        using(var b=new LinearGradientBrush(new PointF(x,y-118),new PointF(x,y+3),Color.FromArgb(0,ciel),Color.FromArgb(a,layer==0?Col(0x55ffba):Col(0x54d8ff))))
                            g.FillRectangle(b,x,y-117,1.3f,118);
                    }
                }else if(id==5){
                    using(var s=new LinearGradientBrush(new Point(0,123),new Point(0,305),Col(0xffe98a),Col(0xff257c))){
                        var st=g.Save();using(var disc=new GraphicsPath()){disc.AddEllipse(711,126,176,176);g.SetClip(disc,CombineMode.Intersect);}
                        g.FillRectangle(s,710,125,179,81);
                        for(int j=0;j<9;j++)g.FillRectangle(s,710,208+j*11,179,10-j*.78f);
                        g.Restore(st);
                    }
                }else{
                    Halo(805,206,132,132,Color.FromArgb(136,255,194,249));
                    using(var lune=new GraphicsPath()){
                        lune.AddEllipse(741,142,128,128);
                        using(var region=new Region(lune))using(var vide=new GraphicsPath())using(var ivoire=new SolidBrush(Col(0xffefd8))){
                            vide.AddEllipse(762,123,119,119);region.Exclude(vide);g.FillRegion(ivoire,region);
                        }
                    }
                    Rond(805,206,85,Color.FromArgb(69,blanc),1);
                    Rond(805,206,93,Color.FromArgb(42,blanc),1);
                    for(int j=0;j<7;j++){
                        int x=840+j*18;int y=212+(int)(Math.Cos(j*2.7)*21);
                        Trait(x-6,y-2,x,y+1,blanc,1.4f);Trait(x,y+1,x+5,y-4,blanc,1.4f);
                    }
                }
                for(int j=0;j<3;j++){
                    var montagne=new PointF[65];
                    for(int i=0;i<=62;i++){
                        float x=550+i*8;
                        montagne[i]=new PointF(x,287+j*16-(float)Math.Abs(x-804)*.31f+(float)(13*Math.Sin(i*.42+j*3)+8*Math.Cos(i*.74+j)+r.Next(9)));
                    }
                    montagne[63]=new PointF(1046,322);montagne[64]=new PointF(550,322);
                    using(var b=new LinearGradientBrush(new Point(0,156),new Point(0,335),Mix(ciel,fond,.31f+j*.26f),j==2?Col(0x090b1c):Mix(ciel,fond,.12f+j*.32f)))g.FillPolygon(b,montagne);
                    if(id==5)using(var pen=new Pen(Color.FromArgb(140,lumiere),1.2f))g.DrawLines(pen,montagne);
                }
                if(id==5){
                    for(int i=0;i<67;i++){
                        int x=550+i*8,y=322-r.Next(10,28)-(int)(Math.Abs(x-800)*r.NextDouble()*.38);
                        Bloc(x,y,11,330-y,Col(0x160f2d),1);
                        for(int q=y+5;q<322;q+=5)if(r.Next(3)==0)Trait(x+2,q,x+5,q,Color.FromArgb(163,255,109,155),1);
                    }
                }else{
                    for(int j=0;j<110;j++){
                        int x=557+r.Next(480);
                        int h=(int)(Math.Pow(Math.Abs(x-800)/245.0,2)*r.Next(34,126));
                        if(h<9)continue;
                        for(int k=0;k<6;k++){
                            float y=322-h+k*h*.14f,w=h*(.04f+k*.02f);
                            using(var b=new SolidBrush(Col(0x090d1c)))g.FillPolygon(b,new[]{new PointF(x,y),new PointF(x-w,y+h*.32f),new PointF(x+w,y+h*.32f)});
                        }
                    }
                }
                using(var b=new LinearGradientBrush(new Point(0,321),new Point(0,430),Color.FromArgb(104,ciel),fond))g.FillRectangle(b,550,322,504,107);
                if(id==5){
                    for(int i=-12;i<=12;i++)Trait(800+i*10,322,800+i*53,429,Color.FromArgb(110,lumiere));
                    for(int i=0;i<10;i++)Trait(550,322+i*i,1054,322+i*i,Color.FromArgb(100,lumiere));
                }else for(int i=0;i<240;i++){
                    int y=r.Next(94),x=799+r.Next(-20-y,21+y);
                    Trait(x,y+323,x+r.Next(3,27),y+323,Color.FromArgb(r.Next(16,123),lumiere));
                }
                for(int i=0;i<2;i++){
                    int x=i==0?550:926;
                    using(var b=new LinearGradientBrush(new Point(x-1,0),new Point(x+129,0),i==0?Color.FromArgb(115,fond):Color.FromArgb(0,fond),i==0?Color.FromArgb(0,fond):Color.FromArgb(115,fond)))
                        g.FillRectangle(b,x,84,128,345);
                }
                                using(var b=new LinearGradientBrush(new Point(0,345),new Point(0,429),Color.FromArgb(0,fond),Color.FromArgb(173,fond)))g.FillRectangle(b,550,346,504,83);
            }
        }
        // Étoiles animées, dessinées en coordonnées logiques (cx=800, cy=254, z=1)
        // ou directement en pixels fenêtre (cx=w/2, cy=h/2, z=zoom).
        void PaysageEtoiles(int theme,double t,float cx,float cy,float z){
            Color lumiere=theme==4?Col(0x5dffe1):theme==5?Col(0xff8664):Col(0xe4bbff);
            for(int i=0;i<36;i++){
                double phase=i*7.71+t*(.4+i%4*.2);
                float lx=607+i*127%378+(float)Math.Sin(phase)*6,ly=112+i*47%187+(float)Math.Cos(phase)*9;
                Rond(cx+z*(lx-800),cy+z*(ly-254),(i%6==0?1.9f:1)*z,Color.FromArgb((int)(108+104*Math.Sin(phase)),lumiere));
                if(i%4==0){
                    float u=810+(float)Math.Sin(phase)*50;
                    float ux=cx+z*(u-800),uy=cy+z*(327+i*2-254);
                    Trait(ux,uy,ux+14*z,uy,Color.FromArgb((int)(76+74*Math.Cos(phase)),lumiere),1.4f*z);
                }
            }
        }
        internal Bitmap PaysageFixe(int theme){
            return ConstruireCouche(10+theme,550,84,504,345,delegate{PaysageDecor(theme);});
        }
        void Paysage(int id,double t){
            Couche(10+id,550,84,504,345,delegate{PaysageDecor(id);});
            PaysageEtoiles(id,t,800,254,1);
        }
        void Fond(int cible,double t,bool miniature){
            if(cible>=4){Paysage(cible,t);return;}
            if(cible==0){ art.Peindre(g,t,anime&&!miniature);return; }
            if(cible==3){
                if(photo==null)return;
                float glisse=(float)(4*Math.Sin(t*.41));
                g.DrawImage(photo,-7+glisse,-6,1094,692);
                using(var voile=new LinearGradientBrush(new Point(-1,0),new Point(1082,0),Color.FromArgb(248,fond),Color.FromArgb(65,fond))){
                    voile.InterpolationColors=new ColorBlend{Positions=new float[]{0,.39f,.68f,1},Colors=new[]{Color.FromArgb(245,fond),Color.FromArgb(222,fond),Color.FromArgb(72,fond),Color.FromArgb(60,fond)}};
                    g.FillRectangle(voile,0,0,1080,H);
                }
                using(var ombre=new LinearGradientBrush(new Point(0,-1),new Point(0,H+1),fond,Color.Transparent)){
                    ombre.InterpolationColors=new ColorBlend{Positions=new float[]{0,.16f,.48f,.78f,1},Colors=new[]{Color.FromArgb(215,fond),Color.Transparent,Color.Transparent,Color.FromArgb(176,fond),fond}};
                    g.FillRectangle(ombre,0,0,1080,H);
                }return;
            }
            if(cible==1){
                Couche(1,396,0,684,538,delegate{
                    Halo(826,258,397,273,Color.FromArgb(183,0,86,158));
                    Halo(705,181,300,177,Color.FromArgb(143,71,30,168));
                });
                var points=pointsFlux;
                for(int j=0;j<44;j++){
                    double d=j/43.0;
                    for(int i=0;i<points.Length;i++){
                        double a=i/64.0,q=a*6.283;
                        double y=242+(d-.5)*140*Math.Cos(4*a+t*.43)+Math.Sin(q*1.1+t*.48+1.6*d)*84+Math.Sin(a*10.4-1.6*d+t*.34)*34;
                        points[i]=new PointF(498+(float)(a*605),(float)y);
                    }
                    Color v=Color.FromArgb((int)(100+94*Math.Pow(Math.Sin(d*7),2)),(int)(72+91*d), (int)(235-118*d),255);
                    using(var b=new LinearGradientBrush(new Point(495,0),new Point(1106,0),Color.Transparent,v)){
                        b.InterpolationColors=new ColorBlend{Positions=new float[]{0,.24f,.72f,1},Colors=new[]{Color.FromArgb(0,v),v,Color.FromArgb(185,100,221,255),Color.FromArgb(0,v)}};
                        using(var p=new Pen(b,j%11==0?2.5f:1.4f))g.DrawLines(p,points);
                    }
                }
            }else{
                Couche(2,493,9,588,487,delegate{
                    Halo(796,248,299,235,Color.FromArgb(155,132,50,24));
                    Halo(753,222,215,179,Color.FromArgb(207,247,90,25));
                });
                using(var orbite=new Pen(Color.FromArgb(42,255,190,115),1)){
                    for(int j=0;j<4;j++)g.DrawEllipse(orbite,644-j*13,97-j*13,304+j*26,304+j*26);
                }
                for(int i=0;i<135;i++){
                    float x=517+i*71%560,y=90+i*113%344;
                    Rond(x,y,i%6==0?1.1f:.65f,Color.FromArgb((int)(104+88*Math.Sin(i+t)),242,201,156));
                }
                var etat=g.Save();g.TranslateTransform(798,251);g.RotateTransform(-21+(float)Math.Sin(t*.32)*4);
                using(var p=new Pen(Color.FromArgb(128,229,161,114),1.2f)){
                    g.DrawEllipse(p,-241,-64,482,128);g.DrawEllipse(p,-225,-55,450,110);
                }
                double angle=t*.6;
                float xx=241*(float)Math.Cos(angle),yy=64*(float)Math.Sin(angle);
                if(yy<0)Rond(xx,yy,5,Col(0xffc289));
                using(var p=new LinearGradientBrush(new Point(-74,-128),new Point(60,125),Col(0xffedb5),Col(0xec4620)))g.FillEllipse(p,-130,-130,260,260);
                float vibration=(float)Math.Sin(t*.58)*6;
                using(var p=new LinearGradientBrush(new Point(-110,-135),new Point(40,130),Col(0x271b1b),Col(0x09090d)))
                    g.FillEllipse(p,-119+vibration,-122,252,252);
                using(var p=new Pen(Col(0xf5ab77),1.4f)){g.DrawArc(p,-241,-64,482,128,0,180);g.DrawArc(p,-225,-55,450,110,0,180);}
                if(yy>=0){Halo(xx,yy,23,23,Color.FromArgb(168,255,162,94));Rond(xx,yy,5,Col(0xffce98));}
                Halo(-103+vibration,-73,50,35,Color.FromArgb(175,255,187,115));
                g.Restore(etat);
            }
        }

        void Option(int id,string nom,bool valeur,int x,int y,int largeur){
            bool hot=ZoneClic(id,x,y,largeur,54);
            Bloc(x,y,largeur,54,Mix(panneau,Ambiance,Effet(id)*.09f),13,true);
            Texte(nom,x+17,y+26,15,blanc,1);
            Bloc(x+largeur-61,y+16,43,22,valeur?accent:bord,11);
            Rond(x+largeur-(valeur?29:50),y+27,7.5f,valeur?Encre:blanc);
        }
    }
}