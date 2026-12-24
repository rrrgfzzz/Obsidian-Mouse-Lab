using System;
using System.Drawing;
using System.Drawing.Text;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Collections.Generic;
namespace TestSouris
{
    internal sealed partial class Appli
    {
        static Color Col(int rgb){return Color.FromArgb(unchecked((int)0xff000000)|rgb);}
        static readonly Color blanc=Col(0xf7f7f8),gris=Col(0xb0b2bb),argent=Col(0xf3f3f5),menthe=Col(0x7be6be),fond=Col(0x0a0a0c),violet=Col(0xc8ccdc);
        static readonly Color[] accents={argent,argent,violet,menthe,Col(0xd5d9de),Col(0xecf0fa)};
        Graphics g;
        readonly Dictionary<int,Font> polices=new Dictionary<int,Font>();
        readonly StringFormat[] formats=new StringFormat[6];
        Font Police(int style,float taille){
            int k=style*10000+(int)(taille*100);
            Font f;
            if(!polices.TryGetValue(k,out f)){
                f=new Font(style==1?"Segoe UI Semibold":"Segoe UI",taille,style==2?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel);
                polices.Add(k,f);
            }
            return f;
        }
        void FermerCaches(){
            foreach(var p in polices.Values)p.Dispose();polices.Clear();
            foreach(var a in formats)if(a!=null)a.Dispose();
            foreach(var b in fondsFixes)if(b!=null)b.Dispose();
        }
        void Texte(string texte,float x,float y,float taille,Color c,int style=0,int align=0,float max=0){
            if(page==Menu&&c==gris)c=Col(0xdfe2e9);
            var f=Police(style,taille);
            int k=align+(max==0?0:3);
            var a=formats[k];
            if(a==null){
                formats[k]=a=new StringFormat(StringFormat.GenericTypographic);
                a.Alignment=(StringAlignment)align;a.LineAlignment=StringAlignment.Center;a.FormatFlags|=StringFormatFlags.NoWrap;
                if(max!=0)a.Trimming=StringTrimming.EllipsisCharacter;
            }
            using(var b=new SolidBrush(c)){
                if(max==0)g.DrawString(texte,f,b,x,y,a);else{
                    g.DrawString(texte,f,b,new RectangleF(x,y-taille,max,2*taille),a);
                }
            }
        }
        void Trait(float x,float y,float x2,float y2,Color col,float e=1){
            using(var p=new Pen(col,e)){p.StartCap=p.EndCap=LineCap.Round;g.DrawLine(p,x,y,x2,y2);}
        }
        static GraphicsPath Forme(float x,float y,float w,float h,float r){
            var a=new GraphicsPath();float d=r*2;
            a.AddArc(x,y,d,d,180,90);a.AddArc(x+w-d,y,d,d,270,90);a.AddArc(x+w-d,y+h-d,d,d,0,90);a.AddArc(x,y+h-d,d,d,90,90);a.CloseFigure();return a;
        }
        void Bloc(float x,float y,float w,float h,Color c,float r=14,bool ligne=false){
            using(var a=Forme(x,y,w,h,r))using(var b=new SolidBrush(c)){
                g.FillPath(b,a);if(ligne)using(var p=new Pen(bord))g.DrawPath(p,a);
            }
        }
        void Rond(float x,float y,float r,Color c,float contour=0){
            if(contour==0){using(var b=new SolidBrush(c))g.FillEllipse(b,x-r,y-r,2*r,2*r);}
            else using(var p=new Pen(c,contour))g.DrawEllipse(p,x-r,y-r,2*r,2*r);
        }
        bool ZoneClic(int id,float x,float y,float w,float h){
            zones.Add(new Zone{rect=new RectangleF(x<0?x-origineX/zoom:x,y,w,h),id=id});
            return survol==id||clavier==zones.Count-1;
        }
        void Bouton(int id,string t,float x,float y,float w,bool fort=false,float h=46){
            bool hot=ZoneClic(id,x,y,w,h);
            float e=Effet(id);bool bas=presse==id&&hot;
            y+=bas?1.5f:-e;
            Color surface=fort?Mix(accent,blanc,.14f*e):Mix(panneau,Ambiance,.085f+.09f*e);
            if(bas)surface=Mix(surface,fond,.15f);
            Bloc(x,y,w,h,surface,12);
            using(var path=Forme(x,y,w,h,12))using(var p=new Pen(Color.FromArgb(hot?121:32,fort?blanc:Ambiance)))g.DrawPath(p,path);
            Texte(t,x+w/2,y+h/2-1,16,fort?Encre:blanc,1,1);
        }

