using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
namespace TestSouris
{
    // Surface tubulaire animée dans l'espace. On calcule les normales puis on
    // échantillonne la réflexion d'un studio, sans fichier image ni accès réseau.
    internal sealed class Horizon : IDisposable
    {
        const int W=516,H=372,U=154,V=44,L=384;
        readonly Bitmap image=new Bitmap(W,H,PixelFormat.Format32bppPArgb);
        readonly int[] pixels=new int[W*H],studio=new int[L*L];
        readonly float[] zbuf=new float[W*H];
        readonly Vect[] points=new Vect[U*V];
        readonly Sommet[] s=new Sommet[U*V];
        readonly double[] cv=new double[V],sv=new double[V];
        double derniere=-2;
        Bitmap decor;
        struct Vect{
            public double x,y,z;
            public Vect(double a,double b,double c){x=a;y=b;z=c;}
            public static Vect operator +(Vect a,Vect b){return new Vect(a.x+b.x,a.y+b.y,a.z+b.z);}
            public static Vect operator -(Vect a,Vect b){return new Vect(a.x-b.x,a.y-b.y,a.z-b.z);}
            public static Vect operator *(Vect a,double b){return new Vect(a.x*b,a.y*b,a.z*b);}
            public Vect Croix(Vect a){return new Vect(y*a.z-z*a.y,z*a.x-x*a.z,x*a.y-y*a.x);}
            public Vect Unit(){return this*(1/Math.Sqrt(x*x+y*y+z*z+1e-14));}
            public Vect Rot(double cx,double sx,double cy,double sy,double cz,double sz){
                double a=y*cx-z*sx,b=z*cx+y*sx,c=x*cy+b*sy;
                return new Vect(c*cz-a*sz,c*sz+a*cz,b*cy-x*sy);
            }
        }
        struct Sommet{public float x,y,z,u,v;}
        static double G(double a){return Math.Exp(-a*a);}
        static double Doux(double a){a=Math.Max(0,Math.Min(1,a));return a*a*(3-2*a);}
        static int Lim(double a){return (int)Math.Max(0,Math.Min(255,a));}
        public Horizon(){
            for(int j=0;j<V;j++){cv[j]=Math.Cos(2*Math.PI*j/V);sv[j]=Math.Sin(2*Math.PI*j/V);}
            for(int i=0;i<L*L;i++){
                double x=(i%L-191.5)/191.5,y=(i/L-191.5)/191.5,z=Math.Sqrt(Math.Max(0,1-x*x-y*y));
                double a=2*x*z,b=2*y*z,c=2*z*z-1;
                double e=b+.21*a-.14*c;
                double l=11+4*c+7*a;
                l+=138*Doux((-e-.04)*1.25)*(.8+.2*c)+85*G((e+.42)/.24);
                l+=105*G((e+.15)/.045)+93*G((e+.077)/.012);
                l+=155*Doux((e-.15)*9)*G((e-.19)/.36)*(.52+.48*a);
                l+=96*G((e-.74)/.17)+34*G((e-.53)/.022);
                l*=1-.88*Doux((a-.035)*4)*Doux((-c+.7)*5)*Doux((c+.46)*9);
                l+=190*G((a+.77+.12*b)/.085)*Doux((c+.09)*6);
                l+=140*G((a-.82-.11*b)/.05)*Doux((c+.28)*7);
                l+=170*G((a-.28)/.16)*Doux((-b-.44)*16);
                l+=95*G((b-.14+Math.Abs(a)*.34)/.026)*Doux((-c-.1)*6);
                l+=38*G((e-.22)/.2)*(.5+.5*c);
                l+=70*G((z-.11)/.064)+32*Math.Pow(1-z,3);
                double bleu=6+14*G((l-113)/65);
                studio[i]=unchecked((int)0xff000000)|(Lim(l*.985)<<16)|(Lim(l+bleu*.38)<<8)|Lim(l+bleu);
            }
        }
        static Vect Centre(double u,double t){
            double angle=2*u-.37+.09*Math.Sin(t*.32);
            double rayon=1.48+.55*Math.Cos(3*u+t*.17)+.11*Math.Sin(5*u-t*.38);
            return new Vect(rayon*Math.Cos(angle),rayon*Math.Sin(angle),.69*Math.Sin(3*u+t*.17)+.13*Math.Sin(u-t*.34));
        }
        void Modele(double t){
            double rx=.30+.18*Math.Sin(t*.47),ry=-.39+.14*Math.Cos(t*.31),rz=.3+.10*Math.Sin(t*.21);
            double cx=Math.Cos(rx),sx=Math.Sin(rx),cy=Math.Cos(ry),sy=Math.Sin(ry),cz=Math.Cos(rz),sz=Math.Sin(rz);
            for(int i=0;i<U;i++){
                double u=2*Math.PI*i/U;
                Vect centre=Centre(u,t);
                Vect tangent=(Centre(u+.001,t)-Centre(u-.001,t)).Unit();
                Vect a=tangent.Croix(new Vect(0,0,1)).Unit(), b=tangent.Croix(a);
                double ep=.58+.11*Math.Cos(u*3+.68*t)+.06*Math.Cos(6*u-.38*t),phi=3*u+.38*t;
                double cs=Math.Cos(phi),sn=Math.Sin(phi);
                for(int j=0;j<V;j++){
                    double k=cv[j],l=sv[j],k2=k*k-l*l,l2=2*l*k;
                    double ond=1+.14*(k2*cs-l2*sn)+.062*((k2*k-l2*l)*sn+(l2*k+k2*l)*cs);
                    var pos=centre+(a*k+b*l)*(ep*ond);
                    points[i*V+j]=pos.Rot(cx,sx,cy,sy,cz,sz);
                }
            }
            float minX=1000,maxX=-1000,minY=1000,maxY=-1000;
            for(int i=0;i<U;i++){
                int m=i*V,apres=(i+1)%U*V,avant=(i+U-1)%U*V;
                for(int j=0;j<V;j++){
                    int p=m+j;
                    Vect n=(points[apres+j]-points[avant+j]).Croix(points[m+(j+1)%V]-points[m+(j+V-1)%V]).Unit();
                    Vect q=points[p];double k=1/(1-q.z*.048);
                    float x=(float)(q.x*k),y=(float)(q.y*k);
                    minX=Math.Min(minX,x);maxX=Math.Max(maxX,x);minY=Math.Min(minY,y);maxY=Math.Max(maxY,y);
                    s[p]=new Sommet{x=x,y=y,z=(float)q.z+4,u=(float)(191.5+190*n.x),v=(float)(191.5+190*n.y)};
                }
            }
            float xm=(minX+maxX)*.5f,ym=(minY+maxY)*.5f;
            float ax=454/(maxX-minX),ay=324/(maxY-minY);
            for(int i=0;i<s.Length;i++){
                s[i].x=(s[i].x-xm)*ax+W*.5f;s[i].y=(s[i].y-ym)*ay+H*.5f;
            }
        }
        void Facette(Sommet a,Sommet b,Sommet c){
            float bx=b.x-a.x,by=b.y-a.y,cx=c.x-a.x,cy=c.y-a.y;
            float d=bx*cy-cx*by;
            if(d<=.0001f)return;
            int x0=(int)Math.Min(a.x,Math.Min(b.x,c.x)),x1=(int)Math.Max(a.x,Math.Max(b.x,c.x));
            int y0=(int)Math.Min(a.y,Math.Min(b.y,c.y)),y1=(int)Math.Max(a.y,Math.Max(b.y,c.y));
            float dx=cy/d,ex=-by/d,dy=-cx/d,ey=bx/d;
            for(int y=y0;y<=y1;y++){
                float u=dx*(x0-a.x)+dy*(y-a.y),v=ex*(x0-a.x)+ey*(y-a.y);
                int p=y*W+x0;
                for(int x=x0;x<=x1;x++,u+=dx,v+=ex,p++){
                    if(u<-.0002f||v<-.0002f||u+v>1.0002f)continue;
                    float z=a.z+(b.z-a.z)*u+(c.z-a.z)*v;
                    if(z<=zbuf[p])continue;
                    zbuf[p]=z;
                    int l=(int)(a.u+(b.u-a.u)*u+(c.u-a.u)*v);
                    int k=(int)(a.v+(b.v-a.v)*u+(c.v-a.v)*v);
                    int col=studio[k*L+l];
                    if(z<4.2f){
                        int e=(int)(256-(4.2f-z)*84);
                        col=unchecked((int)0xff000000)|((((col&0xff00ff)*e)>>8)&0xff00ff)|((((col&0xff00)*e)>>8)&0xff00);
                    }
                    pixels[p]=col;
                }
            }
        }
        void Dessiner(double t){
            Modele(t);
            Array.Clear(pixels,0,pixels.Length);Array.Clear(zbuf,0,zbuf.Length);
            for(int i=0;i<U;i++)for(int j=0;j<V;j++){
                int p=i*V,q=(i+1)%U*V,k=(j+1)%V;
                Facette(s[p+j],s[q+j],s[p+k]);Facette(s[q+j],s[q+k],s[p+k]);
            }
            var b=image.LockBits(new Rectangle(0,0,W,H),ImageLockMode.WriteOnly,PixelFormat.Format32bppPArgb);
            try{Marshal.Copy(pixels,0,b.Scan0,pixels.Length);}finally{image.UnlockBits(b);}
        }
        Bitmap decorFenetre,sceneFenetre;
        int decorL,decorH,sceneL,sceneH;
        bool sceneAJour;
        void Decor(){
            if(decor!=null)return;
            decor=new Bitmap(765,680,PixelFormat.Format32bppPArgb);
            using(var cg=Graphics.FromImage(decor)){
                cg.TranslateTransform(-315,0);
                using(var path=new GraphicsPath()){
                    path.AddEllipse(331,-117,830,733);
                    using(var halo=new PathGradientBrush(path)){
                        halo.CenterColor=Color.FromArgb(95,83,89,101);halo.SurroundColors=new[]{Color.FromArgb(0,20,20,24)};
                        cg.FillPath(halo,path);
                    }
                }
                using(var b=new SolidBrush(Color.FromArgb(28,255,255,255)))
                    for(int x=543;x<1043;x+=18)for(int y=95;y<417;y+=18)cg.FillRectangle(b,x,y,1,1);
            }
        }
        internal void Peindre(Graphics g,double t,bool anime){
            if(derniere<0||(anime&&Math.Abs(t-derniere)>=.11)){Dessiner(t);derniere=t;}
            Decor();
            g.DrawImage(decor,315,0,765,680);
            var old=g.InterpolationMode;
            g.InterpolationMode=InterpolationMode.HighQualityBilinear;
            g.DrawImage(image,592,104,412,296);g.InterpolationMode=old;
        }
        // Rendu direct à la taille de la fenêtre : décor fixe et tube sont mis à
        // l’échelle une seule fois, puis recopiés sans mélange alpha.
        internal void PeindreFenetre(Graphics c,int w,int h,double t,bool anime){
            bool maj=derniere<0||(anime&&Math.Abs(t-derniere)>=.11);
            if(maj){Dessiner(t);derniere=t;}
            float z=Math.Max(w/485f,h/324f);
            if(decorFenetre==null||decorL!=w||decorH!=h){
                Decor();
                if(decorFenetre!=null)decorFenetre.Dispose();
                decorFenetre=new Bitmap(w,h,PixelFormat.Format32bppPArgb);
                using(var dg=Graphics.FromImage(decorFenetre)){
                    dg.InterpolationMode=InterpolationMode.HighQualityBilinear;
                    dg.TranslateTransform(w*.5f,h*.5f);dg.ScaleTransform(z,z);dg.TranslateTransform(-800,-254);
                    dg.DrawImage(decor,315,0,765,680);
                }
                decorL=w;decorH=h;sceneAJour=false;
            }
            if(sceneFenetre==null||sceneL!=w||sceneH!=h){
                if(sceneFenetre!=null)sceneFenetre.Dispose();
                sceneFenetre=new Bitmap(w,h,PixelFormat.Format32bppPArgb);
                sceneL=w;sceneH=h;sceneAJour=false;
            }
            // Scène opaque complète (décor + tube), recomposée seulement quand le
            // tube change ; les images intermédiaires la copient telle quelle.
            if(maj||!sceneAJour){
                using(var sg=Graphics.FromImage(sceneFenetre)){
                    // Fond opaque d’abord (#0a0a0c) : le décor et le tube ont de l’alpha.
                    sg.Clear(Color.FromArgb(255,10,10,12));
                    sg.DrawImageUnscaled(decorFenetre,0,0);
                    sg.InterpolationMode=InterpolationMode.HighQualityBilinear;
                    sg.DrawImage(image,w*.5f+z*(592-800),h*.5f+z*(104-254),412*z,296*z);
                }
                sceneAJour=true;
            }
            var mode=c.CompositingMode;
            c.CompositingMode=CompositingMode.SourceCopy;
            c.DrawImageUnscaled(sceneFenetre,0,0);
            c.CompositingMode=mode;
        }
        public void Dispose(){image.Dispose();if(decor!=null)decor.Dispose();if(decorFenetre!=null)decorFenetre.Dispose();if(sceneFenetre!=null)sceneFenetre.Dispose();}
    }
}