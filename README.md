# Obsidian Mouse Lab

**[Télécharger pour Windows x64 · Download for Windows x64](https://github.com/rrrgfzzz/Obsidian-Mouse-Lab/raw/refs/heads/main/Obsidian-Windows-x64.zip)**

[Français](#français) · [English](#english) · [Guide FR](Guide-FR.txt) · [English guide](Guide-EN.txt) · [SHA-256](SHA256SUMS.txt) · [MIT](LICENSE)

Mesure la fréquence de ta souris et repère les baisses sur la courbe, tranche par tranche.  
Measure your mouse’s polling rate and see exactly where the report count drops.

![Accueil et réglages du test / Home screen and test settings](accueil.png)

## Français

Obsidian Mouse Lab fonctionne hors ligne sous **Windows 11 x64 avec .NET Framework 4.8**. L’interface est en français. L’application portable est fournie sans signature numérique. Tu peux aussi la compiler à partir du code source.

### Ton premier test à 4 000 Hz

1. Extrais le ZIP et ouvre **Obsidian.exe**. Aucune installation ni autorisation administrateur nécessaire.
2. Règle ta souris sur **4 000 Hz** dans le logiciel du fabricant. Dans Obsidian, sélectionne **4K** comme cible de comparaison. Ce bouton ne change aucun réglage matériel.
3. Choisis **5 s** pour un essai rapide ou **15 s** pour comparer plusieurs mesures. Clique sur **Lancer le test**.
4. Après le décompte, fais des cercles rapides et réguliers. Garde la fenêtre au premier plan. La mesure suit la première souris déplacée et inclut les pauses.
5. Survole le graphique pour inspecter les baisses. Dans **Historique**, utilise **Exporter en CSV** avant de quitter pour conserver tes résultats.

### Comment lire la courbe

![Bilan simulé à 4 000 Hz / Simulated 4,000 Hz result](frequence.png)

*Les captures utilisent des données simulées.* Avec 19 560 rapports en 5 secondes, la moyenne atteint **3 912 Hz**. À 4K, une tranche de 100 ms est dans la plage de ±5 % si elle contient entre 380 et 420 rapports. Ici, 49 tranches sur 50 sont dans cette plage, soit **98/100** de stabilité.

**Windows Raw Input** compte les rapports de mouvement reçus par le logiciel. La vitesse de la main, les DPI et les événements regroupés par Windows peuvent faire varier la moyenne. Pour comparer deux réglages, répète chaque essai à DPI identiques. La courbe ne mesure ni les échanges USB sur le câble ni la latence en jeu.

### Autres outils

| Menu | Ce que tu peux faire |
| --- | --- |
| Mouse Lab | Identifier ou renommer ta souris et tester les boutons et la molette en direct |
| Tests | Estimer tes DPI avec une règle, mesurer les clics par seconde, les réflexes et la précision |
| Avancés | Comparer 1K, 2K, 4K et 8K, repérer des doubles clics et observer une trajectoire |
| Mon PC | Suivre la charge, la mémoire et les températures disponibles selon les pilotes et les capteurs |
| Style | Choisir parmi six thèmes, importer un fond local et régler les animations |

**F11** bascule le plein écran. **Ctrl + 0** rétablit le format compact hors mesure. **Échap** annule un test. **Ctrl + C** copie le bilan.

Les réglages, les surnoms de souris et le chemin du fond restent dans `%LOCALAPPDATA%\ObsidianSouris`. L’historique garde les 100 derniers résultats en mémoire jusqu’à la fermeture. Le CSV contient le nom de la souris. Vérifie-le avant de le partager.

## English

Obsidian Mouse Lab runs offline on **Windows 11 x64 with .NET Framework 4.8**. The interface is in French. The [English guide](Guide-EN.txt) matches each instruction to its on-screen label. The portable executable is unsigned. You can also build it from source.

### Run your first 4,000 Hz test

1. Extract the ZIP and open **Obsidian.exe**. No installer or administrator access is required.
2. Set your mouse to **4,000 Hz** in the manufacturer’s software. Select **4K** under **Cible** in Obsidian. This sets the chart reference only.
3. Pick **5 s** for a quick check or **15 s** for repeated comparisons. Click **Lancer le test** to start.
4. After the countdown, move in fast, steady circles. Keep the window in front. The test follows the first mouse you move and includes pauses.
5. Hover over the chart to inspect individual dips. Open **Historique** and choose **Exporter en CSV** to save your results before quitting.

### Read the graph

The [simulated result](frequence.png) shows 19,560 movement reports in 5 seconds, averaging **3,912 Hz**. At 4K, a 100 ms interval falls within 5% of the target when it contains 380 to 420 reports. Here, 49 of 50 intervals qualify, giving a stability score of **98/100**.

**Windows Raw Input** provides movement reports received by the app. Hand speed, DPI and Windows event batching can affect the count. Keep DPI constant and repeat each run when comparing settings. This test cannot measure USB traffic on the wire or in-game latency.

| Menu | What you can do |
| --- | --- |
| Mouse Lab | Identify or rename a mouse and check buttons and scrolling in real time |
| Tests | Estimate DPI with a ruler, measure click speed, reaction time and accuracy |
| Avancés | Compare 1K, 2K, 4K and 8K runs, check for double clicks and plot movement |
| Mon PC | Monitor CPU and memory use, plus temperatures where drivers and sensors allow |
| Style | Choose one of six themes, import a local wallpaper and control animations |

**F11** toggles full screen. **Ctrl + 0** restores compact mode outside a test. **Esc** cancels a test. **Ctrl + C** copies the result.

Preferences, mouse nicknames and wallpaper paths stay in `%LOCALAPPDATA%\ObsidianSouris`. The last 100 results stay in memory until you quit. Review the mouse name in your CSV before sharing it.

## Compiler et tester · Build and test

Dans PowerShell à la racine du projet, lance la commande ci-dessous. Elle crée `build\Obsidian.exe`, exécute les [contrôles automatiques](Verification.cs) et produit les deux captures de démonstration.  
Run the following command in PowerShell from the project root. It builds `build\Obsidian.exe`, runs the [automated checks](Verification.cs) and renders the two demo screenshots.

```powershell
.\build.cmd test
```

Pour compiler uniquement l’application, lance `.\build.cmd`. Aucun paquet NuGet requis.  
To build just the app, run `.\build.cmd`. No NuGet packages are required.

## Contribuer · Contribute

[Signaler un problème · Report an issue](https://github.com/rrrgfzzz/Obsidian-Mouse-Lab/issues)

Indique ta version de Windows, la souris, la connexion, la cible et les étapes pour reproduire le problème. Masque les informations personnelles sur tes captures.  
Include your Windows version, mouse model, connection type, target rate and steps to reproduce the issue. Hide personal information in screenshots.

## Licence · License

La [licence MIT](LICENSE) autorise l’utilisation, la modification et la redistribution, y compris à des fins commerciales. Conserve la mention de copyright et le texte de la licence.  
The [MIT license](LICENSE) allows use, modification and redistribution, including commercial use. Keep the copyright and license notices with your copies.