        static readonly Bitmap etoile=ChargerEtoile();
        static Bitmap ChargerEtoile(){
            using(var flux=typeof(Appli).Assembly.GetManifestResourceStream("Etoile.png"))
            using(var image=new Bitmap(flux))return new Bitmap(image);
        }
        internal static void Marque(Graphics gr,float x,float y,float taille){
            var st=gr.Save();
            gr.InterpolationMode=InterpolationMode.HighQualityBicubic;
            gr.PixelOffsetMode=PixelOffsetMode.HighQuality;
            gr.DrawImage(etoile,new RectangleF(x,y,taille,taille));
            gr.Restore(st);
        }
        void Picto(int id,float x,float y,Color c){
            var s=g.Save();g.TranslateTransform(x,y);
            using(var p=new Pen(c,2)){
                p.LineJoin=LineJoin.Round;p.StartCap=p.EndCap=LineCap.Round;
                if(id==2){
                    g.RotateTransform(-35);g.DrawRectangle(p,-14,-7,28,14);
                    for(int i=-10;i<14;i+=5)g.DrawLine(p,i,-6,i,i%10==0?0:-3);
                }else if(id==3){
                    g.DrawPolygon(p,new[]{new Point(-7,-8),new Point(12,1),new Point(5,4),new Point(9,12),new Point(5,14),new Point(0,6),new Point(-5,12)});
                    for(int i=0;i<4;i++){g.DrawLine(p,-12,-8,-16,-8);g.RotateTransform(45);}
                }else if(id==4){
                    g.DrawPolygon(p,new[]{new Point(3,-15),new Point(-11,2),new Point(-2,2),new Point(-4,15),new Point(11,-3),new Point(2,-3)});
                }else{
                    Rond(0,0,11,c,2);Rond(0,0,3,c);for(int i=0;i<4;i++){g.DrawLine(p,8,0,15,0);g.RotateTransform(90);}
                }
            }g.Restore(s);
        }

