using System;
using System.Drawing;
using System.Drawing.Imaging;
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
            texte=Mot(texte);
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
                g.FillPath(b,a);
                if(ligne){
                    using(var p=new Pen(bord))g.DrawPath(p,a);
                    if(w>=120&&h>=48)using(var p=new Pen(Color.FromArgb(16,255,255,255),1))g.DrawLine(p,x+r,y+1.2f,x+w-r,y+1.2f);
                }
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
            using(var ombre=new SolidBrush(Color.FromArgb(fort?40:26,0,0,0)))using(var p=Forme(x,y+3,w,h,14))g.FillPath(ombre,p);
            using(var path=Forme(x,y,w,h,14)){
                using(var b=new LinearGradientBrush(new PointF(x,y),new PointF(x,y+h),Mix(surface,blanc,fort?.09f:.04f),Mix(surface,fond,fort?.03f:.09f)))g.FillPath(b,path);
                using(var p=new Pen(Color.FromArgb(hot?121:(fort?44:32),fort?blanc:Ambiance)))g.DrawPath(p,path);
            }
            Texte(t,x+w/2,y+h/2-1,16,fort?Encre:blanc,1,1);
        }

        static readonly Bitmap etoile=ChargerEtoile();
        static Bitmap ChargerEtoile(){
            using(var flux=typeof(Appli).Assembly.GetManifestResourceStream("Etoile.png"))
            using(var image=new Bitmap(flux)){
                var reduite=new Bitmap(96,96,PixelFormat.Format32bppPArgb);
                using(var gr=Graphics.FromImage(reduite)){
                    gr.InterpolationMode=InterpolationMode.HighQualityBicubic;
                    gr.PixelOffsetMode=PixelOffsetMode.HighQuality;
                    gr.DrawImage(image,0,0,96,96);
                }
                return reduite;
            }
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
            using(var b=new SolidBrush(Color.FromArgb(page==Menu?150:255,Mix(fond,Ambiance,.038f))))g.FillRectangle(b,-Rail,-origineY/zoom-1,Rail,682+2*origineY/zoom);
            using(var b=new LinearGradientBrush(new Point(-Rail,0),new Point(0,0),Color.FromArgb(0,0,0,0),Color.FromArgb(34,0,0,0)))g.FillRectangle(b,-Rail,0,Rail,680);
            Trait(0,-origineY/zoom,0,680+origineY/zoom,Col(0x292a2e));Marque(g,-Rail+28,20,46);
            int cx=-Rail/2;
            int[] ids={Menu,Lab,BilanScore,Avances,Pc,Histo,Perso};
            for(int i=0;i<ids.Length;i++){
                int id=ids[i],y=84+i*68;
                bool on=page==id||(id==0&&page<6)||(id==Avances&&page>=20&&page<=23)||(id==Pc&&page==Ressources);
                bool hot=!actif&&ZoneClic(id,-Rail+10,y,Rail-20,60);
                if(on||hot)Bloc(-Rail+10,y,Rail-20,60,Mix(fond,Ambiance,on?.17f:.09f),15,true);
                if(on)Bloc(-Rail+5,PositionRail(y)+13,3,34,Ton,1.5f);
                Color c=on?Ton:hot?blanc:gris;
                float iy=y+23;
                if(id==BilanScore){Anneau(cx,iy,11,.78,c,2);Trait(cx,iy,cx+6,iy-6,c,2);Rond(cx,iy,2,c);}
                else if(id==0)SourisIcone(cx,iy+1,1,c);
                else if(id==Lab){
                    using(var contour=Forme(cx-12,iy-10,24,21,5))using(var stylo=new Pen(c,1.7f))g.DrawPath(stylo,contour);
                    Trait(cx-8,iy+1,cx-5,iy+1,c,1.6f);Trait(cx-5,iy+1,cx-2,iy-5,c,1.6f);
                    Trait(cx-2,iy-5,cx+2,iy+6,c,1.6f);Trait(cx+2,iy+6,cx+5,iy+1,c,1.6f);
                    Trait(cx+5,iy+1,cx+8,iy+1,c,1.6f);
                }
                else if(id==Avances)Symbole(Comparatif,cx,iy+1,c);
                else if(id==Perso){
                    for(int j=0;j<3;j++){int z=(int)iy-7+j*8;Trait(cx-10,z,cx+10,z,c,1.5f);Rond(j==1?cx+5:cx-5,z,3,c);}
                }
                else if(id==Pc){
                    using(var path=Forme(cx-11,iy-9,22,15,3))using(var p=new Pen(c,1.7f))g.DrawPath(p,path);
                    Trait(cx,iy+6,cx,iy+10,c,1.6f);Trait(cx-6,iy+10,cx+6,iy+10,c,1.6f);
                }else{
                    Rond(cx,iy,10,c,1.7f);Trait(cx,iy-5,cx,iy,c,1.6f);Trait(cx,iy,cx+5,iy+3,c,1.6f);
                }
                Texte(noms[id],cx,y+46,14,c,1,1);
            }
            if(!actif){
                Trait(-Rail+26,560,-26,560,bord);
                bool hot=ZoneClic(79,-Rail+12,566,Rail-24,48);
                Color c=hot?Ton:gris;
                if(hot)Bloc(-Rail+12,566,Rail-24,48,Mix(fond,Ambiance,.09f),13,true);
                for(int i=0;i<4;i++){var et=g.Save();g.TranslateTransform(cx,584);g.RotateTransform(i*90);
                    Trait(-10,-8,-4,-8,c,1.6f);Trait(-10,-8,-10,-3,c,1.6f);g.Restore(et);}
                Texte(plein?"Quitter F11":"F11",cx,605,12,c,1,1);
                bool confidentiel=ZoneClic(ViePrivee,-Rail+10,624,Rail-20,40);
                bool prive=page==ViePrivee;
                if(confidentiel||prive)Bloc(-Rail+10,624,Rail-20,40,Mix(fond,Ambiance,prive?.15f:.08f),13,true);
                Texte("Vie privée",cx,644,14,confidentiel||prive?Ton:gris,1,1);
            }
        }
        void Entete(){
            var railEtat=g.Save();
            g.ResetClip();g.TranslateTransform(-origineX/zoom,0);Navigation();g.Restore(railEtat);
            if(!actif){
                Texte("OBSIDIAN",47,42,23,blanc,2);
                Trait(187,30,187,56,bord);
                Texte("MOUSE LAB",205,42,14,Ton,2);
            }else{
                Texte("OBSIDIAN",47,42,23,blanc,2);
                Bouton(10,"Annuler   ·   Échap",849,21,183,false,42);
            }
            if(page==Menu&&!plein&&(ClientSize.Width>930||ClientSize.Height>550))Bouton(89,"Réduire le menu",851,22,181,false,40);
            else if(page==Menu){
                bool hot=ZoneClic(8,876,17,159,50);
                Texte("Fond animé",973,42,15,hot?blanc:gris,1,2);
                Bloc(986,31,46,24,anime?accent:bord,12);Rond(anime?1020:998,43,8,anime?Encre:blanc);
            }else if(!actif)Bouton(Menu,"Retour aux tests",859,22,173,false,40);
            Modele actuel=Affiche;
            IntPtr h=page==BilanScore?sourceScore:page==Lab?CibleLab:actif&&testSource!=IntPtr.Zero?testSource:active;
            bool lu=fini?(resultats.Count>0&&resultats[0].souris!=null):cache.ContainsKey(h);
            string nom=actuel.Nom;
            if(!fini&&surnoms.ContainsKey(h))nom=surnoms[h];
            bool clic=!actif&&!fini&&page!=BilanScore&&ZoneClic(page==Lab?300:16,445,21,386,44);
            Bloc(445,21,386,44,clic?bord:Color.FromArgb(page==Menu?190:255,panneau),12,true);
            SourisIcone(469,43,.78f,blanc);
            Texte(nom,490,42,15,blanc,1,0,281);
            Rond(785,43,4,lu?menthe:gris);
            if(!actif&&!fini&&page!=BilanScore){Trait(803,41,808,46,gris,1.5f);Trait(808,46,813,41,gris,1.5f);}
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
            Texte(ok&&surnoms.ContainsKey(selection)?L("Surnom   ·   ","Nickname   ·   ")+surnoms[selection]:"Certains récepteurs indiquent uniquement leur propre nom.",285,394,16,blanc,0,0,506);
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

        void MesStats(string a,string b,string c,string v1,string v2,string v3){
            string[] tt={a,b,c},val={v1,v2,v3};
            for(int i=0;i<3;i++){
                int x=76+i*321;
                Texte(tt[i],x,228,15,gris,1);
                Texte(val[i],x,268,33,i==0?accents[page]:blanc,1);
            }
        }
        int trancheVue=-1;
        int TrancheSous(float x,float y){
            if(page!=Hz||!fini||m==null)return -1;
            return x>=CourbeGX&&x<CourbeDX&&y>=CourbeHY&&y<=CourbeBY?
                Math.Min(m.N-1,(int)((x-CourbeGX)*m.N/(CourbeDX-CourbeGX))):-1;
        }
        // Écran d’attente des cinq tests rapides ; en cours de test et au
        // résultat, Immersif.cs prend le relais.
        void Test(){
            string[] instructions={"","Fais de grands cercles rapides pendant le test.","Aligne ta souris sur une règle. Démarre avec Espace et avance en ligne droite, à l’horizontale.",
                "Clique le plus de fois possible dans la zone pendant 5 secondes.","Clique dès que la zone passe au vert. Répète le test cinq fois.","Touche les 15 cibles avec le moins d’erreurs possible."};
            Texte(noms[page],47,122,36,blanc,2);
            Texte(instructions[page],49,168,17,gris);
            if(page==Hz)Texte(L("Cible    ","Target    ")+Num(paliers[choix])+" Hz",1030,124,18,Ton,1,2);
            Bloc(48,202,984,348,panneau,20,true);
            Picto(page,540,277,accents[page]);
            Texte(page==Dpi?"Distance à parcourir sur le tapis":page==Hz?"Fréquence de référence":"Prêt à commencer ?",540,331,23,blanc,1,1);
            if(page==Dpi){
                Choix(true,238,372); Bouton(85,dpiChoisi==0?"Définir les DPI de référence":Num(dpiChoisi)+L(" DPI de référence   ·   Modifier"," reference DPI   ·   Change"),550,372,300);
                Texte("Référence facultative pour le test, nécessaire au Mouse Score.",540,523,15,gris,0,1);
            }else if(page==Hz)Choix(false,394,372);
            else Texte(page==Cps?"Le premier clic lance le chrono.":page==Reaction?"Les départs anticipés sont comptés à part.":"Le chrono démarre à l’apparition de la première cible.",540,384,17,gris,0,1);
            Bouton(9,"Démarrer",441,452,198,true);
            Texte(remarque!=""?remarque:"Entrée pour démarrer   ·   Échap pour revenir au menu",49,606,16,gris,1,0,620);
        }
        void MonPC(){
            Etat s=pc.Actuel;
            Texte("Mon PC",47,120,36,blanc,2);
            Texte(s.Heure==DateTime.MinValue?"Lecture des composants…":L("Dernier relevé   ","Last reading   ")+s.Heure.ToString("HH:mm:ss"),722,123,15,menthe,1,2);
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
                Texte(historique.Invalide?"Fichier d’historique local illisible":"Aucune mesure pour le moment",540,291,26,blanc,1,1);
                Texte(historique.Invalide?"Supprime-le pour repartir sur un historique vide.":"Tes résultats sont enregistrés sur ce PC et restent disponibles après la fermeture.",540,344,17,gris,0,1);
                Bouton(Menu,"Choisir un test",440,403,200,true);
                if(historique.Invalide||historique.Scores.Count>0)Bouton(88,"Vider",708,98,120);
                return;
            }
            Bouton(87,nomPublic?"Masquer le nom":"Afficher le nom",268,98,142);
            Bouton(88,"Vider",418,98,82);
            Bouton(95,"Importer",508,98,100);
            Bouton(96,"Exporter",616,98,100);
            Bouton(14,"Exporter en CSV",724,98,160,true);
            Bouton(98,"Rapport PNG",892,98,140,true);
            Texte("Les 100 derniers tests enregistrés sur ce PC   ·   Clique sur une ligne pour copier son résultat.",49,164,16,gris);
            int i=numero*6;
            for(int j=0;j<6&&i+j<resultats.Count;j++){
                Resultat a=resultats[i+j];int y=195+j*63;
                bool hot=ZoneClic(100+i+j,48,y,984,55);
                Bloc(48,y,984,55,hot?bord:panneau,11);
                Texte(a.date.ToString("HH:mm:ss"),68,y+21,15,gris);
                if(a.date.Date!=DateTime.Today)Texte(a.date.ToString("dd/MM/yyyy"),68,y+39,12,gris);
                Texte(a.titre,161,y+26,16,blanc,1);
                Texte(a.score,337,y+26,17,menthe,1);
                Texte(a.detail,502,y+15,14,gris,0,0,510);Texte(a.Description,502,y+36,13,gris,0,0,510);
            }
            if(numero>0)Bouton(12,"Précédent",48,591,143);
            if((numero+1)*6<resultats.Count)Bouton(13,"Suivant",894,591,138);
            Texte(remarque!=""?remarque:(numero+1)+" / "+((resultats.Count+5)/6),540,614,16,gris,1,1);
        }
        protected override void OnPaint(PaintEventArgs e){
            base.OnPaint(e);g=e.Graphics;var ancien=g.Save();
            g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
            // HighQualityBilinear est nettement plus rapide que Bilinear pour les
            // grands agrandissements GDI+ et donne un rendu plus lisse.
            g.InterpolationMode=InterpolationMode.HighQualityBilinear;
            g.TranslateTransform(origineX,origineY);g.ScaleTransform(zoom,zoom);g.TranslateTransform(Rail,0);zones.Clear();g.Clear(fond);
            g.SetClip(new RectangleF(-Rail,0,W,H),CombineMode.Intersect);
            if(Intro){Lancement(S(T-lancement));g.Restore(ancien);g=null;return;}
            if(Immersif)Immersion();
            else{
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
                else if(page==BilanScore)DessinerScore(ScoreActuel(),false);else if(page==Progression)PageProgression();else if(page==ViePrivee)Confidentialite();
                else if(page==Lab)MouseLab();else if(page==Ressources)MesRessources();
                else if(page==Avances)Laboratoire();else if(page==Perso)Style54();else if(page==Comparatif)Comparaison();else if(page==Qualite)PageQualite();else if(ModeAvance)PageAvance();else Test();
                if(aide)Aide();
                if(infos)Fiche();
            }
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
