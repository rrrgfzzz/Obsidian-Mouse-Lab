using System;
using System.Drawing;
using System.Windows.Forms;

namespace TestSouris {
    internal sealed partial class Appli {
        bool aide;
        void BasculerAide(){
            if(actif||Intro||Immersif)return;
            aide=!aide;infos=false;selection=IntPtr.Zero;
            if(aide)remarque="";
            Rafraichir();
        }
        string TitreAide(){
            if(page==Menu)return "Accueil";
            if(page==Perso)return "Style";
            if(page==Avances)return "Tests avancés";
            if(page==ViePrivee)return "Vie privée";
            if(page==BilanScore)return "Mouse Score";
            return noms[page];
        }
        string[] AideTexteEn(){
            switch(page){
                case Menu:return new[]{
                    "Choose a test or quickly measure polling rate.",
                    "Frequency and Score: set the target and duration here.",
                    "Arrows under the decor change the theme. F11: full screen.",
                    "Test settings are saved for each recognised mouse."};
                case Hz:return new[]{
                    "Draw large regular circles for the whole test duration.",
                    "The 1K, 2K, 4K or 8K target is only a comparison.",
                    "Stability counts 100 ms windows within ±5% of the target.",
                    "Hover the curve at the end to read each window."};
                case Dpi:return new[]{
                    "Choose a distance, line the mouse up with a ruler, then press Space.",
                    "Move it in a straight line over the chosen distance, without turning.",
                    "Stop the mouse and press Space to finish.",
                    "The reference DPI entered is used for Mouse Score."};
                case Cps:return new[]{
                    "The first left click in the area starts the 5 second timer.",
                    "Click as fast as possible inside the area.",
                    "Use one mouse and stay in the window."};
                case Reaction:return new[]{
                    "Wait for the area to turn green, then click at once.",
                    "A click before green counts as a false start.",
                    "The result is the average of five attempts."};
                case Visee:return new[]{
                    "Hit the 15 targets as fast as possible.",
                    "A click outside the target counts as an error.",
                    "The timer starts when the first target appears."};
                case Pc:return new[]{
                    "Automatic readings every two seconds or so.",
                    "A dash or “Unavailable” means a missing measurement.",
                    "CPU temperature depends on Libre Hardware Monitor or Open Hardware Monitor."};
                case Histo:return new[]{
                    "The last 100 results and 60 scores are saved on this PC.",
                    "Click a row to copy its details.",
                    "Export CSV builds a table. PNG report summarises the session.",
                    "Import replaces the current history with an exported file."};
                case Avances:return new[]{
                    "Pick an advanced test; Enter or Start begins measurement.",
                    "Buttons and wheel, double clicks, path and sensor quality.",
                    "During a test the screen switches to immersive mode; Space finishes and saves."};
                case Perso:return new[]{
                    "Ten built-in themes and your own image.",
                    "Hover a card to animate it. Left and right arrows change theme.",
                    "Animated background and startup logo are set separately.",
                    "The interface language is chosen at the bottom of this screen."};
                case Comparatif:return new[]{
                    "Compare your 1K, 2K, 4K and 8K measurements for the active mouse.",
                    "Each row shows the latest attempt of the session for that target.",
                    "Keep the same DPI and duration to compare."};
                case Boutons:return new[]{
                    "Press each button and scroll the wheel.",
                    "One wheel notch equals 120 units.",
                    "Space saves the result and adds it to history."};
                case Rebond:return new[]{
                    "Choose a 20, 40 or 60 ms threshold.",
                    "Make at least 20 simple spaced clicks on the same button.",
                    "An alert flags an interval shorter than or equal to the threshold.",
                    "Space finishes the test."};
                case Trace:return new[]{
                    "Draw lines or circles inside the area.",
                    "The trace lasts 10 seconds from the first movement.",
                    "Coordinates are in sensor counts. Space finishes early."};
                case Qualite:return new[]{
                    "After the countdown, keep the mouse still for 3 seconds.",
                    "Smoothing: trace a slow diagonal for 4 seconds.",
                    "Acceleration: move back and forth, first slow then faster.",
                    "Results describe behaviour and do not diagnose a fault."};
                case Lab:return new[]{
                    "Move the mouse to test: it is recognised automatically.",
                    "Press buttons and wheel to see them light up.",
                    "Click “Rename” to save a name on this PC.",
                    "“Reset” clears the counters for the displayed mouse."};
                case Ressources:return new[]{
                    "CPU load and resident memory of the Obsidian process.",
                    "One sample per second outside tests, last 60 samples shown.",
                    "Return to My PC or Mouse Lab with the top button."};
                case BilanScore:return new[]{
                    "Run the three tests with the same mouse, without unplugging it.",
                    "The score combines 50% frequency, 25% DPI and 25% double clicks.",
                    "Click a row to open the test. Ctrl + S exports the PNG card.",
                    "Progression shows complete scores saved over time."};
                case Progression:return new[]{
                    "Each point is a complete score saved at the end of a test.",
                    "The curve and figures cover the active mouse, otherwise all scores.",
                    "Scores stay on this PC until the history is cleared."};
                case ViePrivee:return new[]{
                    "The mouse is read only while the window is in the foreground.",
                    "Preferences, names, settings, history and scores stay in %LOCALAPPDATA%\\ObsidianSouris.",
                    "CSV or PNG export shares only what you choose.",
                    "Clear history erases results, scores and the session Mouse Score."};
                default:return new[]{
                    "Obsidian Mouse Lab measures your mouse offline, with no account or telemetry.",
                    "F1 opens this help on every screen. Esc closes it.",
                    "Use Tab and Shift + Tab to move through controls."};
            }
        }
        string[] AideTexte(){
            if(langue==1)return AideTexteEn();
            switch(page){
                case Menu:return new[]{
                    "Choisis un test ou lance rapidement une mesure de fréquence.",
                    "Fréquence et Score : la cible et la durée se règlent ici.",
                    "Flèches sous le décor : changer de thème. F11 : plein écran.",
                    "Les réglages de test sont mémorisés pour chaque souris reconnue."};
                case Hz:return new[]{
                    "Fais de grands cercles réguliers pendant toute la durée du test.",
                    "La cible 1K, 2K, 4K ou 8K sert seulement de comparaison.",
                    "La stabilité compte les tranches de 100 ms à ±5 % de la cible.",
                    "Survole la courbe à la fin pour lire chaque tranche."};
                case Dpi:return new[]{
                    "Choisis une distance, aligne la souris sur une règle, puis appuie sur Espace.",
                    "Déplace-la en ligne droite sur la distance choisie, sans la tourner.",
                    "Immobilise-la et appuie sur Espace pour terminer.",
                    "La référence DPI saisie sert au Mouse Score."};
                case Cps:return new[]{
                    "Le premier clic gauche dans la zone lance le chrono de 5 secondes.",
                    "Clique le plus vite possible dans la zone.",
                    "Utilise une seule souris et reste dans la fenêtre."};
                case Reaction:return new[]{
                    "Attends que la zone devienne verte, puis clique immédiatement.",
                    "Un clic avant le vert compte comme faux départ.",
                    "Le résultat est la moyenne de cinq essais."};
                case Visee:return new[]{
                    "Touche les 15 cibles le plus vite possible.",
                    "Un clic hors de la cible compte comme une erreur.",
                    "Le chrono démarre à l’apparition de la première cible."};
                case Pc:return new[]{
                    "Relevés automatiques toutes les deux secondes environ.",
                    "Un tiret ou « Indisponible » signale une mesure absente.",
                    "La température CPU dépend de Libre Hardware Monitor ou Open Hardware Monitor."};
                case Histo:return new[]{
                    "Les 100 derniers résultats et 60 scores sont enregistrés sur ce PC.",
                    "Clique sur une ligne pour copier son détail.",
                    "Exporter en CSV crée un tableau. Rapport PNG résume la session.",
                    "Importer remplace l’historique actuel par un fichier exporté."};
                case Avances:return new[]{
                    "Choisis un test avancé ; Entrée ou Démarrer lance la mesure.",
                    "Boutons et molette, doubles clics, trajectoire et qualité du capteur.",
                    "Pendant le test, l’écran passe en mode immersif ; Espace termine et enregistre."};
                case Perso:return new[]{
                    "Dix thèmes intégrés et ton image personnelle.",
                    "Survole une vignette pour l’animer. Flèches gauche et droite changent de thème.",
                    "Le fond animé et le logo au lancement se règlent séparément.",
                    "La langue de l’interface se choisit en bas de l’écran."};
                case Comparatif:return new[]{
                    "Compare tes mesures 1K, 2K, 4K et 8K pour la souris active.",
                    "Chaque ligne reprend le dernier essai de la session pour cette cible.",
                    "Garde les mêmes DPI et la même durée pour comparer."};
                case Boutons:return new[]{
                    "Appuie sur chaque bouton et fais défiler la molette.",
                    "Un cran de molette correspond à 120 unités.",
                    "Espace enregistre le résultat et l’ajoute à l’historique."};
                case Rebond:return new[]{
                    "Choisis le seuil de 20, 40 ou 60 ms.",
                    "Fais au moins 20 clics simples et espacés sur le même bouton.",
                    "Une alerte signale un intervalle inférieur ou égal au seuil.",
                    "Espace termine le test."};
                case Trace:return new[]{
                    "Dessine des lignes ou des cercles dans la zone.",
                    "Le tracé dure 10 secondes à partir du premier mouvement.",
                    "Les coordonnées sont en pas du capteur. Espace termine plus tôt."};
                case Qualite:return new[]{
                    "Après le décompte, garde la souris immobile pendant 3 secondes.",
                    "Lissage : trace une lente diagonale pendant 4 secondes.",
                    "Accélération : fais des allers-retours horizontaux, puis plus vite.",
                    "Les résultats décrivent le comportement, sans diagnostiquer une panne."};
                case Lab:return new[]{
                    "Bouge la souris à tester : elle est reconnue automatiquement.",
                    "Appuie sur les boutons et la molette pour les voir s’allumer.",
                    "Clique sur « Renommer » pour enregistrer un nom sur ce PC.",
                    "« Remettre à zéro » efface les compteurs de la souris affichée."};
                case Ressources:return new[]{
                    "Charge CPU et mémoire résidente du processus Obsidian.",
                    "Un relevé par seconde hors test, 60 derniers relevés affichés.",
                    "Retour à Mon PC ou Mouse Lab avec le bouton en haut."};
                case BilanScore:return new[]{
                    "Fais les trois tests avec la même souris, sans la débrancher.",
                    "La note combine fréquence 50 %, DPI 25 % et doubles clics 25 %.",
                    "Clique sur une ligne pour ouvrir le test. Ctrl + S exporte la carte PNG.",
                    "Progression affiche les scores complets enregistrés dans le temps."};
                case Progression:return new[]{
                    "Chaque point est un score complet enregistré à la fin d’un test.",
                    "La courbe et les chiffres concernent la souris active, sinon tous les scores.",
                    "Les scores restent sur ce PC jusqu’à l’effacement de l’historique."};
                case ViePrivee:return new[]{
                    "La souris est lue uniquement quand la fenêtre est au premier plan.",
                    "Préférences, surnoms, réglages, historique et scores restent dans %LOCALAPPDATA%\\ObsidianSouris.",
                    "Exporter en CSV ou en PNG partage ce que tu choisis.",
                    "Vider l’historique efface les résultats, les scores et le Mouse Score de session."};
                default:return new[]{
                    "Obsidian Mouse Lab mesure ta souris hors ligne, sans compte ni télémétrie.",
                    "F1 ouvre cette aide sur chaque écran. Échap la ferme.",
                    "Utilise Tab et Maj + Tab pour parcourir les commandes."};
            }
        }
        float AideParagraphe(string texte,float x,float y,float largeur,float taille,Color c){
            var police=Police(0,taille);
            string ligne="";
            foreach(string mot in (texte??"").Split(' ')){
                string essai=ligne.Length==0?mot:ligne+" "+mot;
                if(ligne.Length>0&&g.MeasureString(essai,police).Width>largeur){
                    Texte(ligne,x,y,taille,c);y+=21;ligne=mot;
                }else ligne=essai;
            }
            if(ligne.Length>0){Texte(ligne,x,y,taille,c);y+=21;}
            return y;
        }
        void Aide(){
            zones.Clear();
            using(var voile=new SolidBrush(Color.FromArgb(176,0,0,0)))g.FillRectangle(voile,-Rail,0,W,H);
            Bloc(232,112,616,476,Col(0x191a1e),21,true);
            Texte("Aide",265,154,25,blanc,2);
            Texte(TitreAide(),265,190,16,Ton,1);
            Trait(265,214,815,214,bord);
            string[] lignes=AideTexte();
            float y=246;
            for(int i=0;i<lignes.Length;i++){
                Rond(274,y-1,3,Ton);
                y=AideParagraphe(lignes[i],292,y-1,505,15,blanc)+13;
            }
            Bouton(97,"Fermer   ·   F1",265,520,172,true,42);
            Texte("Aide de l’écran courant",815,542,14,gris,0,2);
        }
    }
}