        void SourisIcone(float x,float y,float k,Color c){
            using(var forme=Forme(x-8*k,y-11*k,16*k,22*k,8*k))
            using(var p=new Pen(c,1.6f*k))g.DrawPath(p,forme);
            Trait(x,y-6*k,x,y-2*k,c,1.9f*k);
        }
        void Navigation(){
            using(var b=new SolidBrush(Color.FromArgb(page==Menu?122:255,Mix(fond,Ambiance,.034f))))g.FillRectangle(b,-Rail,-origineY/zoom-1,Rail,682+2*origineY/zoom);
            Trait(0,-origineY/zoom,0,680+origineY/zoom,Col(0x292a2e));Marque(g,-70,24,44);
            int[] ids={Menu,Lab,Avances,Pc,Histo,Perso};
            for(int i=0;i<ids.Length;i++){
                int id=ids[i],y=82+i*77;
                bool on=page==id||(id==0&&page<6)||(id==Avances&&page>=20&&page<=23)||(id==Pc&&page==Ressources);
                bool hot=!actif&&ZoneClic(id,-88,y,80,74);
                if(on||hot)Bloc(-87,y,78,74,Mix(fond,Ambiance,on?.16f:.09f),13,true);
                if(on){float trait=PositionRail(y);Trait(-95,trait+23,-95,trait+51,Ton,3);}
                Color c=on?Ton:hot?blanc:gris;
                if(id==0)SourisIcone(-48,y+25,1,c);
                else if(id==Lab){
                    using(var contour=Forme(-60,y+15,24,21,5))using(var stylo=new Pen(c,1.7f))g.DrawPath(stylo,contour);
                    Trait(-56,y+26,-53,y+26,c,1.6f);Trait(-53,y+26,-50,y+20,c,1.6f);
                    Trait(-50,y+20,-46,y+31,c,1.6f);Trait(-46,y+31,-43,y+26,c,1.6f);
                    Trait(-43,y+26,-40,y+26,c,1.6f);
                }
                else if(id==Avances)Symbole(Comparatif,-48,y+26,c);
                else if(id==Perso){
                    for(int j=0;j<3;j++){int z=y+17+j*8;Trait(-58,z,-38,z,c,1.5f);Rond(j==1?-43:-53,z,3,c);}
                }
                else if(id==Pc){
                    using(var path=Forme(-59,y+16,22,15,3))using(var p=new Pen(c,1.7f))g.DrawPath(p,path);
                    Trait(-48,y+31,-48,y+35,c,1.6f);Trait(-54,y+35,-42,y+35,c,1.6f);
                }else{
                    Rond(-48,y+25,10,c,1.7f);Trait(-48,y+20,-48,y+25,c,1.6f);Trait(-48,y+25,-43,y+28,c,1.6f);
                }
                Texte(noms[id],-48,y+53,13,c,1,1);
            }
            if(!actif){
                bool hot=ZoneClic(79,-87,551,78,59);
                Color c=hot?Ton:gris;
                for(int i=0;i<4;i++){var et=g.Save();g.TranslateTransform(-48,572);g.RotateTransform(i*90);
                    Trait(-10,-8,-4,-8,c,1.6f);Trait(-10,-8,-10,-3,c,1.6f);g.Restore(et);}
                Texte(plein?"Quitter F11":"F11",-48,598,12,c,1,1);
            }
        }
        void Entete(){
            var railEtat=g.Save();
            g.ResetClip();g.TranslateTransform(-origineX/zoom,0);Navigation();g.Restore(railEtat);
            if(!actif){
                Texte("OBSIDIAN",47,43,22,blanc,2);
                Trait(179,32,179,56,bord);
                Texte("Souris & performances",198,43,15,gris,1);
            }else{
                Texte("OBSIDIAN",47,43,22,blanc,2);
                Bouton(10,"Annuler   ·   Échap",849,21,183,false,42);
            }
            if(page==Menu&&!plein&&(ClientSize.Width>930||ClientSize.Height>550))Bouton(89,"Réduire le menu",851,22,181,false,40);
            else if(page==Menu){
                bool hot=ZoneClic(8,876,17,159,50);
                Texte("Fond animé",973,42,15,hot?blanc:gris,1,2);
                Bloc(986,31,46,24,anime?accent:bord,12);Rond(anime?1020:998,43,8,anime?Encre:blanc);
            }else if(!actif)Bouton(Menu,"Retour aux tests",859,22,173,false,40);
            Modele actuel=Affiche;
            IntPtr h=page==Lab?CibleLab:actif&&testSource!=IntPtr.Zero?testSource:active;
            bool lu=fini?(resultats.Count>0&&resultats[0].souris!=null):cache.ContainsKey(h);
            string nom=actuel.Nom;
            if(!fini&&surnoms.ContainsKey(h))nom=surnoms[h];
            bool clic=!actif&&!fini&&ZoneClic(page==Lab?300:16,445,21,386,44);
            Bloc(445,21,386,44,clic?bord:Color.FromArgb(page==Menu?190:255,panneau),12,true);
            SourisIcone(469,43,.78f,blanc);
            Texte(nom,490,42,15,blanc,1,0,281);
            Rond(785,43,4,lu?menthe:gris);
            if(!actif&&!fini){Trait(803,41,808,46,gris,1.5f);Trait(808,46,813,41,gris,1.5f);}
        }
        void Fiche(){
            zones.Clear();
            using(var voile=new SolidBrush(Color.FromArgb(156,0,0,0)))g.FillRectangle(voile,0,0,1080,H);
            Bloc(252,155,576,363,Col(0x191a1e),21,true);
            Texte("Souris active",285,194,24,blanc,2);
            Texte("Fermer    ×",791,193,15,gris,1,2);
            if(selection==IntPtr.Zero&&active!=IntPtr.Zero)selection=active;
            Modele a;
            bool ok=cache.TryGetValue(selection,out a);
            Texte(ok?a.Nom:"Bouge la souris à identifier",285,258,23,blanc,1,0,504);
            Texte(ok?a.Origine:"La souris utilisée sera reconnue au premier mouvement.",285,296,16,gris);
            Texte(ok&&a.Code!=""?"VID / PID      "+a.Code:"",285,329,15,gris);
            Trait(285,362,794,362,bord);
            Texte(ok&&surnoms.ContainsKey(selection)?"Surnom   ·   "+surnoms[selection]:"Certains récepteurs indiquent uniquement leur propre nom.",285,394,16,blanc,0,0,506);
            if(ok)Bouton(17,"Modifier le surnom",285,440,208,true);
            Texte("Valable pour la session",792,462,14,gris,0,2);
        }
        void Choix(bool dpi,float x,float y){
            var options=dpi?distances:paliers;
            Bloc(x,y,292,46,panneau,12,true);
            for(int i=0;i<4;i++){
                float xx=x+4+71*i;
                bool hot=ZoneClic((dpi?40:30)+i,xx,y+4,71,38),sel=(dpi?cm:choix)==i;
                if(sel||hot)Bloc(xx,y+4,71,38,sel?accent:bord,9);
                Texte(dpi?options[i]+" cm":options[i]/1000+"K",xx+35.5f,y+22,16,sel?Encre:blanc,1,1);
            }
        }

