using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace TestSouris {
    // Mode test immersif : dès qu’un test démarre (et jusqu’au résultat),
    // la barre latérale, l’en-tête et les cartes disparaissent. Le test
    // occupe toute la fenêtre sur le décor du thème assombri.
    internal sealed partial class Appli {
        bool Immersif { get { return (actif||fini)&&((page>=Hz&&page<=Visee)||ModeAvance); } }
        // Géométrie partagée de la carte immersive et de la courbe large.
        internal const float CarteImmX=-60,CarteImmY=200,CarteImmL=1092,CarteImmH=400;
        const float CourbeGX=42,CourbeDX=1008,CourbeHY=386,CourbeBY=600,CourbeTY=392,CourbeBYPlot=554;
        Bitmap fondImmersif;
        int immL,immH,immTheme,immPage,immAccent;
        Bitmap immImage;

        Color TeinteTest(){
            switch(page){
                case Hz: return accent.ToArgb()==argent.ToArgb()?menthe:Ton;
                case Dpi: return Col(0xb598ff);
                case Cps: return Col(0xffc46b);
                case Reaction: return Col(0xff8ea7);
                case Visee: return Col(0x82e0ff);
                default: return Ton;
            }
        }
        void DessinerVoileImmersif(Graphics c,int w,int h,Color teinte){
            c.SmoothingMode=SmoothingMode.AntiAlias;
            Color noir=Col(0x04060a);
            using(var b=new SolidBrush(Color.FromArgb(142,noir)))c.FillRectangle(b,0,0,w,h);
            float cx=w*.38f,cy=h*.36f;
            using(var contour=new GraphicsPath()){
                contour.AddEllipse(cx-w*.52f,cy-h*.62f,w*1.04f,h*1.24f);
                using(var halo=new PathGradientBrush(contour)){
                    halo.CenterColor=Color.FromArgb(74,teinte);
                    halo.SurroundColors=new[]{Color.FromArgb(0,teinte)};
                    c.FillPath(halo,contour);
                }
            }
            using(var gauche=new LinearGradientBrush(new Point(0,0),new Point((int)(w*.30f),0),Color.FromArgb(150,noir),Color.FromArgb(0,noir)))c.FillRectangle(gauche,0,0,w*.30f,h);
            using(var droite=new LinearGradientBrush(new Point(w,0),new Point((int)(w*.72f),0),Color.FromArgb(140,noir),Color.FromArgb(0,noir)))c.FillRectangle(droite,w*.72f,0,w*.28f,h);
            using(var haut=new LinearGradientBrush(new Point(0,0),new Point(0,(int)(h*.24f)),Color.FromArgb(150,noir),Color.FromArgb(0,noir)))c.FillRectangle(haut,0,0,w,h*.24f);
            using(var bas=new LinearGradientBrush(new Point(0,h),new Point(0,(int)(h*.62f)),Color.FromArgb(190,noir),Color.FromArgb(0,noir)))c.FillRectangle(bas,0,h*.62f,w,h*.38f);
        }
        // Fond complet opaque (décor du thème + voile teinté), mis en cache par
        // taille, thème et page. Une seule copie rapide est ensuite faite par image.
        Bitmap FondImmersif(){
            int w=ClientSize.Width,h=ClientSize.Height;
            if(w<=0||h<=0)return null;
            Bitmap image=theme==3?photo:ImageTheme(theme);
            Color teinte=TeinteTest();int ac=accent.ToArgb()&0xffffff;
            if(fondImmersif==null||immL!=w||immH!=h||immTheme!=theme||immImage!=image||immPage!=page||immAccent!=ac){
                if(fondImmersif!=null)fondImmersif.Dispose();
                fondImmersif=new Bitmap(w,h,PixelFormat.Format32bppPArgb);
                using(var c=Graphics.FromImage(fondImmersif)){
                    DessinerFondGalerie(c,w,h,0,image,false);
                    DessinerVoileImmersif(c,w,h,teinte);
                }
                immL=w;immH=h;immTheme=theme;immImage=image;immPage=page;immAccent=ac;
            }
            return fondImmersif;
        }
        float LargeurTexte(string texte,float taille,int style){
            var f=Police(style,taille);
            using(var sf=new StringFormat(StringFormat.GenericTypographic)){
                sf.FormatFlags|=StringFormatFlags.NoWrap;
                return g.MeasureString(Mot(texte),f,new PointF(0,0),sf).Width;
            }
        }
        float TaillePour(string texte,float tailleMax,float largeurMax,int style,out float largeur){
            float taille=tailleMax;largeur=LargeurTexte(texte,taille,style);
            while(largeur>largeurMax&&taille>34){taille-=3f;largeur=LargeurTexte(texte,taille,style);}
            return taille;
        }
        void TexteCentre(string texte,float cx,float y,float taille,Color c,int style=0,float max=0){
            if(max>0)Texte(texte,cx-max/2,y,taille,c,style,1,max);else Texte(texte,cx,y,taille,c,style,1);
        }
        void CarteImm(float x,float y,float w,float h,float r,Color teinte,float force){
            using(var cheminOmbre=Forme(x+2,y+8,w,h,r))using(var ombre=new SolidBrush(Color.FromArgb(76,0,0,0)))g.FillPath(ombre,cheminOmbre);
            using(var chemin=Forme(x,y,w,h,r)){
                using(var fond=Forme(x,y,w,h,r)){
                    using(var b=new LinearGradientBrush(new PointF(x,y),new PointF(x+w*.38f,y+h),Color.FromArgb(226,Mix(Col(0x0f1118),teinte,.05f*force)),Color.FromArgb(198,Col(0x070a10))))
                        g.FillPath(b,fond);
                    using(var lueur=new LinearGradientBrush(new PointF(x,y),new PointF(x+w*.62f,y+h),Color.FromArgb((int)(42*force),teinte),Color.FromArgb(0,teinte)))
                        g.FillPath(lueur,fond);
                }
                using(var p=new Pen(Color.FromArgb(78,Mix(bord,teinte,.42f*force)),1.25f))g.DrawPath(p,chemin);
            }
            using(var reflet=new Pen(Color.FromArgb(26,blanc),1f))g.DrawLine(reflet,x+r,y+1.3f,x+w-r,y+1.3f);
        }
        void CarteTest(Color teinte,float force){
            CarteImm(CarteImmX,CarteImmY,CarteImmL,CarteImmH,26,teinte,force);
        }
        void TitreImmersif(string surtitre,Color teinte,string sousTitre){
            Trait(-58,101,-38,101,teinte,2.5f);
            Texte(surtitre,-30,101,13,teinte,2);
            Texte(noms[page],-57,141,48,blanc,2);
            if(!String.IsNullOrEmpty(sousTitre))Texte(sousTitre,-55,186,17,gris,0,0,1040);
        }
        string ConsigneImmersive(){
            switch(page){
                case Hz:return "Fais de grands cercles rapides et réguliers jusqu’à la fin du test.";
                case Dpi:return "Aligne ta souris sur une règle. Démarre avec Espace et avance en ligne droite, à l’horizontale.";
                case Cps:return "Clique le plus de fois possible dans la zone pendant 5 secondes.";
                case Reaction:return "Clique dès que la zone passe au vert. Répète le test cinq fois.";
                case Visee:return "Touche les 15 cibles avec le moins d’erreurs possible.";
                case Trace:return "Le tracé dure 10 secondes à partir du premier mouvement. Appuie sur Espace pour finir plus tôt.";
                case Boutons:return "Teste les cinq boutons et la molette. Une fois le test lancé, appuie sur Espace pour enregistrer.";
                case Rebond:return "Fais des clics simples et espacés. Le délai mesuré va du relâchement à la pression suivante sur le même bouton.";
                case Qualite:
                    if(qualite==null)return "";
                    if(maintenant<qualite.Pret)return L("Garde la souris sur le tapis et la fenêtre au premier plan.","Keep the mouse on the mat and the window in front.");
                    return qualite.Consigne(qualite.Phase(maintenant));
            }
            return "";
        }
        void Immersion(){
            if(ClientSize.Width<=0||ClientSize.Height<=0)return;
            Bitmap fond=FondImmersif();if(fond==null)return;
            var etat=g.Save();g.ResetClip();g.ResetTransform();
            var mode=g.CompositingMode;g.CompositingMode=CompositingMode.SourceCopy;
            g.DrawImageUnscaled(fond,0,0);
            g.CompositingMode=mode;
            g.Restore(etat);
            Color teinte=TeinteTest();
            Marque(g,-60,27,34);
            Texte("OBSIDIAN",-16,44,18,blanc,2);
            Trait(80,33,80,55,bord);
            Texte("MOUSE LAB",92,44,12,Ton,2);
            string statut=fini?L("TERMINÉ","DONE"):L("EN DIRECT","LIVE");
            float sw=LargeurTexte(statut,12.5f,2)+44;float sx=1032-sw;
            Bloc(sx,29,sw,30,Color.FromArgb(40,teinte),15,true);
            Rond(sx+18,44,4,teinte);
            Texte(statut,sx+30,43.5f,12.5f,teinte,2);
            if(page==Hz)DessinerHzImmersif(teinte);
            else if(fini){
                TitreImmersif(L("RÉSULTAT","RESULT"),teinte,"");
                if(page==Qualite)ResultatQualiteImmersif(teinte);else ResultatImmersif(teinte);
            }else{
                TitreImmersif(L("TEST EN COURS","TEST IN PROGRESS"),teinte,ConsigneImmersive());
                switch(page){
                    case Dpi:DessinerDpiImmersif(teinte);break;
                    case Cps:DessinerCpsImmersif(teinte);break;
                    case Reaction:DessinerReactionImmersif(teinte);break;
                    case Visee:DessinerViseeImmersif(teinte);break;
                    case Boutons:DessinerBoutonsImmersif(teinte);break;
                    case Rebond:DessinerRebondImmersif(teinte);break;
                    case Trace:DessinerTraceImmersif(teinte);break;
                    case Qualite:DessinerQualiteImmersive(teinte);break;
                }
            }
            if(fini)BarreActions();else IndicationsActives();
        }

        void DessinerHzImmersif(Color teinte){
            Texte(fini?L("RÉSULTAT","RESULT"):L("FRÉQUENCE DE POLLING","POLLING RATE"),-30,98,13,teinte,2);
            Trait(-58,98,-38,98,teinte,2.5f);
            Texte("Fréquence",-57,137,48,blanc,2);
            if(m==null)return;
            int n=m.TranchesFinies(maintenant);
            int haut=m.Cible*5/4,total=0;
            for(int i=0;i<n;i++){total+=m.Tranches[i];while(m.Tranches[i]*10>haut)haut*=2;}
            Texte(fini?L("Moyenne   ·   ","Average   ·   ")+m.Duree+" s":L("En direct · ≤ 0,5 s","Live · ≤ 0.5 s"),-55,184,15,teinte,1);
            string nombre=n==0?"—":Num(fini?m.Moyenne:m.Direct(n),fini?2:0);
            float largeur;float taille=TaillePour(nombre,104,600,2,out largeur);
            Texte(nombre,-57,240,taille,teinte,2);
            Texte("Hz",-57+largeur+12,240+taille*.235f,34,gris,1);
            if(fini){
                string info=L("Stabilité à ±5 %     ","Stability within ±5%     ")+m.Stabilite+" / 100       ·       "+L("Tranches sans mouvement    ","Empty movement windows    ")+m.Pauses()+" / "+m.N;
                Texte(info,-57,304,16,gris,0,0,640);
            }else Texte("Fais de grands cercles rapides et réguliers jusqu’à la fin du test.",-57,304,16,gris,0,0,640);
            double temps=m.Demarree?Math.Min(m.Duree,Math.Max(0,S(maintenant-m.Debut))):0;
            Texte("Cible",628,182,13.5f,gris,1);
            Texte(Num(m.Cible)+" Hz",628,208,28,blanc,2);
            Texte("Temps",836,182,13.5f,gris,1);
            Texte(Num(temps,1)+" / "+m.Duree+" s",836,208,28,teinte,2);
            Bloc(628,236,404,5,bord,2.5f);
            if(temps>.08)Bloc(628,236,Math.Max(5,(float)(404*temps/m.Duree)),5,teinte,2.5f);
            string[] ml={L("Médiane · 100 ms","Median · 100 ms"),"Meilleure seconde","Rapports reçus"};
            string[] mv={n==0?"—":Num(fini?m.Mediane(n):total*10.0/n,fini?0:1)+" Hz",n>=10?Num(m.Meilleure(n))+" Hz":"—",Num(m.Total)};
            for(int i=0;i<3;i++){
                float x=628+i*137;
                Texte(ml[i],x,270,12.5f,gris,1);
                Texte(mv[i],x,292,18,blanc,2);
            }
            CarteImm(CarteImmX,322,CarteImmL,278,24,teinte,.65f);
            Texte("Rapports par seconde",-36,346,15.5f,blanc,1);
            int lecture=fini&&trancheVue>=0&&trancheVue<m.N?trancheVue:-1;
            if(lecture>=0){
                int valeur=m.Tranches[lecture];
                Texte(Num(lecture*.1,1)+" – "+Num((lecture+1)*.1,1)+" s     /     "+valeur+L(" rapports     /     "," reports     /     ")+Num(valeur*10)+" Hz",1008,346,14.5f,teinte,1,2);
            }else Texte(fini?L("Orange = hors cible (±5 %)    ·    Survole la courbe","Orange = outside target (±5%)    ·    Hover the curve"):L("Fenêtres de 100 ms","100 ms windows"),1008,346,13.5f,gris,0,2);
            float xg=CourbeGX,xd=CourbeDX,yb=CourbeBYPlot,yt=CourbeTY,lg=xd-xg,hg=yb-yt;
            for(int i=0;i<=5;i++){
                float y=yb-hg*i/5f;int v=i*haut/5;
                Texte(Num(v),30,y,12.5f,v==m.Cible?blanc:gris,0,2);
                Trait(xg,y,xd,y,bord);
                float x=xg+lg*i/5f;
                Texte((m.Duree*i/5)+" s",x,571,12.5f,gris,0,1);
            }
            float yc=yb-hg*m.Cible/haut;
            using(var tolerance=new SolidBrush(Color.FromArgb(26,teinte)))g.FillRectangle(tolerance,xg,yc-hg*.05f*m.Cible/haut,lg,hg*.10f*m.Cible/haut);
            using(var p=new Pen(argent,1.2f)){p.DashPattern=new float[]{4,5};g.DrawLine(p,xg,yc,xd,yc);}
            if(n==0){
                Bloc(xg+lg/2f-205,yt+62,410,58,Color.FromArgb(236,Col(0x0f1116)),17,true);
                string msg=maintenant<m.Pret?L("Départ dans ","Starts in ")+Math.Ceiling(S(m.Pret-maintenant))+" s":L("Bouge ta souris","Move your mouse");
                Texte(msg,xg+lg/2f,yt+91,24,teinte,1,1);
                if(fini&&remarque!="")TexteCentre(remarque,486,588,13.5f,teinte,1,700);
                return;
            }
            var pts=new PointF[2*n];
            for(int i=0;i<n;i++){
                float y=yb-hg*10f*m.Tranches[i]/haut;
                pts[2*i]=new PointF(xg+i*lg/m.N,y);
                pts[2*i+1]=new PointF(xg+(i+1)*lg/m.N,y);
            }
            PointF arrivee=pts[pts.Length-1];
            using(var p=new Pen(teinte,2.2f))
            using(var a=new GraphicsPath())
            using(var b=new LinearGradientBrush(new PointF(0,yt),new PointF(0,yb),Color.FromArgb(82,teinte),Color.FromArgb(0,teinte))){
                a.AddLines(pts);a.AddLine(arrivee.X,yb,xg,yb);a.CloseFigure();
                g.FillPath(b,a);g.DrawLines(p,pts);
            }
            if(fini)for(int j=0;j<n;j++)if(Math.Abs(10*m.Tranches[j]-m.Cible)*20>m.Cible)
                Rond(xg+(j+.5f)*lg/m.N,pts[2*j].Y,3.4f,Col(0xffbf89));
            Rond(arrivee.X,arrivee.Y,4.5f,teinte);
            if(lecture>=0){
                float x=xg+(lecture+.5f)*lg/m.N,y=pts[2*lecture].Y;
                Trait(x,yt-14,x,yb,blanc,1.3f);Rond(x,y,6.5f,blanc);Rond(x,y,3.2f,fond);
            }
            if(fini&&remarque!="")TexteCentre(remarque,486,588,13.5f,teinte,1,700);
        }

        void DessinerDpiImmersif(Color teinte){
            CarteTest(teinte,.8f);
            TexteCentre(L("Distance choisie   ·   ","Chosen distance   ·   ")+distances[cm]+" cm",486,252,20,gris,1);
            string val=Num(Math.Abs(m==null?0:m.Dx)*2.54/distances[cm]);
            float l;float taille=TaillePour(val,112,720,2,out l);
            float lu=LargeurTexte("DPI",34,1);
            float x0=486-(l+14+lu)/2;
            Texte(val,x0+l/2,346,taille,teinte,2,1);
            Texte("DPI",x0+l+14,346+taille*.235f,34,blanc,1);
            TexteCentre(Num(Math.Abs(m==null?0:m.Dx))+L(" pas horizontaux"," horizontal counts"),486,432,17,gris,0);
            TexteCentre(L("Arrête la souris puis appuie sur Espace.","Stop the mouse, then press Space."),486,486,21,blanc,1);
            TexteCentre("Le mouvement horizontal net sert au calcul.",486,522,15.5f,gris);
        }
        void DessinerCpsImmersif(Color teinte){
            CarteTest(teinte,.8f);
            bool demarre=depart!=0;
            TexteCentre(demarre?L("Clique le plus vite possible","Click as fast as you can"):L("Clique dans la zone pour lancer le chrono","Click in the area to start the timer"),486,252,20,gris,1);
            string nbs=Num(nb),unite=nb>1?L(" clics"," clicks"):L(" clic"," click");
            float l;float taille=TaillePour(nbs,128,520,2,out l);
            float lu=LargeurTexte(unite.Trim(),30,1);
            float x0=486-(l+lu+12)/2;
            Texte(nbs,x0+l/2,352,taille,teinte,2,1);
            Texte(unite.Trim(),x0+l+12,352+taille*.235f,30,blanc,1);
            double reste=demarre?Math.Max(0,5-S(maintenant-depart)):5;
            Bloc(486-310,462,620,8,bord,4);
            if(demarre&&reste>0)Bloc(486-310,462,Math.Max(5,620f*(float)(reste/5.0)),8,teinte,4);
            TexteCentre(demarre?L("Encore ","Still ")+Num(reste,1)+" s":L("Clic gauche   ·   5 s","Left click   ·   5 s"),486,506,20,blanc,1);
        }
        void PointsEssais(float cx,float y,int nb,Color fait,Color reste){
            for(int i=0;i<5;i++){
                float x=cx+(i-2)*30;
                if(i<nb)Rond(x,y,7,fait);
                else if(i==nb)Rond(x,y,7,fait,2.2f);
                else Rond(x,y,5.5f,reste);
            }
        }
        void DessinerReactionImmersif(Color teinte){
            bool ok=signal||peindreSignal;
            if(ok){
                using(var chemin=Forme(CarteImmX,CarteImmY,CarteImmL,CarteImmH,26))
                using(var b=new LinearGradientBrush(new PointF(CarteImmX,CarteImmY),new PointF(CarteImmX+CarteImmL,CarteImmY+CarteImmH),Mix(menthe,blanc,.26f),Mix(menthe,Col(0x36c794),.28f))){
                    g.FillPath(b,chemin);
                    using(var p=new Pen(Color.FromArgb(150,blanc),1.4f))g.DrawPath(p,chemin);
                }
                TexteCentre("Clique !",486,344,96,fond,2);
                TexteCentre(L("Essai ","Attempt ")+(nb+1)+L(" sur 5"," of 5"),486,446,23,Color.FromArgb(210,fond),1);
                PointsEssais(486,532,nb,Color.FromArgb(235,fond),Color.FromArgb(95,fond));
            }else{
                CarteTest(teinte,.9f);
                string msg=remarque!=""?L("Trop tôt ! Attends le vert.","Too early! Wait for green."):L("Attends le vert…","Wait for green…");
                TexteCentre(msg,486,344,64,remarque!=""?teinte:blanc,2);
                TexteCentre(L("Essai ","Attempt ")+(nb+1)+L(" sur 5"," of 5"),486,446,23,gris,1);
                PointsEssais(486,532,nb,teinte,Color.FromArgb(70,gris));
            }
        }
        void DessinerViseeImmersif(Color teinte){
            CarteTest(teinte,.5f);
            Texte(nb+" / 15",-32,233,19,blanc,1);
            string faute=erreurs==0?L("Aucun clic manqué","No missed click"):erreurs+L(" clic manqué"," missed click");
            if(erreurs>1)faute=erreurs+L(" clics manqués"," missed clicks");
            Texte(faute,1004,233,18,erreurs>0?teinte:gris,1,2);
            Halo(cible.X,cible.Y,64,64,Color.FromArgb(44,teinte));
            Rond(cible.X,cible.Y,38,Color.FromArgb(58,teinte),1.6f);
            Rond(cible.X,cible.Y,29,teinte);
            Rond(cible.X,cible.Y,19,fond,2.4f);
            Rond(cible.X,cible.Y,7,fond);
        }
        void DessinerBoutonsImmersif(Color teinte){
            if(diag==null)return;
            CarteTest(teinte,.7f);
            int x=96,y=258;
            Bloc(x,y,142,250,Col(0x0c0d10),68,true);
            for(int i=0;i<5;i++){
                bool on=diag.Enfonce[i]&&actif;
                Color c=on?teinte:diag.Clics[i]>0?menthe:gris;
                if(i==0||i==1)Bloc(x+14+i*65,y+21,49,80,on?teinte:Color.FromArgb(38,c),23);
                if(i==2)Bloc(x+64,y+39,14,39,on?teinte:Color.FromArgb(128,c),7);
                if(i>=3)Bloc(x-5,y+102+(i-3)*42,9,34,on?teinte:Color.FromArgb(110,c),4);
                int yy=y+12+56*i;
                Rond(x+222,yy,5,c);
                Texte(diag.Titres[i],x+242,yy,17,blanc,1);
                Texte(on?"Enfoncé":diag.Clics[i]>0?"Testé":"—",x+350,yy,15,c);
                Texte(Num(diag.Clics[i]),x+498,yy,18,blanc,1,2);
            }
            TexteCentre(Num(diag.Total)+L(" clics"," clicks"),x+71,y+288,16,gris,1);
            Trait(646,252,646,548,bord);
            int wx=680;
            Texte("Molette",wx,270,20,blanc,1);
            string[] tt={"Vers le haut","Vers le bas","Vers la gauche","Vers la droite"};
            long[] vv={diag.Haut,diag.Bas,diag.Gauche,diag.Droite};
            for(int i=0;i<4;i++){
                Texte(tt[i],wx,330+50*i,16,gris);
                Texte(Cran(vv[i]),990,330+50*i,19,vv[i]>0?teinte:blanc,1,2);
            }
            Texte("En équivalents de crans",wx,534,14,gris);
        }
        void DessinerRebondImmersif(Color teinte){
            if(diag==null)return;
            CarteTest(teinte,.7f);
            string[] cle={L("Pressions   ·   ","Presses   ·   ")+diag.Paires+L(" intervalles"," intervals"),L("Intervalles ≤ ","Intervals ≤ ")+diag.Seuil+" ms","Délai minimal"};
            string[] val={Num(diag.Total),Num(diag.Anomalies),MinimumRebond()};
            float[] cx={150,486,822};
            for(int i=0;i<3;i++){
                TexteCentre(cle[i],cx[i],260,16,gris,1);
                TexteCentre(val[i],cx[i],304,46,i==1&&diag.Anomalies>0?Col(0xffbf89):teinte,2);
            }
            Trait(120,342,852,342,bord);
            for(int i=0;i<5;i++){
                float x=486+(i-2)*205;
                TexteCentre(diag.Titres[i],x,384,15.5f,gris,1,190);
                TexteCentre(diag.Clics[i]+L(" clics"," clicks"),x,424,21,blanc,1,190);
                TexteCentre(diag.Alertes[i]+(diag.Alertes[i]>1?L(" alertes"," alerts"):L(" alerte"," alert")),x,458,15,diag.Alertes[i]>0?Col(0xffbf89):gris,0,190);
                TexteCentre(diag.Ecart[i]<0?"—":Num(diag.Ecart[i],1)+" ms",x,520,17,blanc,1,190);
            }
            TexteCentre("Dernier délai par bouton",486,488,13.5f,gris,1);
        }
        void DessinerTraceImmersif(Color teinte){
            CarteTest(teinte,.7f);
            if(m==null||diag==null)return;
            if(!m.Demarree){TexteCentre("Bouge la souris pour commencer",486,386,26,blanc,1);return;}
            float x0=0,y0=0,x1=0,y1=0;
            var pts=new PointF[diag.Points.Count+1];diag.Points.CopyTo(pts);pts[pts.Length-1]=new PointF(diag.X,diag.Y);
            foreach(var pt in pts){x0=Math.Min(x0,pt.X);y0=Math.Min(y0,pt.Y);x1=Math.Max(x1,pt.X);y1=Math.Max(y1,pt.Y);}
            float facteur=Math.Min(960/Math.Max(30,x1-x0),250/Math.Max(30,y1-y0));
            for(int i=0;i<pts.Length;i++)pts[i]=new PointF(486+(pts[i].X-(x1+x0)/2)*facteur,376+(pts[i].Y-(y1+y0)/2)*facteur);
            for(int i=0;i<10;i++)Trait(20,244+30*i,952,244+30*i,Color.FromArgb(38,bord));
            for(int i=0;i<17;i++)Trait(20+58*i,236,20+58*i,520,Color.FromArgb(38,bord));
            using(var p=new Pen(teinte,2.1f)){p.LineJoin=LineJoin.Round;g.DrawLines(p,pts);}
            Rond(pts[0].X,pts[0].Y,6.5f,menthe,2);Rond(pts[pts.Length-1].X,pts[pts.Length-1].Y,5.5f,Col(0xffaf7b));
            Rond(36,562,4,menthe);Texte("Départ",49,561,15,gris);
            Rond(152,562,4,Col(0xffaf7b));Texte(fini?"Fin":"Position",165,561,15,gris);
            Texte("X  "+Num(diag.X)+"     Y  "+Num(diag.Y)+"    ·    "+Num(diag.Pas)+L(" rapports"," reports"),486,561,15,blanc,1,1);
            Texte(fini?"Terminé":Num(Math.Max(0,10-S(maintenant-m.Debut)),1)+" s",972,561,17,teinte,1,2);
        }
        void DessinerQualiteImmersive(Color teinte){
            if(qualite==null)return;
            var q=qualite;long t=maintenant;
            if(t>=q.Pret&&!q.Demarree)q.Demarrer(q.Pret);
            CarteTest(teinte,.8f);
            double s=q.Demarree?Math.Min(QualiteTest.Duree,Math.Max(0,(t-q.Debut)/(double)F)):0;
            if(t<q.Pret){
                Symbole(Qualite,486,268,teinte);
                TexteCentre(L("Prépare-toi","Get ready"),486,336,34,blanc,1);
                TexteCentre(L("Le test commence dans ","Test starts in ")+Math.Ceiling(Math.Max(0,(q.Pret-t)/(double)F))+" s",486,386,20,teinte,1);
                TexteCentre("Garde la souris sur le tapis et la fenêtre au premier plan.",486,428,16,gris);
                return;
            }
            int ph=q.Phase(t);
            TexteCentre(q.TitrePhase(ph),486,258,34,blanc,1);
            TexteCentre(q.Consigne(ph),486,306,19,teinte,0,1000);
            float x0=36,x1=936,largeur=x1-x0;
            Bloc(x0,350,largeur,8,bord,4);
            if(s>0)Bloc(x0,350,Math.Max(5,largeur*(float)(s/QualiteTest.Duree)),8,teinte,4);
            for(int i=0;i<4;i++){
                float sx=x0+largeur*(i==0?0:(float)QualiteTest.Bornes[i-1]/QualiteTest.Duree);
                float ex=x0+largeur*(float)QualiteTest.Bornes[i]/QualiteTest.Duree;
                Bloc(sx+2,374,Math.Max(8,ex-sx-4),38,i==ph?Color.FromArgb(46,teinte):Color.FromArgb(14,blanc),10,true);
                TexteCentre(q.TitrePhase(i),(sx+ex)/2,393,13,i==ph?teinte:gris,1,ex-sx-14);
            }
            string trem=L("Tremblement   ","Tremor   ")+(q.Tremblement==0?L("nul","none"):q.Tremblement+L(" pas"," counts"));
            string liss=L("Lissage   ","Smoothing   ")+(q.Lissage>=0?q.Lissage+" / 100":L("en attente","pending"));
            string vit=L("Vitesse   ","Speed   ")+(q.Rapport>0?"×"+Num(q.Rapport,1):L("en attente","pending"));
            TexteCentre(trem,150,462,18,blanc,1,270);
            TexteCentre(liss,486,462,18,blanc,1,270);
            TexteCentre(vit,822,462,18,blanc,1,270);
            TexteCentre(Num(s,1)+" / "+QualiteTest.Duree+" s",486,520,17,teinte,1);
        }

        void ResultatImmersif(Color teinte){
            CarteTest(teinte,1f);
            Resultat resultat=resultats.Count>0?resultats[0]:null;
            string etiquette=page==Reaction?L("Temps moyen sur 5 essais","Average over 5 attempts"):page==Dpi?L("Résolution estimée","Estimated DPI"):L("Résultat","Result");
            TexteCentre(etiquette,486,250,18,gris,1);
            string score=resultat==null?"—":resultat.score;
            float l;float taille=TaillePour(score,92,960,2,out l);
            TexteCentre(score,486,340,taille,teinte,2);
            if(resultat!=null){
                TexteCentre(resultat.detail,486,430,20,blanc,1,1000);
                string ligne=TroisiemeLigne();
                if(ligne!="")TexteCentre(ligne,486,466,15.5f,gris,0,1000);
            }
            if(remarque!="")TexteCentre(remarque,486,506,15,teinte,1,960);
        }
        string TroisiemeLigne(){
            if(page==Dpi){
                var r=resultats[0];
                return r.dpiReference>0?L("Référence   ","Reference   ")+Num(r.dpiReference)+" DPI":r.dpiReference<0?L("Trajet incliné, réessaie.","Angled path, try again."):L("DPI de référence non définis","Reference DPI not set");
            }
            if(page==Reaction){
                string v="";
                foreach(var a in reactions)v+=Num(a)+" ms     ";
                return v.Trim();
            }
            if(page==Boutons&&diag!=null){
                string v="";
                for(int i=0;i<5;i++){if(i>0)v+="   ·   ";v+=Mot(diag.Titres[i])+" "+diag.Clics[i];}
                return v;
            }
            if(page==Rebond&&diag!=null){
                string v="";
                for(int i=0;i<5;i++){
                    if(diag.Clics[i]==0&&diag.Alertes[i]==0)continue;
                    if(v!="")v+="   ·   ";
                    v+=Mot(diag.Titres[i])+" "+diag.Clics[i];
                    if(diag.Alertes[i]>0)v+=" ("+diag.Alertes[i]+(diag.Alertes[i]>1?L(" alertes"," alerts"):L(" alerte"," alert"))+")";
                }
                return v;
            }
            if(page==Trace&&diag!=null)return L("Longueur cumulée   ","Total length   ")+Num(diag.Distance)+L(" pas"," counts");
            return L("Résultat ajouté à l’historique de la session.","Result added to the session history.");
        }
        void ResultatQualiteImmersif(Color teinte){
            CarteTest(teinte,1f);
            if(qualite==null)return;
            var q=qualite;int l=q.Lissage;double r=q.Rapport;bool en=q.En;
            string[] titres={Trad.L(en,"Tremblement   ·   3 s immobile","Tremor   ·   3 s still"),Trad.L(en,"Lissage   ·   diagonale lente","Smoothing   ·   slow diagonal"),Trad.L(en,"Accélération   ·   allers-retours","Acceleration   ·   back and forth")};
            string[] valeurs={q.Demarree?(q.Tremblement==0?Trad.L(en,"Nul","None"):q.Tremblement+Trad.L(en," pas"," counts")):"—",l>=0?l+" / 100":"—",r>0?"×"+Num(r,1):"—"};
            string[] legende={(q.Demarree?q.VerdictTremblement:"—")+Trad.L(en," au repos"," at rest"),q.VerdictLissage,Trad.L(en,"Lent ","Slow ")+Num(q.VitesseLente)+Trad.L(en,"   ·   Rapide ","   ·   Fast ")+Num(q.VitesseRapide)+Trad.L(en," pas/s"," counts/s")};
            Color[] teintes={menthe,teinte,blanc};
            for(int i=0;i<3;i++){
                float cx=186+i*300;
                TexteCentre(titres[i],cx,272,15.5f,gris,1,286);
                TexteCentre(valeurs[i],cx,340,48,teintes[i],2,286);
                TexteCentre(legende[i],cx,404,15,blanc,0,286);
            }
            Trait(126,448,846,448,Color.FromArgb(38,blanc));
            TexteCentre("Mesure indicative sur les données brutes : elle décrit le comportement observé, sans diagnostiquer une panne.",486,488,14.5f,gris,0,1000);
            if(remarque!="")TexteCentre(remarque,486,524,15,teinte,1,960);
        }

        float LargeurTouche(string t){return LargeurTexte(t,13,1)+24;}
        void Touche(string t,float x,float y){
            float w=LargeurTouche(t);
            Bloc(x,y-15,w,30,Col(0x1c1e25),9,true);
            Texte(t,x+w/2,y-1,13,blanc,1,1);
        }
        void IndicationsActives(){
            bool espace=page==Dpi||ModeAvance;
            string k1=L("Échap","Esc"),a1=L("Annuler","Cancel");
            string k2=L("Espace","Space"),a2=L("Terminer","Finish");
            float w1=LargeurTouche(k1)+10+LargeurTexte(a1,15,0);
            float w2=espace?LargeurTouche(k2)+10+LargeurTexte(a2,15,0):0;
            float total=w1+(espace?44+w2:0);
            float x=486-total/2,y=654;
            Touche(k1,x,y);Texte(a1,x+LargeurTouche(k1)+10,y-1,15,gris,1);
            if(espace){x+=w1+44;Touche(k2,x,y);Texte(a2,x+LargeurTouche(k2)+10,y-1,15,gris,1);}
        }
        void BarreActions(){
            int retour=page>=Hz&&page<=Visee?Menu:Avances;
            string[] txt;float[] mins;int[] ids;bool[] forts;
            if(page==Hz){
                txt=new[]{L("Mouse Score","Mouse Score"),L("Comparer","Compare"),L("Copier","Copy"),L("Retour aux tests   ·   Échap","Back to tests   ·   Esc"),L("Recommencer","Restart")};
                ids=new[]{BilanScore,Comparatif,11,retour,9};mins=new float[]{150,128,112,190,160};forts=new bool[]{false,false,false,false,true};
            }else if(page==Dpi){
                txt=new[]{L("Mouse Score","Mouse Score"),L("DPI de réf.","Ref. DPI"),L("Copier","Copy"),L("Retour aux tests   ·   Échap","Back to tests   ·   Esc"),L("Recommencer","Restart")};
                ids=new[]{BilanScore,85,11,retour,9};mins=new float[]{150,128,112,190,160};forts=new bool[]{false,false,false,false,true};
            }else if(page==Rebond){
                txt=new[]{L("Mouse Score","Mouse Score"),L("Copier","Copy"),L("Retour   ·   Échap","Back   ·   Esc"),L("Recommencer","Restart")};
                ids=new[]{BilanScore,11,retour,9};mins=new float[]{150,112,170,160};forts=new bool[]{false,false,false,true};
            }else if(page>=Cps&&page<=Visee){
                txt=new[]{L("Copier","Copy"),L("Retour aux tests   ·   Échap","Back to tests   ·   Esc"),L("Recommencer","Restart")};
                ids=new[]{11,retour,9};mins=new float[]{112,190,160};forts=new bool[]{false,false,true};
            }else{
                txt=new[]{L("Copier","Copy"),L("Retour   ·   Échap","Back   ·   Esc"),L("Recommencer","Restart")};
                ids=new[]{11,retour,9};mins=new float[]{112,170,160};forts=new bool[]{false,false,true};
            }
            float[] ws=new float[txt.Length];float total=0;
            for(int i=0;i<txt.Length;i++){ws[i]=Math.Max(mins[i],LargeurTexte(txt[i],16,1)+44);total+=ws[i];}
            total+=12*(txt.Length-1);
            float x=486-total/2,y=614;
            for(int i=0;i<txt.Length;i++){Bouton(ids[i],txt[i],x,y,ws[i],forts[i],44);x+=ws[i]+12;}
        }
    }
}
