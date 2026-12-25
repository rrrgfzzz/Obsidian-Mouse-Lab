# Obsidian Mouse Lab

**Mouse Score · Windows x64**

**[Télécharger pour Windows x64 · Download for Windows x64](https://github.com/rrrgfzzz/Obsidian-Mouse-Lab/raw/refs/heads/main/Obsidian-Mouse-Score-Windows-x64.zip)**

`Obsidian-Mouse-Score-Windows-x64.zip` contient l’application portable. Pour la compiler depuis les sources, voir [Compiler et tester](#compiler-et-tester--build-and-test).

The portable app comes in `Obsidian-Mouse-Score-Windows-x64.zip`. Build instructions are below.

[Français](#français) · [English](#english) · [Guide FR](Guide-FR.txt) · [English guide](Guide-EN.txt) · [Nouveautés 2.0 / What’s new in 2.0](CHANGELOG.md) · [SHA-256](SHA256SUMS.txt) · [MIT](LICENSE)

Mesure la fréquence de ta souris et repère les baisses sur la courbe, tranche par tranche.  
Measure your mouse’s polling rate and see exactly where the report count drops.

![Accueil et réglages du test / Home screen and test settings](accueil.png)

*Session simulée · Simulated session*

## Français

Obsidian Mouse Lab fonctionne hors ligne sous **Windows 11 x64 avec .NET Framework 4.8**. L’interface est en français ou en anglais, au choix dans **Style**. L’application portable est fournie sans signature numérique. Tu peux aussi la compiler à partir du code source.

### Ton premier test à 4 000 Hz

1. Extrais le ZIP et ouvre **Obsidian.exe**. Aucune installation ni autorisation administrateur nécessaire.
2. Règle ta souris sur **4 000 Hz** dans le logiciel du fabricant. Dans Obsidian, sélectionne **4K** comme cible de comparaison. Ce bouton ne change aucun réglage matériel.
3. Choisis **5 s** pour un essai rapide ou **15 s** pour comparer plusieurs mesures. Clique sur **Lancer le test**.
4. Après le décompte, fais des cercles rapides et réguliers. Le test passe en mode immersif : la barre de gauche et l’en-tête s’effacent, le grand taux en direct, le chrono et la courbe large occupent la fenêtre. Garde la fenêtre au premier plan. La mesure suit la première souris déplacée et inclut les pauses.
5. Survole le graphique pour inspecter les baisses. La grande carte de résultat propose **Copier**, **Recommencer**, **Retour aux tests**, **Mouse Score** et **Comparer**. Dans **Historique**, retrouve tes 100 derniers résultats, même après la fermeture, et utilise **Exporter en CSV**, **Exporter** ou **Rapport PNG** pour les partager.
6. Appuie sur **F1** en dehors d’un test pour afficher l’aide de l’écran courant.

### Mode test immersif

![Mesure de fréquence en mode immersif / Immersive polling rate test](immersif.png)

*Mesure en direct · Live run — capture simulée*

Dès qu’un test démarre — les cinq tests rapides, les tests avancés ou la qualité du capteur — la barre latérale, l’en-tête et les cartes disparaissent. Le test occupe toute la fenêtre sur le décor du thème, assombri et teinté selon le test. Le grand chiffre, le chrono, la cible et une courbe large restent lisibles. En bas, seuls les raccourcis utiles sont rappelés : **Échap** annule ; **Espace** termine aussi les tests DPI, avancés et qualité. À la fin, le résultat s’affiche dans une grande carte avec **Copier**, **Recommencer** et **Retour** ; **Mouse Score**, **Comparer** ou **DPI de réf.** s’ajoutent quand ils s’appliquent. **Échap** ferme le résultat et revient aux tests, ou à la liste **Avancés** pour un test avancé ou la qualité. Le décor reste fixe pendant la mesure pour rester fluide.

### Comment lire la courbe

![Bilan simulé à 4 000 Hz / Simulated 4,000 Hz result](frequence.png)

*Les captures utilisent des données simulées.* Avec 19 560 rapports en 5 secondes, la moyenne atteint **3 912 Hz**. À 4K, une tranche de 100 ms est dans la plage de ±5 % si elle contient entre 380 et 420 rapports. Ici, 49 tranches sur 50 sont dans cette plage, soit **98/100** de stabilité.

**Windows Raw Input** compte les rapports de mouvement reçus par le logiciel. La vitesse de la main, les DPI et les événements regroupés par Windows peuvent faire varier la moyenne. Pour comparer deux réglages, répète chaque essai à DPI identiques. La courbe ne mesure ni les échanges USB sur le câble ni la latence en jeu.

### Mouse Score

![Mouse Score simulé](score.png)

Dans « Score », fais les trois tests avec la même souris, sans la débrancher. La note sur 100 reprend le dernier essai de chaque test de la session.

1. Fréquence (50 %). Mesure la part des tranches de 100 ms à ±5 % de la cible.
2. DPI réels (25 %). Saisis les DPI réglés dans le logiciel de ta souris. Mesure un trajet horizontal, idéalement de 20 cm. La fidélité vaut 100 moins l’écart relatif en pourcentage, avec un minimum de zéro.
3. Doubles clics (25 %). Fais au moins 20 clics simples et espacés sur le même bouton. Termine avec Espace. Le calcul utilise la part des intervalles sans alerte. Conserve le même seuil pour comparer tes essais.

La note dépend du geste et des réglages. Elle ne diagnostique pas une panne. Dans « Score », Ctrl + S exporte une carte PNG, même avec un bilan partiel. Le nom est masqué par défaut dans ce PNG. « Vie privée » permet de vider l’historique enregistré et le score sans supprimer les fichiers exportés.

### Progresser et partager

![Progression des scores simulée](progression.png)

Chaque fois que les trois tests forment un score complet, le score est ajouté à **Progression** (un score identique au précédent n’est pas ajouté deux fois) : dernier score, meilleur score, moyenne des cinq derniers, évolution et courbe. La page suit la souris active ; sans souris reconnue, elle montre tous les scores enregistrés. Les 60 derniers scores complets restent sur ce PC avec l’historique.

![Rapport de session simulé](rapport.png)

Dans **Historique**, **Rapport PNG** crée une image de synthèse de la session (date, tests, résultats, détails), avec le nom masqué par défaut et **Afficher le nom** pour l’inclure. **Exporter** et **Importer** échangent l’historique complet — résultats et scores — avec un fichier texte Obsidian. L’import demande confirmation avant de remplacer l’historique actuel. Dans **Avancés → Qualité du capteur**, un test de 12 secondes lancé à la fin du décompte mesure le tremblement au repos, la régularité du tracé lent et le gain de vitesse entre allers-retours lents et rapides ; ces indications décrivent le comportement et ne diagnostiquent pas une panne.

![Résultat du test Qualité du capteur / Sensor quality test result](qualite.png)

*Qualité du capteur — capture simulée · Sensor quality — simulated capture*

### Autres outils

| Menu | Ce que tu peux faire |
| --- | --- |
| Mouse Lab | Identifier ou renommer ta souris et tester les boutons et la molette en direct |
| Tests | Estimer tes DPI avec une règle, mesurer les clics par seconde, les réflexes et la précision |
| Avancés | Comparer 1K, 2K, 4K et 8K, tester les doubles clics, observer une trajectoire et mesurer la qualité du capteur |
| Mon PC | Suivre la charge, la mémoire et les températures disponibles selon les pilotes et les capteurs |
| Style | Choisir parmi dix thèmes, importer un fond local, régler les animations et choisir la langue de l’interface |

![Dix thèmes intégrés, dont Sabre, Ange, Cristal et Éclat / Ten built-in themes](style.png)

*Galerie de thèmes · Theme gallery — captures simulées*

**F1** affiche l’aide de l’écran courant hors test. **F11** bascule le plein écran. **Ctrl + 0** rétablit le format compact hors mesure. **Échap** annule un test en cours et ferme le résultat immersif. **Ctrl + C** copie le bilan.

L’application s’ouvre dans une fenêtre spacieuse adaptée à l’écran, jusqu’à environ 1320 × 756 pixels. Le bouton **Réduire le menu** en haut de l’accueil fait la même chose que **Ctrl + 0** : il revient au format compact d’environ 920 × 527 pixels. La barre de gauche plus large regroupe les tests par icônes ; l’accueil « Tests & scores » présente les réglages de fréquence dans une grande carte teintée avec un tracé d’onde, la carte Mouse Score agrandie à droite et quatre tuiles de tests rapides en bas. Le fond du menu est mis en cache et rééchantillonné avec un filtre rapide : le survol des onglets et des cartes est nettement plus réactif (l’accueil reste généralement sous 20 ms par image en 1320 × 756 ; la page Style et le thème Obsidian animé restent plus lourds). En test, le mode immersif compose le décor et son voile coloré une fois dans `fondImmersif`, puis le recopie sans mélange alpha : sur ce PC, une image complète du mode immersif prend environ 11 à 13 ms en 1320 × 756 et 22 à 27 ms en 1920 × 1080 (mesure indicative hors fenêtre réelle).

Les réglages, les surnoms de souris, le chemin du fond et l’historique restent dans `%LOCALAPPDATA%\ObsidianSouris`. La cible de fréquence, la distance DPI, les DPI de référence et le seuil de doubles clics sont mémorisés pour chaque souris reconnue et rappelés quand elle redevient active. L’historique garde les 100 derniers résultats et les 60 derniers scores complets sur ce PC, même après la fermeture, jusqu’à leur effacement. Le CSV contient toujours le nom de la souris ; le rapport PNG et la carte PNG ne l’incluent que si tu affiches le nom. Vérifie-les avant de les partager.

## English

Obsidian Mouse Lab runs offline on **Windows 11 x64 with .NET Framework 4.8**. The interface is available in French and English; switch it in **Style → Interface language**. The [English guide](Guide-EN.txt) explains each test and command. The portable executable is unsigned. You can also build it from source.

### Run your first 4,000 Hz test

1. Extract the ZIP and open **Obsidian.exe**. No installer or administrator access is required.
2. Set your mouse to **4,000 Hz** in the manufacturer’s software. Select **4K** under **Target** in Obsidian. This sets the chart reference only.
3. Pick **5 s** for a quick check or **15 s** for repeated comparisons. Click **Start the test** to start.
4. After the countdown, move in fast, steady circles. The test switches to immersive mode: the left bar and header disappear, and the large live rate, timer and wide chart fill the window. Keep the window in front. The test follows the first mouse you move and includes pauses.
5. Hover over the chart to inspect individual dips. The large result card offers **Copy**, **Restart**, **Back to tests**, **Mouse Score** and **Compare**. Open **History** to find your last 100 results, even after quitting, and choose **Export CSV**, **Export** or **PNG report** to share them.
6. Press **F1** outside a test to open help for the current screen.

### Immersive test mode

![Live polling rate test in immersive mode](immersif.png)

*Live run — simulated capture*

As soon as a test starts — the five quick tests, advanced tests or sensor quality — the sidebar, header and cards disappear. The test fills the window over the theme background, darkened and tinted for the test. The large figure, timer, target and a wide chart stay easy to read. At the bottom, only useful shortcuts remain: **Esc** cancels; **Space** also ends DPI, advanced and quality tests. At the end, the result appears in a large card with **Copy**, **Restart** and **Back**; **Mouse Score**, **Compare** or **Ref. DPI** appear where relevant. **Esc** closes the result and returns to the tests, or to the **Advanced** list for an advanced test or sensor quality. The background stays still during the run to keep it smooth.

### Read the graph

The [simulated result](frequence.png) shows 19,560 movement reports in 5 seconds, averaging **3,912 Hz**. At 4K, a 100 ms interval falls within 5% of the target when it contains 380 to 420 reports. Here, 49 of 50 intervals qualify, giving a stability score of **98/100**.

**Windows Raw Input** provides movement reports received by the app. Hand speed, DPI and Windows event batching can affect the count. Keep DPI constant and repeat each run when comparing settings. This test cannot measure USB traffic on the wire or in-game latency.

### Mouse Score

Open Score and use the same mouse for all three tests without unplugging it. The score uses the latest result for each test in this session.

1. Frequency (50%) uses the share of 100 ms intervals within 5% of the target.
2. Real DPI (25%) requires the DPI set in your mouse software. Enter this value and measure a straight horizontal movement, ideally 20 cm. Fidelity is 100 minus the absolute percentage error, with a minimum of zero.
3. Double clicks (25%) requires at least 20 spaced single clicks on the same button. Press Space to finish. The score uses the percentage of intervals without an alert. Keep the same threshold when comparing runs.

Hand motion and settings influence the score. It cannot diagnose a fault. Press Ctrl + S in Score to export a PNG, even if some results are missing. The PNG hides the name by default. Privacy lets you clear the saved history and the score while keeping files you already exported.

### Track progress and share

Every time the three tests form a complete score, it is added to **Progression** (an identical score is not added twice): latest score, best score, average of the last five, change and chart. The page follows the active mouse, or shows all saved scores when no mouse is recognised. The last 60 complete scores stay on this PC with the history.

In **History**, **PNG report** creates a session summary image (date, tests, results, details) with the mouse name hidden by default; **Show name** includes it. **Export** and **Import** exchange the full history — results and scores — as an Obsidian text file. Import asks for confirmation before replacing the current history. Under **Advanced → Sensor quality**, a 12-second test that starts at the end of the countdown measures rest tremor, slow-path regularity and speed gain between slow and fast back-and-forth moves; these indications describe behaviour and do not diagnose a fault. See the [simulated sensor quality capture](qualite.png).

| Menu | What you can do |
| --- | --- |
| Mouse Lab | Identify or rename a mouse and check buttons and scrolling in real time |
| Tests | Estimate DPI with a ruler, measure click speed, reaction time and accuracy |
| Advanced | Compare 1K, 2K, 4K and 8K runs, check double clicks, plot movement and measure sensor quality |
| My PC | Monitor CPU and memory use, plus temperatures where drivers and sensors allow |
| Style | Choose one of ten themes, import a local wallpaper, control animations and pick the interface language |

**F1** opens the help for the current screen outside a test. **F11** toggles full screen. **Ctrl + 0** restores compact mode outside a test. **Esc** cancels a running test and closes the immersive result. **Ctrl + C** copies the result.

The app opens in a spacious window suited to the screen, up to about 1320 × 756 pixels. The **Shrink menu** button at the top of the home screen does the same as **Ctrl + 0** and returns to the compact format of about 920 × 527 pixels. The wider left bar groups tests with larger icons; the “Tests & scores” home screen shows the frequency controls in a large tinted card with a pulse trace, an enlarged Mouse Score card on the right and four quick test tiles below. The menu background is cached and resampled with a fast filter, so hovering tabs and cards is much more responsive (the home screen usually stays under 20 ms per frame at 1320 × 756; the Style page and the animated Obsidian theme remain heavier). During a test, immersive mode builds the background and its tinted veil once in `fondImmersif`, then copies it without alpha blending: on this PC, a full immersive frame takes about 11 to 13 ms at 1320 × 756 and 22 to 27 ms at 1920 × 1080 (indicative offscreen measurement).

Preferences, mouse nicknames, wallpaper paths and history stay in `%LOCALAPPDATA%\ObsidianSouris`. The frequency target, DPI distance, reference DPI and double-click threshold are saved for each recognised mouse and restored when it becomes active again. The history keeps the last 100 results and 60 complete scores on this PC until you clear them. CSV always includes the mouse name; the PNG report and PNG card include it only when you show the name. Check them before sharing.

## Compiler et tester · Build and test

Dans PowerShell à la racine du projet, lance la commande ci-dessous. Elle crée `build\Obsidian.exe`, exécute les [contrôles automatiques](Verification.cs) et produit les captures de démonstration.  
Run the following command in PowerShell from the project root. It builds `build\Obsidian.exe`, runs the [automated checks](Verification.cs) and renders the demo screenshots.

```powershell
.\build.cmd test
```

Pour compiler uniquement l’application, lance `.\build.cmd`. Aucun paquet NuGet requis.  
To build just the app, run `.\build.cmd`. No NuGet packages are required.

Avec PowerShell sous Windows, `.\release.ps1` compile, teste et crée le ZIP portable et ses empreintes SHA-256 dans `build`. Le script copie aussi le ZIP à la racine du dépôt, `Obsidian-Mouse-Score-Windows-x64.zip`, et met à jour `SHA256SUMS.txt`. L’option `-CertThumbprint` permet au mainteneur de signer le programme avec un certificat de signature de code déjà installé dans son magasin personnel. Sans cette option, le programme reste non signé. Le workflow GitHub Actions produit une archive de test sans publication automatique.

Pour publier une version, lance `.\release.ps1`, crée un tag Git (par exemple `v2.0.0`), pousse le commit et le tag, puis crée la release GitHub avec la section correspondante de `CHANGELOG.md` et les fichiers `Obsidian-Mouse-Score-Windows-x64.zip` et `SHA256SUMS.txt`.

Run `.\release.ps1` in Windows PowerShell to build, test and package the portable ZIP with SHA-256 checksums in `build`. The script also copies the ZIP to the repository root as `Obsidian-Mouse-Score-Windows-x64.zip` and updates `SHA256SUMS.txt`. Maintainers can pass `-CertThumbprint` to sign with an existing code signing certificate in their personal store. The default build is unsigned. GitHub Actions creates a test artifact without publishing a release.

To publish a release, run `.\release.ps1`, create a Git tag (for example `v2.0.0`), push the commit and tag, then create the GitHub release with the matching `CHANGELOG.md` section and the `Obsidian-Mouse-Score-Windows-x64.zip` and `SHA256SUMS.txt` files.

## Contribuer · Contribute

[Signaler un problème · Report an issue](https://github.com/rrrgfzzz/Obsidian-Mouse-Lab/issues)

Indique ta version de Windows, la souris, la connexion, la cible et les étapes pour reproduire le problème. Masque les informations personnelles sur tes captures.  
Include your Windows version, mouse model, connection type, target rate and steps to reproduce the issue. Hide personal information in screenshots.

## Licence · License

La [licence MIT](LICENSE) autorise l’utilisation, la modification et la redistribution, y compris à des fins commerciales. Conserve la mention de copyright et le texte de la licence.  
The [MIT license](LICENSE) allows use, modification and redistribution, including commercial use. Keep the copyright and license notices with your copies.