        void Accueil(){
            CommandesDecor();
            Texte("Fréquence",47,145,42,blanc,2);
            Bloc(289,130,124,32,Color.FromArgb(172,panneau),10);
            Texte("RAW INPUT",351,145,14,Ton,2,1);
            Texte("Cible",50,210,16,gris,1);
            Texte("Durée",365,210,16,gris,1);
            Choix(false,49,232);
            Bloc(364,232,162,46,panneau,12,true);
            for(int j=0;j<2;j++){
                int x=368+j*77;
                bool hot=ZoneClic(81+j,x,236,77,38),sel=dureeHz==(j==0?5:15);
                if(sel||hot)Bloc(x,236,77,38,sel?accent:bord,9);
                Texte(j==0?"5 s":"15 s",x+38,254,16,sel?Encre:blanc,1,1);
            }
            Bouton(9,"Lancer le test   →",49,303,206,true,48);
            Texte(Num(paliers[choix])+" Hz   ·   "+dureeHz+" s",280,327,17,gris,1);
            Texte("Autres tests",49,402,21,blanc,1);
            for(int i=0;i<4;i++){
                int id=i+2,x=48+250*i;
                bool hot=ZoneClic(id,x,436,234,100);
                float e=Effet(id);int y=presse==id?437:436-(int)(e*4);
                using(var forme=Forme(x,y,234,100,16))
                using(var verre=new LinearGradientBrush(new Point(x,y),new Point(x+234,y+100),Color.FromArgb(194,Mix(panneau,Ambiance,.055f+.09f*e)),Color.FromArgb(173,Mix(fond,panneau,.7f))))
                using(var p=new Pen(Mix(bord,Ambiance,.1f+.62f*e),1.2f)){
                    g.FillPath(verre,forme);g.DrawPath(p,forme);
                }
                Bloc(x+14,y+29,42,42,Color.FromArgb(29+(int)(32*e),Ton),13);Picto(id,x+35,y+50,Ton);
                Texte(noms[id],x+68,y+36,18,hot?Ton:blanc,1);
                Texte(labels[id],x+68,y+62,14,gris,0,0,162);
            }
            Trait(48,571,1032,571,Color.FromArgb(52,blanc));
            if(resultats.Count==0)Texte("Entrée pour lancer le test",50,613,16,gris);
            else Texte("Dernier résultat     "+resultats[0].titre+"   ·   "+resultats[0].score,50,613,16,blanc,1,0,635);
            bool go=ZoneClic(Avances,739,587,296,52);
            Texte("Tests avancés   →",1030,613,17,go?blanc:Ton,1,2);
        }
        void MesStats(string a,string b,string c,string v1,string v2,string v3){
            string[] tt={a,b,c},val={v1,v2,v3};
            for(int i=0;i<3;i++){
                int x=76+i*321;
                Texte(tt[i],x,228,15,gris,1);
                Texte(val[i],x,268,33,i==0?accents[page]:blanc,1);
            }
        }
        IntPtr sourceVue;
        int trancheVue=-1;
        int TrancheSous(float x,float y){
            return page==Hz&&fini&&m!=null&&x>=140&&x<997&&y>=368&&y<=510?
                Math.Min(m.N-1,(int)((x-140)*m.N/857)):-1;
        }
        Rectangle CadreTest(){
            return Rectangle.Ceiling(new RectangleF(origineX+(Rail+40)*zoom,origineY+91*zoom,1002*zoom,469*zoom));
        }
        void Courbe(){
            sourceVue=testSource;
            int n=m.TranchesFinies(maintenant),haut=m.Cible*5/4;
            int total=0;
            for(int i=0;i<n;i++){total+=m.Tranches[i];while(m.Tranches[i]*10>haut)haut*=2;}
            Color teinte=accent.ToArgb()==argent.ToArgb()?menthe:Ton;
            Texte("Fréquence",47,122,34,blanc,2);
            Bloc(252,107,117,32,Color.FromArgb(34,teinte),12);
            Texte(fini?"TERMINÉ":n>0?"EN DIRECT":"DÉPART",310,122,13,teinte,2,1);
            Texte("Cible   "+Num(m.Cible)+" Hz     /     "+m.Duree+" s",1030,123,17,blanc,1,2);
            Texte(fini?"Stabilité à ±5 %     "+m.Stabilite+" / 100       ·       Tranches sans mouvement    "+m.Pauses()+" / "+m.N:
                "Fais de grands cercles rapides et réguliers jusqu’à la fin du test.",49,166,16,gris);
            double temps=m.Demarree?Math.Min(m.Duree,Math.Max(0,S(maintenant-m.Debut))):0;
            if(!fini)Texte(Num(temps,1)+"  /  "+m.Duree+" s",1030,166,16,teinte,1,2);
            Bloc(48,191,984,4,bord,2);
            if(temps>.08)Bloc(48,191,Math.Max(4,(float)(984*temps/m.Duree)),4,teinte,2);
            string[] titres={fini?"Moyenne":"En direct · ≤ 0,5 s",fini?"Médiane · 100 ms":"Moyenne", "Meilleure seconde","Rapports reçus"};
            string[] chiffres={n==0?"—":Num(fini?m.Moyenne:m.Direct(n),fini?2:0)+" Hz",n==0?"—":Num(fini?m.Mediane(n):total*10.0/n,fini?0:1)+" Hz",n>=10?Num(m.Meilleure(n))+" Hz":"—",Num(m.Total)};
            for(int i=0;i<4;i++){
                int x=48+250*i;
                Bloc(x,211,234,93,i==0?Color.FromArgb(25,teinte):panneau,15,true);
                Texte(titres[i],x+18,236,15,i==0?teinte:gris,1);
                Texte(chiffres[i],x+18,272,28,i==0?teinte:blanc,2);
            }
            Bloc(48,320,984,232,panneau,16,true);
            Texte("Rapports par seconde",71,346,16,blanc,1);
            int lecture=fini&&trancheVue>=0&&trancheVue<m.N?trancheVue:-1;
            if(lecture>=0){
                int valeur=m.Tranches[lecture];
                Texte(Num(lecture*.1,1)+" – "+Num((lecture+1)*.1,1)+" s     /     "+valeur+" rapports     /     "+Num(valeur*10)+" Hz",1006,346,15,teinte,1,2);
            }else Texte(fini?"Survole la courbe pour lire chaque tranche de 100 ms":"Fenêtres de 100 ms",1006,346,14,gris,0,2);
            for(int i=0;i<=5;i++){
                int y=505-i*26,v=i*haut/5;
                Texte(Num(v),125,y,13,v==m.Cible?blanc:gris,0,2);
                Trait(140,y,997,y,bord);
                int x=140+857*i/5;Texte((m.Duree*i/5)+" s",x,528,13,gris,0,1);
            }
            using(var p=new Pen(argent,1.2f)){p.DashPattern=new float[]{4,5};float y=505-130f*m.Cible/haut;g.DrawLine(p,140,y,997,y);}
            if(n==0){Bloc(376,419,389,60,Col(0x101115),14,true);Texte(maintenant<m.Pret?"Départ dans "+Math.Ceiling(S(m.Pret-maintenant))+" s":"Bouge ta souris",571,448,24,teinte,1,1);return;}
            var pts=new PointF[2*n];
            for(int i=0;i<n;i++){
                float y=505-1300f*m.Tranches[i]/haut;
                pts[2*i]=new PointF(140+i*857f/m.N,y);pts[2*i+1]=new PointF(140+(i+1)*857f/m.N,y);
            }
            PointF fin=pts[pts.Length-1];
            using(var p=new Pen(teinte,2.1f))using(var a=new GraphicsPath())
            using(var b=new LinearGradientBrush(new Point(0,373),new Point(0,507),Color.FromArgb(86,teinte),Color.FromArgb(0,teinte))){
                a.AddLines(pts);a.AddLine(fin.X,505,140,505);a.CloseFigure();g.FillPath(b,a);g.DrawLines(p,pts);
            }
            Rond(fin.X,fin.Y,4,teinte);
            if(lecture>=0){
                float x=140+(lecture+.5f)*857/m.N,y=pts[2*lecture].Y;
                Trait(x,370,x,505,blanc,1.3f);Rond(x,y,6,blanc);Rond(x,y,3,fond);
            }
        }
        void Test(){
            string[] instructions={"","Fais de grands cercles rapides pendant le test.","Aligne ta souris sur une règle. Démarre avec Espace et avance en ligne droite, à l’horizontale.",
                "Clique le plus de fois possible dans la zone pendant 5 secondes.","Clique dès que la zone passe au vert. Répète le test cinq fois.","Touche les 15 cibles avec le moins d’erreurs possible."};
            if(page==Hz&&(actif||fini))Courbe();else{
            Texte(noms[page],47,122,36,blanc,2);
            Texte(fini&&page==Hz?"Le score indique la part des intervalles de 100 ms à ±5 % de la fréquence cible.":instructions[page],49,168,17,gris);
            if(page==Hz)Texte((fini?"Stabilité   "+m.Stabilite+" / 100      ·      ":"")+"Cible    "+Num(m==null?paliers[choix]:m.Cible)+" Hz",1030,124,18,Ton,1,2);
            Color zone=panneau;
            if(actif&&page==Reaction)zone=signal||peindreSignal?menthe:Col(0x693449);
            Bloc(48,202,984,348,zone,20,true);
            if(!actif&&!fini){
                Picto(page,540,277,accents[page]);
                Texte(page==Dpi?"Distance à parcourir sur le tapis":page==Hz?"Fréquence de référence":"Prêt à commencer ?",540,331,23,blanc,1,1);
                if(page==Dpi||page==Hz)Choix(page==Dpi,394,372);
                else Texte(page==Cps?"Le premier clic lance le chrono.":page==Reaction?"Les départs anticipés sont comptés à part.":"Le chrono démarre à l’apparition de la première cible.",540,384,17,gris,0,1);
                Bouton(9,"Démarrer",441,452,198,true);
            }
            else if(fini){
                Texte(page==Reaction?"Temps moyen sur 5 essais":page==Dpi?"Résolution estimée":"Résultat",540,291,20,gris,1,1);
                Texte(resultats[0].score,540,363,56,accents[page],2,1);
                Texte(resultats[0].detail,540,436,19,blanc,1,1);
                if(page==Reaction){
                    string v="";foreach(var a in reactions)v+=Num(a)+" ms     ";
                    Texte(v.Trim(),540,488,16,gris,0,1);
                }
            }else if(page==Dpi){
                Texte("Distance choisie   ·   "+distances[cm]+" cm",540,274,21,gris,1,1);
                Texte(Num(Math.Abs(m.Dx)*2.54/distances[cm])+" DPI",540,355,51,violet,2,1);
                Texte("Une fois la distance parcourue, arrête la souris et appuie sur Espace.",540,425,18,blanc,1,1);
                Texte("Le mouvement horizontal net sert au calcul.",540,471,15,gris,0,1);
            }else if(page==Cps){
                Texte(depart==0?"Clique ici pour lancer le chrono":nb+(nb>1?" clics":" clic"),540,352,38,menthe,2,1);
                Texte(depart==0?"Clic gauche   ·   5 s":"Encore "+Num(Math.Max(0,5-S(maintenant-depart)),1)+" s",540,417,20,blanc,1,1);
            }else if(page==Reaction){
                bool ok=signal||peindreSignal;
                Texte(ok?"Clique !":remarque!=""?remarque:"Attends le vert…",540,355,39,ok?fond:blanc,2,1);
                Texte("Essai "+(nb+1)+" sur 5",540,424,19,ok?fond:blanc,1,1);
            }else if(page==Visee){
                Rond(cible.X,cible.Y,22,accents[page]);Rond(cible.X,cible.Y,14,fond,2);Rond(cible.X,cible.Y,5,fond);
                Texte(nb+" / 15    ·    "+erreurs+(erreurs>1?" erreurs":" erreur"),1030,121,18,accents[page],1,2);
            }
            }
            string exp="";
            if(fini){
                exp=resultats[0].detail;
                if(page==Hz)exp=m.Pauses()>0?"Mouvement interrompu sur "+m.Pauses()+" tranches de 100 ms.":m.Autres>0?"Les mouvements des autres souris sont exclus.":Num(100*m.Moyenne/m.Cible,1)+" % de la cible   ·   Aucun intervalle vide de 100 ms.";
                if(page!=Hz)exp="Résultat ajouté à l’historique de la session.";
                if(page==Hz)Bouton(Comparatif,"Comparer",527,584,148);Bouton(11,"Copier",690,584,144);Bouton(9,"Recommencer",849,584,183,true);
            }else if(!actif)exp="Entrée pour démarrer   ·   Échap pour revenir au menu";
            else exp=page==Dpi?"Espace pour terminer sans déplacer la souris.":"Échap pour annuler le test";
            if(remarque!=""&&!(actif&&page==Reaction))exp=remarque;
            Texte(exp,49,606,16,gris,1,0,fini&&page==Hz?465:620);
        }
        void MonPC(){
            Etat s=pc.Actuel;
            Texte("Mon PC",47,120,36,blanc,2);
            Texte(s.Heure==DateTime.MinValue?"Lecture des composants…":"Dernier relevé   "+s.Heure.ToString("HH:mm:ss"),722,123,15,menthe,1,2);
            Bouton(Ressources,"Consommation d’Obsidian",755,101,277,false,42);
            string[] tt={"Processeur","Carte graphique","Mémoire vive","Disque occupé"};
            string[] d={s.Cpu,s.Gpu+s.Vram,s.Memoire,s.Volume};double[] v={s.Ucpu,s.Ugpu,s.Ram,s.Disque};
            Color[] teintes={argent,violet,menthe,Col(0xb1b5c5)};
            for(int i=0;i<4;i++){
                int x=48+(i%2)*500,y=166+(i/2)*139;
                Bloc(x,y,484,124,panneau,16,true);
                Texte(tt[i],x+20,y+28,17,blanc,1);
                Texte(v[i]<0?"—":Num(v[i],1)+" %",x+462,y+28,23,teintes[i],2,2);
                Texte(d[i],x+20,y+62,15,gris,0,0,447);
                Bloc(x+20,y+92,444,8,bord,4);
                if(v[i]>0)Bloc(x+20,y+92,Math.Max(2,(float)v[i]*4.44f),8,teintes[i],Math.Min(4,(float)v[i]*2.22f));
            }
            Texte("Températures",48,471,22,blanc,1);
            for(int i=0;i<2;i++){
                int x=48+500*i;
                double temp=i==0?s.Tcpu:s.Tgpu;
                Bloc(x,500,484,91,panneau,16,true);
                Texte(i==0?"CPU":"GPU",x+20,527,17,blanc,2);
                Texte(temp>0?Num(temp,1)+" °C":"Indisponible",x+463,528,20,temp>0?teintes[i]:gris,1,2);
                Texte(temp>0?(i==0?s.SourceCPU:s.SourceGPU):i==0?"Aucun capteur CPU publié par WMI.":"Le pilote ne fournit pas de température.",x+20,562,14,gris,0,0,442);
            }
            Texte("Pour la température CPU, Obsidian lit les capteurs partagés par Libre Hardware Monitor ou Open Hardware Monitor.",49,623,15,gris);
            Texte("Le GPU correspond à l’écran principal. Un tiret indique une valeur indisponible.",49,650,14,gris);
        }
        void Historique(){
            Texte("Historique",47,121,36,blanc,2);
            if(resultats.Count==0){
                Texte("Aucune mesure pour le moment",540,291,26,blanc,1,1);
                Texte("Tes résultats restent disponibles jusqu’à la fermeture de l’application.",540,344,17,gris,0,1);
                Bouton(Menu,"Choisir un test",440,403,200,true);return;
            }
            Bouton(14,"Exporter en CSV",845,98,187,true);
            Texte("Les 100 derniers tests de cette session   ·   Clique sur une ligne pour copier son résultat.",49,164,16,gris);
            int i=numero*6;
            for(int j=0;j<6&&i+j<resultats.Count;j++){
                Resultat a=resultats[i+j];int y=195+j*63;
                bool hot=ZoneClic(100+i+j,48,y,984,55);
                Bloc(48,y,984,55,hot?bord:panneau,11);
                Texte(a.date.ToString("HH:mm:ss"),68,y+26,15,gris);
                Texte(a.titre,161,y+26,16,blanc,1);
                Texte(a.score,337,y+26,17,menthe,1);
                Texte(a.detail,502,y+15,14,gris,0,0,510);Texte(a.Description,502,y+36,13,gris,0,0,510);
            }
            if(numero>0)Bouton(12,"Précédent",48,591,143);
            if((numero+1)*6<resultats.Count)Bouton(13,"Suivant",894,591,138);
            Texte(remarque!=""?remarque:(numero+1)+" / "+((resultats.Count+5)/6),540,614,16,gris,1,1);
        }
        bool VuePartielle(Rectangle zone){
            if(page==Hz&&(actif||fini)&&!infos&&clavier<0&&zones.Count>0&&zone==CadreTest()){
                g.SetClip(zone,CombineMode.Intersect);
                g.TranslateTransform(origineX,origineY);g.ScaleTransform(zoom,zoom);g.TranslateTransform(Rail,0);
                using(var b=new SolidBrush(fond))g.FillRectangle(b,38,89,1008,476);
                if(fondsFixes[3]!=null)g.DrawImage(fondsFixes[3],0,0,1080,190);
                Courbe();return true;
            }
            return false;
        }
        protected override void OnPaint(PaintEventArgs e){
            base.OnPaint(e);g=e.Graphics;var ancien=g.Save();
            g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
            // Les décors contiennent des dégradés doux. Éviter le rééchantillonnage
            // GDI+ des grandes surfaces à chaque image sur les écrans agrandis.
            g.InterpolationMode=InterpolationMode.Bilinear;
            if(VuePartielle(e.ClipRectangle)){g.Restore(ancien);g=null;return;}
            g.TranslateTransform(origineX,origineY);g.ScaleTransform(zoom,zoom);g.TranslateTransform(Rail,0);zones.Clear();g.Clear(fond);
            g.SetClip(new RectangleF(-Rail,0,W,H),CombineMode.Intersect);
            if(Intro){Lancement(S(T-lancement));g.Restore(ancien);g=null;return;}
            if(page==Menu){Galerie();Trait(48,83,1032,83,Color.FromArgb(52,blanc));}
            else{
                Couche(3,0,0,1080,190,delegate{
                    using(var b=new LinearGradientBrush(new Point(0,0),new Point(0,191),Col(0x16171b),fond))
                        g.FillRectangle(b,0,0,1080,190);
                });
                Trait(48,83,1032,83,bord);
            }
            Entete();
            if(page==Menu)Accueil();else if(page==Histo)Historique();else if(page==Pc)MonPC();
            else if(page==Lab)MouseLab();else if(page==Ressources)MesRessources();
            else if(page==Avances)Laboratoire();else if(page==Perso)Style54();else if(page==Comparatif)Comparaison();else if(ModeAvance)PageAvance();else Test();
            if(infos)Fiche();
            if(clavier>=0&&clavier<zones.Count){
                var r=zones[clavier].rect;g.ResetClip();
                using(var a=Forme(r.X-2,r.Y-2,r.Width+4,r.Height+4,10))
                using(var p=new Pen(Ton,2))g.DrawPath(p,a);
            }
            g.Restore(ancien);g=null;
            if(actif&&page==Reaction&&peindreSignal){signal=true;peindreSignal=false;depart=T;}
            if(actif&&page==Visee&&depart==0)depart=T;
        }
    }
}
