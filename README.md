# ACRally-VR

🇫🇷 [Français](#français) · 🇬🇧 [English](#english)

> ⚠️ **En développement / Work in progress.** Premières versions de test : le lancement en VR est en cours de mise au point.
> Early test builds: VR launch is being fine-tuned.

---

## Français

**Jouez à Assetto Corsa Rally en VR en un clic, sans tutoriel.**

La VR officielle d'Assetto Corsa Rally n'est pas encore sortie. On peut déjà y jouer avec le mod [UEVR](https://github.com/praydog/UEVR), mais l'installation demande de suivre un long tuto. ACRally-VR fait tout à votre place :

1. trouve le jeu dans Steam ;
2. détecte votre casque et la façon dont il est relié au PC ;
3. télécharge UEVR ;
4. installe les bons réglages ;
5. lance le jeu en VR.

### Casques compatibles

| Casque | Branchement | État |
|---|---|---|
| **Meta Quest 3** | Câble Link, Virtual Desktop | ✅ Testé |
| Meta Quest 3 | Air Link, Steam Link | 🟡 Non testé (même logiciel que le câble / SteamVR) |
| Meta Quest 2, 3S, Pro | Câble Link, Air Link, Virtual Desktop, Steam Link | 🟡 Non testé (fonctionnement identique au Quest 3) |
| Pico 4 / Neo | Virtual Desktop | 🟡 Non testé |
| Pico 4 / Neo | Pico Connect | 🟡 Non testé |
| Valve Index, HTC Vive, Bigscreen Beyond… | SteamVR | 🟡 Non testé |
| Pimax | Pimax Play ou SteamVR | 🟡 Non testé |

> 🙏 **Vous avez un autre casque ?** Votre retour est précieux : l'auteur n'a qu'un Quest 3 pour tester.
> Dites-nous si ça marche (ou pas) via ce [formulaire de retour](../../issues/new?template=retour-casque.md).

### Utilisation

1. Téléchargez `ACRally-VR.exe` (page *Releases*, bientôt).
2. Connectez votre casque au PC.
3. Lancez `ACRally-VR.exe` et cliquez sur **Jouer en VR**.

Rien à installer : le programme fonctionne avec Windows 10 et 11 tels quels.

### Important

- **VR en solo uniquement.** N'injectez pas la VR en multijoueur.
- **Antivirus** : UEVR « se greffe » au jeu, et les antivirus le prennent parfois à tort pour un virus. Si c'est le cas, ACRally-VR explique comment l'autoriser.
- Avant de jouer, **désactivez le HDR et la génération d'images (Frame Generation)** dans les options du jeu. ACRally-VR essaie de les couper automatiquement.
- ACRally-VR n'est pas un produit officiel de Supernova Games, 505 Games ou Kunos Simulazioni.
- UEVR appartient à praydog. ACRally-VR ne contient pas UEVR, il le télécharge depuis sa page officielle.

---

## English

**Play Assetto Corsa Rally in VR with one click, no tutorial needed.**

Assetto Corsa Rally does not have official VR yet. You can already play it with the [UEVR](https://github.com/praydog/UEVR) mod, but the setup means following a long tutorial. ACRally-VR does it for you:

1. finds the game in Steam;
2. detects your headset and how it is connected to the PC;
3. downloads UEVR;
4. applies the right settings;
5. launches the game in VR.

### Compatible headsets

| Headset | Connection | Status |
|---|---|---|
| **Meta Quest 3** | Link cable, Virtual Desktop | ✅ Tested |
| Meta Quest 3 | Air Link, Steam Link | 🟡 Untested (same software as cable / SteamVR) |
| Meta Quest 2, 3S, Pro | Link cable, Air Link, Virtual Desktop, Steam Link | 🟡 Untested (works the same as Quest 3) |
| Pico 4 / Neo | Virtual Desktop | 🟡 Untested |
| Pico 4 / Neo | Pico Connect | 🟡 Untested |
| Valve Index, HTC Vive, Bigscreen Beyond… | SteamVR | 🟡 Untested |
| Pimax | Pimax Play or SteamVR | 🟡 Untested |

> 🙏 **Got another headset?** Your feedback matters: the author only has a Quest 3 to test with.
> Tell us whether it works (or not) using this [feedback form](../../issues/new?template=retour-casque.md).

### How to use

1. Download `ACRally-VR.exe` (*Releases* page, coming soon).
2. Connect your headset to the PC.
3. Run `ACRally-VR.exe` and click **Jouer en VR** (Play in VR).

Nothing to install: works on Windows 10 and 11 out of the box.

### Important

- **Single-player VR only.** Do not inject VR in multiplayer.
- **Antivirus**: UEVR hooks into the game, so antivirus software sometimes flags it by mistake. If that happens, ACRally-VR explains how to allow it.
- Before playing, **turn off HDR and Frame Generation** in the game settings. ACRally-VR tries to disable them automatically.
- ACRally-VR is not an official product of Supernova Games, 505 Games or Kunos Simulazioni.
- UEVR belongs to praydog. ACRally-VR does not include UEVR; it downloads it from its official page.

---

## Licence / License

© 2026 nanssou26 — tous droits réservés / all rights reserved. Voir / see [LICENSE](LICENSE).

🇫🇷 Utilisation gratuite à titre personnel. Copie, modification ou redistribution interdites sans accord écrit.
🇬🇧 Free for personal use. Copying, modifying or redistributing requires written permission.

## Crédits / Credits

- Réalisation / Made by: **nanssou26**
- Photo de fond / Background photo: capture d'écran du jeu par / in-game screenshot by nanssou26
- [UEVR](https://github.com/praydog/UEVR) by praydog (téléchargé, non inclus / downloaded, not included)
- [Chihuahua](https://github.com/keton/chihuahua) by keton (MIT): inspiration for automatic injection
- « Assetto Corsa Rally », son logo et ses images appartiennent à leurs propriétaires. Outil non officiel. /
  "Assetto Corsa Rally", its logo and images belong to their owners. Unofficial tool.
