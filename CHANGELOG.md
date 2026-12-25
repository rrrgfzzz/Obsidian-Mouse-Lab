# Notes de version · Release notes

## 2.0.0 — 25 décembre 2026 · December 25, 2026

Cette mise à jour transforme Obsidian Mouse Lab en un outil de suivi complet : Mouse Score, historique conservé sur le PC, progression, qualité du capteur, mode test immersif, interface anglaise et dix thèmes. Elle reste portable, hors ligne, sans installation ni droits administrateur.  
This update turns Obsidian Mouse Lab into a complete tracking tool: Mouse Score, history saved on the PC, progress, sensor quality, immersive test mode, an English interface and ten themes. It stays portable, offline and needs no installation or administrator rights.

### Français

#### Ajouté

- **Mouse Score** : une note sur 100 qui combine la fréquence de polling (50 %), la fidélité des DPI réels (25 %) et la propreté des doubles clics (25 %). La carte PNG s’exporte avec **Ctrl + S**, même avec un bilan partiel.
- **Historique conservé sur le PC** : les 100 derniers résultats et les 60 derniers scores complets restent après la fermeture. Export et import en fichier texte Obsidian, export CSV, rapport de session PNG et page **Vie privée** pour tout effacer.
- **Progression** : dernier score, meilleur score, moyenne des cinq derniers, évolution et courbe, pour la souris active ou pour toutes les souris enregistrées.
- **Qualité du capteur** : un test de 12 secondes mesure le tremblement au repos, la régularité du tracé en diagonale lente et le gain de vitesse entre allers-retours lents et rapides. Les indications décrivent le comportement, sans diagnostiquer une panne.
- **Mode test immersif** : dès qu’un test démarre (tests rapides, tests avancés ou qualité), la barre latérale, l’en-tête et les cartes disparaissent. Le grand chiffre, le chrono, la cible et une courbe large occupent la fenêtre sur le décor du thème, teinté selon le test. Le résultat s’affiche dans une grande carte avec **Copier**, **Recommencer**, **Retour**, et **Mouse Score**, **Comparer** ou **DPI de réf.** selon le test.
- **Interface anglaise** : choisis Français ou English dans **Style**. L’aide F1 et les exports suivent la langue choisie ; les deux guides sont fournis séparément en français et en anglais.
- **Aide F1** contextuelle sur chaque écran, en français et en anglais.
- **Réglages mémorisés par souris** : cible de fréquence, distance DPI, DPI de référence, seuil de doubles clics et surnom sont rappelés pour chaque souris reconnue.
- **Quatre nouveaux thèmes** : Sabre, Ange, Cristal et Éclat portent le total à dix thèmes, avec une galerie dédiée dans **Style**.

#### Amélioré

- **Accueil repensé en bento** : grande carte Fréquence avec réglages et tracé d’onde, carte Mouse Score agrandie, puis quatre tuiles pour DPI, clic, réflexes et précision.
- **Fenêtre plus spacieuse** : format initial jusqu’à 1320 × 756 pixels et format compact 920 × 527 pixels avec **Ctrl + 0** ou **Réduire le menu**.
- **Fluidité** : fonds du menu mis en cache et recopiés sans mélange, rendu plus rapide au survol et au changement d’onglet. En test, le décor immersif est composé une seule fois puis réutilisé (environ 11 à 13 ms par image en 1320 × 756 et 22 à 27 ms en 1920 × 1080 sur le PC de développement, mesure indicative hors fenêtre réelle).
- **Courbe et résultats** : courbe large lisible, survol des tranches de 100 ms, statistiques séparées et repères de tolérance ±5 %.
- **Barre latérale** : icônes agrandies, onglet actif en pastille et barre plus large.
- **Partage plus sûr** : le nom de la souris est masqué par défaut dans les cartes et le rapport PNG ; le CSV reste protégé contre les formules ; les anciens historiques OBSH1 restent lisibles.
- **Mesure des autres souris** : le test suit la première souris déplacée et ignore les rapports des autres périphériques.
- **133 contrôles automatiques** couvrent l’interface, la langue, le mode immersif, l’historique, le Mouse Score et la qualité du capteur.

#### Corrigé

- Latence au survol des onglets et des cartes de l’accueil, et images saccadées sur les thèmes animés.
- Migration des anciennes préférences : une fenêtre compacte 920 × 532 est rouverte une fois au format spacieux, et les préférences françaises à 14 lignes restent en français.
- Espacement du détail des boutons de la souris en français et en anglais.
- Cibles du test Précision et zone de clic des tests Clic, Réflexes et Précision alignées sur la carte immersive.

#### Mise à jour

Remplace l’ancien dossier par le nouveau ZIP et ouvre **Obsidian.exe**. Tes réglages et ton historique restent dans `%LOCALAPPDATA%\ObsidianSouris`. L’archive contient `Obsidian.exe`, `Guide-FR.txt`, `Guide-EN.txt`, `LICENSE` et `SHA256SUMS.txt` ; l’empreinte du ZIP est dans `SHA256SUMS.txt` à la racine du dépôt.

### English

#### Added

- **Mouse Score**: a score out of 100 that combines polling rate stability (50%), real DPI fidelity (25%) and double-click cleanliness (25%). Export the PNG card with **Ctrl + S**, even with a partial result.
- **History saved on the PC**: the last 100 results and 60 complete scores remain after you quit. Export and import with an Obsidian text file, CSV export, a PNG session report and a **Privacy** page to clear everything.
- **Progress**: latest score, best score, average of the last five, change and chart, for the active mouse or for all saved mice.
- **Sensor quality**: a 12-second test measures rest tremor, slow-diagonal regularity and speed gain between slow and fast back-and-forth moves. The results describe behaviour and do not diagnose a fault.
- **Immersive test mode**: as soon as a test starts (quick tests, advanced tests or quality), the sidebar, header and cards disappear. The large figure, timer, target and a wide chart fill the window over the theme background, tinted for the test. The result appears in a large card with **Copy**, **Restart**, **Back**, plus **Mouse Score**, **Compare** or **Ref. DPI** where relevant.
- **English interface**: pick Français or English in **Style**. F1 help and exports follow the chosen language; separate French and English guides are included.
- **Contextual F1 help** on every screen, in French and English.
- **Per-mouse settings**: frequency target, DPI distance, reference DPI, double-click threshold and nickname are restored for each recognised mouse.
- **Four new themes**: Sabre, Ange, Cristal and Éclat bring the total to ten themes, with a dedicated gallery in **Style**.

#### Improved

- **Bento home screen**: a large Fréquence card with settings and a pulse trace, an enlarged Mouse Score card, then four tiles for DPI, click, reaction and accuracy.
- **Roomier window**: initial format up to 1320 × 756 pixels and a compact 920 × 527 format with **Ctrl + 0** or **Shrink menu**.
- **Smoother rendering**: menu backgrounds are cached and copied without blending, so hovering tabs and cards is faster. During a test, the immersive background is built once and reused (about 11 to 13 ms per frame at 1320 × 756 and 22 to 27 ms at 1920 × 1080 on the development PC; indicative offscreen measurement).
- **Chart and results**: a wide, readable chart with 100 ms slice hover, separate statistics and ±5% tolerance markers.
- **Sidebar**: larger icons, an active tab pill and a wider bar.
- **Safer sharing**: the mouse name is hidden by default in PNG cards and reports; CSV output is protected against formulas; older OBSH1 histories remain readable.
- **Other mice**: the test follows the first mouse you move and ignores reports from other devices.
- **133 automated checks** cover the interface, language, immersive mode, history, Mouse Score and sensor quality.

#### Fixed

- Hover latency on home tabs and cards, and stuttering frames on animated themes.
- Preference migration: an old 920 × 532 compact window is reopened once in the spacious format, and 14-line French preferences stay in French.
- Spacing in the mouse button detail text in French and English.
- Accuracy targets and the click zone of the Click, Reaction and Accuracy tests now match the immersive card.

#### Updating

Replace the old folder with the new ZIP and open **Obsidian.exe**. Your settings and history stay in `%LOCALAPPDATA%\ObsidianSouris`. The archive contains `Obsidian.exe`, `Guide-FR.txt`, `Guide-EN.txt`, `LICENSE` and `SHA256SUMS.txt`; the ZIP fingerprint is in `SHA256SUMS.txt` at the repository root.
