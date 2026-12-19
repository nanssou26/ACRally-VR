using System;
using System.Collections.Generic;
using System.Globalization;

namespace ACRallyVR.Core
{
    /// <summary>
    /// Tous les textes affichés au joueur, en 5 langues (ordre : FR, EN, ES, IT, DE).
    /// Le journal (journal.txt) reste en français.
    /// </summary>
    public static class Strings
    {
        public static readonly string[] Codes = { "fr", "en", "es", "it", "de" };
        public static readonly string[] Names = { "Français", "English", "Español", "Italiano", "Deutsch" };

        /// <summary>Langue active (index dans Codes). Français par défaut.</summary>
        public static int Lang { get; set; }

        /// <summary>Index d'un code langue (« de », « DE »…), ou -1.</summary>
        public static int IndexOf(string code)
        {
            if (string.IsNullOrEmpty(code)) return -1;
            return Array.FindIndex(Codes, c => c.Equals(code.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>Langue de Windows si elle est disponible, sinon anglais.</summary>
        public static int FromCulture(CultureInfo culture)
        {
            var i = IndexOf(culture?.TwoLetterISOLanguageName);
            return i >= 0 ? i : 1;
        }

        public static string T(string key) => Get(key, Lang);

        public static string F(string key, params object[] args) => string.Format(Get(key, Lang), args);

        public static string Get(string key, int lang)
        {
            if (!Table.TryGetValue(key, out var t)) return key;
            return lang >= 0 && lang < t.Length && !string.IsNullOrEmpty(t[lang]) ? t[lang] : t[0];
        }

        public static IEnumerable<string> Keys => Table.Keys;

        static readonly Dictionary<string, string[]> Table = new Dictionary<string, string[]>
        {
            // ---------- Fenêtre ----------
            ["subtitle"] = new[] {
                "Assetto Corsa Rally en réalité virtuelle",
                "Assetto Corsa Rally in virtual reality",
                "Assetto Corsa Rally en realidad virtual",
                "Assetto Corsa Rally in realtà virtuale",
                "Assetto Corsa Rally in virtueller Realität" },
            ["caption.game"] = new[] { "JEU", "GAME", "JUEGO", "GIOCO", "SPIEL" },
            ["caption.headset"] = new[] { "CASQUE", "HEADSET", "VISOR", "VISORE", "HEADSET" },
            ["caption.settings"] = new[] { "RÉGLAGES", "SETTINGS", "AJUSTES", "IMPOSTAZIONI", "EINSTELLUNGEN" },
            ["vrmode"] = new[] { "Mode VR", "VR mode", "Modo VR", "Modalità VR", "VR-Modus" },
            ["openxr"] = new[] {
                "OpenXR (recommandé)", "OpenXR (recommended)", "OpenXR (recomendado)",
                "OpenXR (consigliato)", "OpenXR (empfohlen)" },
            ["recenter"] = new[] { "Recentrer la vue", "Recenter view", "Recentrar la vista", "Ricentra la vista", "Ansicht zentrieren" },
            ["key.none"] = new[] { "Aucune", "None", "Ninguna", "Nessuno", "Keine" },
            ["key.num0"] = new[] { "Pavé num. 0", "Numpad 0", "Teclado num. 0", "Tastierino 0", "Ziffernblock 0" },
            ["key.num5"] = new[] { "Pavé num. 5", "Numpad 5", "Teclado num. 5", "Tastierino 5", "Ziffernblock 5" },
            ["key.home"] = new[] { "Début (Home)", "Home", "Inicio (Home)", "Home", "Pos1 (Home)" },
            ["key.end"] = new[] { "Fin (End)", "End", "Fin (End)", "Fine (End)", "Ende (End)" },
            ["key.pause"] = new[] { "Pause", "Pause", "Pausa", "Pausa", "Pause" },
            ["preset"] = new[] {
                "Qualité graphique VR", "VR graphics quality", "Calidad gráfica VR", "Qualità grafica VR", "VR-Grafikqualität" },
            ["preset.mine"] = new[] {
                "Mes réglages du jeu", "My game settings", "Mis ajustes del juego", "Le mie impostazioni", "Meine Spieleinstellungen" },
            ["preset.low"] = new[] { "Petite config", "Low-end PC", "PC modesto", "PC base", "Schwacher PC" },
            ["preset.medium"] = new[] { "Config moyenne", "Mid-range PC", "PC medio", "PC medio", "Mittlerer PC" },
            ["preset.high"] = new[] { "Grosse config", "High-end PC", "PC potente", "PC potente", "Starker PC" },
            ["wheel.button"] = new[] {
                "Bouton du volant…", "Wheel button…", "Botón del volante…", "Pulsante del volante…", "Lenkradtaste…" },
            ["wheel.none"] = new[] { "Aucun bouton", "No button", "Ningún botón", "Nessun pulsante", "Keine Taste" },
            ["wheel.bound"] = new[] {
                "{0} – bouton {1}", "{0} – button {1}", "{0} – botón {1}", "{0} – pulsante {1}", "{0} – Taste {1}" },
            ["wheel.press"] = new[] {
                "Appuyez sur le bouton de votre volant (ou manette) qui servira à recentrer la vue…",
                "Press the button on your wheel (or controller) you want to use to recenter the view…",
                "Pulsa el botón del volante (o mando) que quieras usar para recentrar la vista…",
                "Premi il pulsante del volante (o controller) che vuoi usare per ricentrare la vista…",
                "Drücke die Taste an deinem Lenkrad (oder Controller), mit der du die Ansicht zentrieren möchtest…" },
            ["wheel.nodevice"] = new[] {
                "Aucun volant ni manette détecté.", "No wheel or controller detected.",
                "No se detectó ningún volante ni mando.", "Nessun volante o controller rilevato.",
                "Kein Lenkrad oder Controller erkannt." },
            ["wheel.cancel"] = new[] { "Annuler", "Cancel", "Cancelar", "Annulla", "Abbrechen" },
            ["wheel.clear"] = new[] { "Retirer", "Remove", "Quitar", "Rimuovi", "Entfernen" },
            ["done.recenter.wheel"] = new[] {
                "• Recentrer la vue : bouton {0} de « {1} » (gardez ACR VR ouvert).",
                "• Recenter view: button {0} on “{1}” (keep ACR VR open).",
                "• Recentrar la vista: botón {0} de «{1}» (deja ACR VR abierto).",
                "• Ricentrare la vista: pulsante {0} di «{1}» (lascia ACR VR aperto).",
                "• Ansicht zentrieren: Taste {0} an „{1}“ (ACR VR geöffnet lassen)." },
            ["preset.note"] = new[] {
                "Uniquement en VR : en rejouant sur écran, vous retrouvez vos réglages habituels.",
                "VR only: when you play on your monitor again, your usual settings are back.",
                "Solo en VR: al volver a jugar en pantalla, recuperas tus ajustes habituales.",
                "Solo in VR: quando torni a giocare sullo schermo, ritrovi le tue impostazioni abituali.",
                "Nur in VR: Spielst du wieder am Bildschirm, gelten deine üblichen Einstellungen." },
            ["language"] = new[] { "Langue", "Language", "Idioma", "Lingua", "Sprache" },
            ["play"] = new[] { "JOUER EN VR", "PLAY IN VR", "JUGAR EN VR", "GIOCA IN VR", "IN VR SPIELEN" },
            ["recheck"] = new[] { "Revérifier", "Check again", "Volver a comprobar", "Ricontrolla", "Erneut prüfen" },
            ["footer"] = new[] {
                "VR en solo uniquement   ·   Outil non officiel   ·   Réalisé par {0}   ·   v{1}   ·",
                "Single-player VR only   ·   Unofficial tool   ·   Made by {0}   ·   v{1}   ·",
                "VR solo en un jugador   ·   Herramienta no oficial   ·   Creado por {0}   ·   v{1}   ·",
                "VR solo in single player   ·   Strumento non ufficiale   ·   Realizzato da {0}   ·   v{1}   ·",
                "VR nur im Einzelspieler   ·   Inoffizielles Tool   ·   Erstellt von {0}   ·   v{1}   ·" },
            ["legal.link"] = new[] { "Mentions légales", "Legal notice", "Aviso legal", "Note legali", "Rechtliche Hinweise" },
            ["legal.text"] = new[] {
                "ACR VR v{1} — © 2026 {0}. Tous droits réservés.\n\n" +
                "Outil gratuit et non officiel, sans lien avec Kunos Simulazioni, Supernova Games Studios, 505 Games ou Digital Bros. " +
                "« Assetto Corsa Rally », son logo et ses images appartiennent à leurs propriétaires respectifs. " +
                "Le logo du jeu affiché ici est lu dans votre bibliothèque Steam : il n'est pas inclus dans ACR VR.\n\n" +
                "La VR est assurée par UEVR (© praydog), téléchargé depuis sa page officielle et non inclus dans ACR VR. " +
                "L'activation automatique s'inspire de Chihuahua (keton, licence MIT).\n\n" +
                "Photo de fond : capture d'écran du jeu réalisée par {0}.\n\n" +
                "Utilisation à vos propres risques, en solo uniquement. ACR VR modifie temporairement des réglages du jeu " +
                "et les restaure ensuite ; il est fourni « tel quel », sans aucune garantie.",
                "ACR VR v{1} — © 2026 {0}. All rights reserved.\n\n" +
                "Free, unofficial tool, not affiliated with Kunos Simulazioni, Supernova Games Studios, 505 Games or Digital Bros. " +
                "“Assetto Corsa Rally”, its logo and images belong to their respective owners. " +
                "The game logo shown here is read from your Steam library: it is not included in ACR VR.\n\n" +
                "VR is provided by UEVR (© praydog), downloaded from its official page and not included in ACR VR. " +
                "Automatic activation is inspired by Chihuahua (keton, MIT licence).\n\n" +
                "Background photo: in-game screenshot taken by {0}.\n\n" +
                "Use at your own risk, single-player only. ACR VR temporarily changes some game settings " +
                "and restores them afterwards; it is provided “as is”, without any warranty.",
                "ACR VR v{1} — © 2026 {0}. Todos los derechos reservados.\n\n" +
                "Herramienta gratuita y no oficial, sin relación con Kunos Simulazioni, Supernova Games Studios, 505 Games ni Digital Bros. " +
                "«Assetto Corsa Rally», su logotipo y sus imágenes pertenecen a sus respectivos propietarios. " +
                "El logotipo del juego que se muestra aquí se lee de tu biblioteca de Steam: no está incluido en ACR VR.\n\n" +
                "La VR la proporciona UEVR (© praydog), descargado desde su página oficial y no incluido en ACR VR. " +
                "La activación automática se inspira en Chihuahua (keton, licencia MIT).\n\n" +
                "Foto de fondo: captura de pantalla del juego realizada por {0}.\n\n" +
                "Uso bajo tu propia responsabilidad, solo en un jugador. ACR VR cambia temporalmente algunos ajustes del juego " +
                "y luego los restaura; se ofrece «tal cual», sin ninguna garantía.",
                "ACR VR v{1} — © 2026 {0}. Tutti i diritti riservati.\n\n" +
                "Strumento gratuito e non ufficiale, non affiliato a Kunos Simulazioni, Supernova Games Studios, 505 Games o Digital Bros. " +
                "«Assetto Corsa Rally», il suo logo e le sue immagini appartengono ai rispettivi proprietari. " +
                "Il logo del gioco mostrato qui viene letto dalla tua libreria Steam: non è incluso in ACR VR.\n\n" +
                "La VR è fornita da UEVR (© praydog), scaricato dalla sua pagina ufficiale e non incluso in ACR VR. " +
                "L'attivazione automatica si ispira a Chihuahua (keton, licenza MIT).\n\n" +
                "Foto di sfondo: screenshot del gioco realizzato da {0}.\n\n" +
                "Uso a tuo rischio, solo in giocatore singolo. ACR VR modifica temporaneamente alcune impostazioni del gioco " +
                "e poi le ripristina; è fornito «così com'è», senza alcuna garanzia.",
                "ACR VR v{1} — © 2026 {0}. Alle Rechte vorbehalten.\n\n" +
                "Kostenloses, inoffizielles Tool, nicht verbunden mit Kunos Simulazioni, Supernova Games Studios, 505 Games oder Digital Bros. " +
                "„Assetto Corsa Rally“, sein Logo und seine Bilder gehören ihren jeweiligen Eigentümern. " +
                "Das hier angezeigte Spiellogo wird aus deiner Steam-Bibliothek gelesen: Es ist nicht in ACR VR enthalten.\n\n" +
                "VR wird von UEVR (© praydog) bereitgestellt, von seiner offiziellen Seite heruntergeladen und nicht in ACR VR enthalten. " +
                "Die automatische Aktivierung ist von Chihuahua inspiriert (keton, MIT-Lizenz).\n\n" +
                "Hintergrundfoto: Screenshot aus dem Spiel, aufgenommen von {0}.\n\n" +
                "Nutzung auf eigene Gefahr, nur im Einzelspieler. ACR VR ändert vorübergehend einige Spieleinstellungen " +
                "und stellt sie danach wieder her; es wird „wie besehen“ und ohne jede Gewährleistung bereitgestellt." },

            // ---------- Jeu ----------
            ["game.searching"] = new[] {
                "…  Recherche du jeu", "…  Looking for the game", "…  Buscando el juego",
                "…  Ricerca del gioco", "…  Spiel wird gesucht" },
            ["game.found"] = new[] {
                "✔  Assetto Corsa Rally trouvé", "✔  Assetto Corsa Rally found", "✔  Assetto Corsa Rally encontrado",
                "✔  Assetto Corsa Rally trovato", "✔  Assetto Corsa Rally gefunden" },
            ["game.incomplete"] = new[] {
                "✖  Jeu trouvé, mais incomplet", "✖  Game found, but incomplete", "✖  Juego encontrado, pero incompleto",
                "✖  Gioco trovato, ma incompleto", "✖  Spiel gefunden, aber unvollständig" },
            ["game.incomplete.help"] = new[] {
                "Dans Steam : clic droit sur le jeu → Propriétés → Fichiers installés → Vérifier l'intégrité.",
                "In Steam: right-click the game → Properties → Installed Files → Verify integrity.",
                "En Steam: clic derecho en el juego → Propiedades → Archivos instalados → Verificar integridad.",
                "Su Steam: clic destro sul gioco → Proprietà → File installati → Verifica l'integrità.",
                "In Steam: Rechtsklick auf das Spiel → Eigenschaften → Installierte Dateien → Integrität überprüfen." },
            ["game.missing"] = new[] {
                "✖  Assetto Corsa Rally introuvable", "✖  Assetto Corsa Rally not found", "✖  Assetto Corsa Rally no encontrado",
                "✖  Assetto Corsa Rally non trovato", "✖  Assetto Corsa Rally nicht gefunden" },
            ["game.missing.help"] = new[] {
                "Installez le jeu avec Steam, puis cliquez sur « Revérifier ».",
                "Install the game with Steam, then click “Check again”.",
                "Instala el juego con Steam y haz clic en «Volver a comprobar».",
                "Installa il gioco con Steam, poi clicca su «Ricontrolla».",
                "Installiere das Spiel über Steam und klicke dann auf „Erneut prüfen“." },

            // ---------- Casque ----------
            ["hs.vd"] = new[] {
                "Virtual Desktop détecté", "Virtual Desktop detected", "Virtual Desktop detectado",
                "Virtual Desktop rilevato", "Virtual Desktop erkannt" },
            ["hs.vd.setup"] = new[] {
                "Virtual Desktop détecté, réglage à faire", "Virtual Desktop detected, setting needed",
                "Virtual Desktop detectado, falta un ajuste", "Virtual Desktop rilevato, impostazione da fare",
                "Virtual Desktop erkannt, Einstellung nötig" },
            ["hs.vd.help"] = new[] {
                "Dans le casque : menu Virtual Desktop → Paramètres → Streaming, choisissez « OpenXR Runtime : VDXR ». La détection se met à jour toute seule.",
                "In the headset: Virtual Desktop menu → Settings → Streaming, choose “OpenXR Runtime: VDXR”. Detection updates by itself.",
                "En el visor: menú de Virtual Desktop → Ajustes → Streaming, elige «OpenXR Runtime: VDXR». La detección se actualiza sola.",
                "Nel visore: menu di Virtual Desktop → Impostazioni → Streaming, scegli «OpenXR Runtime: VDXR». Il rilevamento si aggiorna da solo.",
                "Im Headset: Virtual-Desktop-Menü → Einstellungen → Streaming, „OpenXR Runtime: VDXR“ wählen. Die Erkennung aktualisiert sich selbst." },
            ["hs.link"] = new[] {
                "Quest Link détecté (câble ou Air Link)", "Quest Link detected (cable or Air Link)",
                "Quest Link detectado (cable o Air Link)", "Quest Link rilevato (cavo o Air Link)",
                "Quest Link erkannt (Kabel oder Air Link)" },
            ["hs.link.setup"] = new[] {
                "Quest Link détecté, réglage à faire", "Quest Link detected, setting needed",
                "Quest Link detectado, falta un ajuste", "Quest Link rilevato, impostazione da fare",
                "Quest Link erkannt, Einstellung nötig" },
            ["hs.link.help"] = new[] {
                "Ouvrez l'application Meta Quest Link sur le PC → Paramètres → Général, puis cliquez sur « Définir Meta Quest Link comme runtime OpenXR actif ».",
                "Open the Meta Quest Link app on the PC → Settings → General, then click “Set Meta Quest Link as active OpenXR Runtime”.",
                "Abre la aplicación Meta Quest Link en el PC → Ajustes → General y haz clic en «Establecer Meta Quest Link como runtime OpenXR activo».",
                "Apri l'app Meta Quest Link sul PC → Impostazioni → Generali, poi clicca su «Imposta Meta Quest Link come runtime OpenXR attivo».",
                "Öffne die Meta-Quest-Link-App am PC → Einstellungen → Allgemein und klicke auf „Meta Quest Link als aktive OpenXR-Runtime festlegen“." },
            ["hs.steamvr"] = new[] {
                "SteamVR détecté (Steam Link, Index, Vive…)", "SteamVR detected (Steam Link, Index, Vive…)",
                "SteamVR detectado (Steam Link, Index, Vive…)", "SteamVR rilevato (Steam Link, Index, Vive…)",
                "SteamVR erkannt (Steam Link, Index, Vive…)" },
            ["hs.steamvr.setup"] = new[] {
                "SteamVR détecté, réglage à faire", "SteamVR detected, setting needed",
                "SteamVR detectado, falta un ajuste", "SteamVR rilevato, impostazione da fare",
                "SteamVR erkannt, Einstellung nötig" },
            ["hs.name.steamvr"] = new[] {
                "SteamVR (Steam Link, Index, Vive…)", "SteamVR (Steam Link, Index, Vive…)", "SteamVR (Steam Link, Index, Vive…)",
                "SteamVR (Steam Link, Index, Vive…)", "SteamVR (Steam Link, Index, Vive…)" },
            ["hs.pico"] = new[] {
                "Pico Connect détecté (non testé)", "Pico Connect detected (untested)", "Pico Connect detectado (sin probar)",
                "Pico Connect rilevato (non testato)", "Pico Connect erkannt (ungetestet)" },
            ["hs.pico.setup"] = new[] {
                "Pico Connect détecté, réglage à faire", "Pico Connect detected, setting needed",
                "Pico Connect detectado, falta un ajuste", "Pico Connect rilevato, impostazione da fare",
                "Pico Connect erkannt, Einstellung nötig" },
            ["hs.pico.help"] = new[] {
                "Lancez SteamVR puis, dans SteamVR : menu ≡ → Paramètres → OpenXR → « Définir SteamVR comme runtime OpenXR ». Ou choisissez le mode SteamVR ci-dessous.",
                "Start SteamVR, then in SteamVR: ≡ menu → Settings → OpenXR → “Set SteamVR as OpenXR Runtime”. Or choose SteamVR mode below.",
                "Inicia SteamVR y, en SteamVR: menú ≡ → Ajustes → OpenXR → «Establecer SteamVR como runtime OpenXR». O elige el modo SteamVR abajo.",
                "Avvia SteamVR, poi in SteamVR: menu ≡ → Impostazioni → OpenXR → «Imposta SteamVR come runtime OpenXR». Oppure scegli la modalità SteamVR qui sotto.",
                "Starte SteamVR und dort: Menü ≡ → Einstellungen → OpenXR → „SteamVR als OpenXR-Runtime festlegen“. Oder wähle unten den SteamVR-Modus." },
            ["hs.pimax"] = new[] {
                "Pimax Play détecté (non testé)", "Pimax Play detected (untested)", "Pimax Play detectado (sin probar)",
                "Pimax Play rilevato (non testato)", "Pimax Play erkannt (ungetestet)" },
            ["hs.pimax.setup"] = new[] {
                "Pimax Play détecté, réglage à faire", "Pimax Play detected, setting needed",
                "Pimax Play detectado, falta un ajuste", "Pimax Play rilevato, impostazione da fare",
                "Pimax Play erkannt, Einstellung nötig" },
            ["hs.pimax.help"] = new[] {
                "Dans Pimax Play, activez le runtime OpenXR de Pimax. Ou lancez SteamVR et choisissez le mode SteamVR ci-dessous.",
                "In Pimax Play, enable Pimax's OpenXR runtime. Or start SteamVR and choose SteamVR mode below.",
                "En Pimax Play, activa el runtime OpenXR de Pimax. O inicia SteamVR y elige el modo SteamVR abajo.",
                "In Pimax Play, attiva il runtime OpenXR di Pimax. Oppure avvia SteamVR e scegli la modalità SteamVR qui sotto.",
                "Aktiviere in Pimax Play die OpenXR-Runtime von Pimax. Oder starte SteamVR und wähle unten den SteamVR-Modus." },
            ["hs.steamlink.help"] = new[] {
                "Dans SteamVR sur le PC : menu ≡ → Paramètres → OpenXR, puis cliquez sur « Définir SteamVR comme runtime OpenXR ».",
                "In SteamVR on the PC: ≡ menu → Settings → OpenXR, then click “Set SteamVR as OpenXR Runtime”.",
                "En SteamVR en el PC: menú ≡ → Ajustes → OpenXR y haz clic en «Establecer SteamVR como runtime OpenXR».",
                "In SteamVR sul PC: menu ≡ → Impostazioni → OpenXR, poi clicca su «Imposta SteamVR come runtime OpenXR».",
                "In SteamVR am PC: Menü ≡ → Einstellungen → OpenXR und auf „SteamVR als OpenXR-Runtime festlegen“ klicken." },
            ["hs.via.steamvr"] = new[] {
                "{0} détecté, via SteamVR", "{0} detected, via SteamVR", "{0} detectado, vía SteamVR",
                "{0} rilevato, tramite SteamVR", "{0} erkannt, über SteamVR" },
            ["hs.steamvr.closed"] = new[] {
                "{0} détecté, SteamVR fermé", "{0} detected, SteamVR closed", "{0} detectado, SteamVR cerrado",
                "{0} rilevato, SteamVR chiuso", "{0} erkannt, SteamVR geschlossen" },
            ["hs.steamvr.help"] = new[] {
                "Lancez SteamVR (dans Steam : bouton « VR » en haut à droite), ou choisissez le mode OpenXR ci-dessous.",
                "Start SteamVR (in Steam: “VR” button at the top right), or choose OpenXR mode below.",
                "Inicia SteamVR (en Steam: botón «VR» arriba a la derecha) o elige el modo OpenXR abajo.",
                "Avvia SteamVR (in Steam: pulsante «VR» in alto a destra) oppure scegli la modalità OpenXR qui sotto.",
                "Starte SteamVR (in Steam: Schaltfläche „VR“ oben rechts) oder wähle unten den OpenXR-Modus." },
            ["hs.name.link"] = new[] {
                "Quest Link (câble ou Air Link)", "Quest Link (cable or Air Link)", "Quest Link (cable o Air Link)",
                "Quest Link (cavo o Air Link)", "Quest Link (Kabel oder Air Link)" },
            ["hs.none"] = new[] {
                "Aucun casque détecté", "No headset detected", "Ningún visor detectado",
                "Nessun visore rilevato", "Kein Headset erkannt" },
            ["hs.none.help"] = new[] {
                "Allumez votre casque et connectez-le au PC :\n• Quest : application Meta Quest Link (câble ou Air Link), Virtual Desktop ou Steam Link.\n• Pico : Virtual Desktop ou Pico Connect.\n• Index, Vive, Pimax… : lancez SteamVR (ou Pimax Play).\nLa détection se met à jour toute seule.",
                "Turn on your headset and connect it to the PC:\n• Quest: Meta Quest Link app (cable or Air Link), Virtual Desktop or Steam Link.\n• Pico: Virtual Desktop or Pico Connect.\n• Index, Vive, Pimax…: start SteamVR (or Pimax Play).\nDetection updates by itself.",
                "Enciende el visor y conéctalo al PC:\n• Quest: aplicación Meta Quest Link (cable o Air Link), Virtual Desktop o Steam Link.\n• Pico: Virtual Desktop o Pico Connect.\n• Index, Vive, Pimax…: inicia SteamVR (o Pimax Play).\nLa detección se actualiza sola.",
                "Accendi il visore e collegalo al PC:\n• Quest: app Meta Quest Link (cavo o Air Link), Virtual Desktop o Steam Link.\n• Pico: Virtual Desktop o Pico Connect.\n• Index, Vive, Pimax…: avvia SteamVR (o Pimax Play).\nIl rilevamento si aggiorna da solo.",
                "Schalte dein Headset ein und verbinde es mit dem PC:\n• Quest: Meta-Quest-Link-App (Kabel oder Air Link), Virtual Desktop oder Steam Link.\n• Pico: Virtual Desktop oder Pico Connect.\n• Index, Vive, Pimax…: SteamVR (oder Pimax Play) starten.\nDie Erkennung aktualisiert sich selbst." },

            // ---------- Lancement ----------
            ["run.checkuevr"] = new[] {
                "Vérification d'UEVR…", "Checking UEVR…", "Comprobando UEVR…", "Verifica di UEVR…", "UEVR wird geprüft…" },
            ["run.download"] = new[] {
                "Téléchargement d'UEVR {0}… (40 Mo)", "Downloading UEVR {0}… (40 MB)", "Descargando UEVR {0}… (40 MB)",
                "Download di UEVR {0}… (40 MB)", "UEVR {0} wird heruntergeladen… (40 MB)" },
            ["run.prepare"] = new[] {
                "Préparation des réglages du jeu pour la VR…", "Preparing game settings for VR…",
                "Preparando los ajustes del juego para VR…", "Preparazione delle impostazioni del gioco per la VR…",
                "Spieleinstellungen werden für VR vorbereitet…" },
            ["run.launch"] = new[] {
                "Lancement du jeu…", "Starting the game…", "Iniciando el juego…", "Avvio del gioco…", "Spiel wird gestartet…" },
            ["run.launch.wait"] = new[] {
                "Lancement du jeu… ({0} s)", "Starting the game… ({0} s)", "Iniciando el juego… ({0} s)",
                "Avvio del gioco… ({0} s)", "Spiel wird gestartet… ({0} s)" },
            ["run.loading.wait"] = new[] {
                "Démarrage du jeu… ({0} s)", "Game loading… ({0} s)", "Cargando el juego… ({0} s)",
                "Caricamento del gioco… ({0} s)", "Spiel lädt… ({0} s)" },
            ["run.already"] = new[] {
                "La VR est déjà active dans le jeu.", "VR is already active in the game.", "La VR ya está activa en el juego.",
                "La VR è già attiva nel gioco.", "VR ist im Spiel bereits aktiv." },
            ["run.countdown"] = new[] {
                "Activation de la VR dans {0} s…", "Enabling VR in {0} s…", "Activando la VR en {0} s…",
                "Attivazione della VR tra {0} s…", "VR wird in {0} s aktiviert…" },
            ["run.inject"] = new[] {
                "Activation de la VR…", "Enabling VR…", "Activando la VR…", "Attivazione della VR…", "VR wird aktiviert…" },
            ["run.done"] = new[] {
                "VR activée ! Mettez votre casque.", "VR enabled! Put on your headset.", "¡VR activada! Ponte el visor.",
                "VR attivata! Indossa il visore.", "VR aktiviert! Setz dein Headset auf." },
            ["run.failed"] = new[] {
                "La VR n'a pas pu être activée.", "VR could not be enabled.", "No se pudo activar la VR.",
                "Impossibile attivare la VR.", "VR konnte nicht aktiviert werden." },
            ["run.av.blocked"] = new[] {
                "Bloqué par l'antivirus.", "Blocked by antivirus.", "Bloqueado por el antivirus.",
                "Bloccato dall'antivirus.", "Vom Virenschutz blockiert." },
            ["run.details"] = new[] {
                "Détails dans : {0}", "Details in: {0}", "Detalles en: {0}", "Dettagli in: {0}", "Details in: {0}" },

            ["err.gamenotopen"] = new[] {
                "Le jeu ne s'est pas ouvert. Lancez-le depuis Steam puis cliquez à nouveau sur « Jouer en VR ».",
                "The game did not open. Start it from Steam, then click “Play in VR” again.",
                "El juego no se abrió. Inícialo desde Steam y vuelve a hacer clic en «Jugar en VR».",
                "Il gioco non si è aperto. Avvialo da Steam, poi clicca di nuovo su «Gioca in VR».",
                "Das Spiel wurde nicht geöffnet. Starte es über Steam und klicke erneut auf „In VR spielen“." },
            ["err.gameclosed"] = new[] {
                "Le jeu s'est fermé pendant le démarrage.", "The game closed while starting.",
                "El juego se cerró durante el inicio.", "Il gioco si è chiuso durante l'avvio.",
                "Das Spiel wurde beim Start geschlossen." },
            ["err.download"] = new[] {
                "Impossible de télécharger UEVR. Vérifiez votre connexion Internet. ({0})",
                "Could not download UEVR. Check your Internet connection. ({0})",
                "No se pudo descargar UEVR. Comprueba tu conexión a Internet. ({0})",
                "Impossibile scaricare UEVR. Controlla la connessione a Internet. ({0})",
                "UEVR konnte nicht heruntergeladen werden. Prüfe deine Internetverbindung. ({0})" },
            ["err.corrupt"] = new[] {
                "Le téléchargement d'UEVR est abîmé. Réessayez.", "The UEVR download is damaged. Please try again.",
                "La descarga de UEVR está dañada. Inténtalo de nuevo.", "Il download di UEVR è danneggiato. Riprova.",
                "Der UEVR-Download ist beschädigt. Bitte erneut versuchen." },
            ["err.notloaded"] = new[] {
                "Le jeu n'a pas chargé {0} (antivirus ?)", "The game did not load {0} (antivirus?)",
                "El juego no cargó {0} (¿antivirus?)", "Il gioco non ha caricato {0} (antivirus?)",
                "Das Spiel hat {0} nicht geladen (Virenschutz?)" },

            // ---------- Message de réussite ----------
            ["done.title"] = new[] {
                "La VR est activée ! Mettez votre casque.", "VR is enabled! Put on your headset.",
                "¡La VR está activada! Ponte el visor.", "La VR è attiva! Indossa il visore.",
                "VR ist aktiviert! Setz dein Headset auf." },
            ["done.menu"] = new[] {
                "• Menu VR (réglages) : touche Inser du clavier, ou L3 + R3 à la manette.",
                "• VR menu (settings): Insert key on the keyboard, or L3 + R3 on a gamepad.",
                "• Menú VR (ajustes): tecla Insert del teclado, o L3 + R3 en el mando.",
                "• Menu VR (impostazioni): tasto Ins della tastiera, oppure L3 + R3 sul controller.",
                "• VR-Menü (Einstellungen): Taste Einfg auf der Tastatur oder L3 + R3 am Controller." },
            ["done.recenter"] = new[] {
                "• Recentrer la vue : touche {0}.", "• Recenter view: {0} key.", "• Recentrar la vista: tecla {0}.",
                "• Ricentrare la vista: tasto {0}.", "• Ansicht zentrieren: Taste {0}." },
            ["done.camera"] = new[] {
                "• Image mal placée dans la voiture : réglez la caméra dans le menu pause du jeu (vue casque pour voir le volant).",
                "• View badly placed in the car: adjust the camera in the game's pause menu (helmet view to see the wheel).",
                "• Vista mal colocada en el coche: ajusta la cámara en el menú de pausa (vista casco para ver el volante).",
                "• Vista mal posizionata in auto: regola la telecamera nel menu di pausa (vista casco per vedere il volante).",
                "• Ansicht im Auto falsch platziert: Kamera im Pausenmenü anpassen (Helmansicht, um das Lenkrad zu sehen)." },
            ["done.settings"] = new[] {
                "• Luminosité, HDR, génération d'images et limite d'images/s sont réglés pour la VR. Vos réglages habituels reviennent quand vous quittez le jeu (gardez ACR VR ouvert).",
                "• Brightness, HDR, frame generation and frame rate limit are set for VR. Your usual settings come back when you quit the game (keep ACR VR open).",
                "• Brillo, HDR, generación de fotogramas y límite de FPS están ajustados para VR. Tus ajustes habituales vuelven al salir del juego (deja ACR VR abierto).",
                "• Luminosità, HDR, generazione di fotogrammi e limite FPS sono impostati per la VR. Le tue impostazioni abituali tornano quando esci dal gioco (lascia ACR VR aperto).",
                "• Helligkeit, HDR, Frame Generation und FPS-Limit sind für VR eingestellt. Deine üblichen Einstellungen kehren zurück, wenn du das Spiel beendest (ACR VR geöffnet lassen)." },
            ["done.brightness"] = new[] {
                "• Image trop claire ou trop sombre ? Changez la luminosité dans le jeu : elle sera retenue pour vos prochaines sessions VR.",
                "• Image too bright or too dark? Change the brightness in the game: it will be remembered for your next VR sessions.",
                "• ¿Imagen demasiado clara u oscura? Cambia el brillo en el juego: se recordará para tus próximas sesiones VR.",
                "• Immagine troppo chiara o scura? Cambia la luminosità nel gioco: verrà ricordata per le prossime sessioni VR.",
                "• Bild zu hell oder zu dunkel? Ändere die Helligkeit im Spiel: Sie wird für deine nächsten VR-Sitzungen gespeichert." },

            // ---------- Antivirus ----------
            ["av.blocked"] = new[] {
                "Votre antivirus a bloqué des fichiers d'UEVR ({0}).", "Your antivirus blocked UEVR files ({0}).",
                "Tu antivirus bloqueó archivos de UEVR ({0}).", "Il tuo antivirus ha bloccato file di UEVR ({0}).",
                "Dein Virenschutz hat UEVR-Dateien blockiert ({0})." },
            ["av.steps"] = new[] {
                "UEVR « se greffe » au jeu pour ajouter la VR : les antivirus le prennent souvent à tort pour un virus.\n\nPour l'autoriser dans Windows Defender :\n1. Sécurité Windows → Protection contre les virus et menaces\n2. « Gérer les paramètres » → tout en bas, « Ajouter ou supprimer des exclusions »\n3. « Ajouter une exclusion » → « Dossier », puis collez ce chemin (Ctrl+V, déjà copié) :\n{0}\n\nAvec un autre antivirus (Avast, Norton…), ajoutez ce même dossier dans ses exceptions.\nCliquez ensuite à nouveau sur « Jouer en VR ».",
                "UEVR hooks into the game to add VR, so antivirus software often mistakes it for a virus.\n\nTo allow it in Windows Defender:\n1. Windows Security → Virus & threat protection\n2. “Manage settings” → at the very bottom, “Add or remove exclusions”\n3. “Add an exclusion” → “Folder”, then paste this path (Ctrl+V, already copied):\n{0}\n\nWith another antivirus (Avast, Norton…), add the same folder to its exceptions.\nThen click “Play in VR” again.",
                "UEVR se «engancha» al juego para añadir la VR, y los antivirus suelen confundirlo con un virus.\n\nPara permitirlo en Windows Defender:\n1. Seguridad de Windows → Protección antivirus y contra amenazas\n2. «Administrar la configuración» → abajo del todo, «Agregar o quitar exclusiones»\n3. «Agregar una exclusión» → «Carpeta» y pega esta ruta (Ctrl+V, ya copiada):\n{0}\n\nCon otro antivirus (Avast, Norton…), añade la misma carpeta a sus excepciones.\nLuego vuelve a hacer clic en «Jugar en VR».",
                "UEVR si «aggancia» al gioco per aggiungere la VR, e gli antivirus lo scambiano spesso per un virus.\n\nPer consentirlo in Windows Defender:\n1. Sicurezza di Windows → Protezione da virus e minacce\n2. «Gestisci impostazioni» → in fondo, «Aggiungi o rimuovi esclusioni»\n3. «Aggiungi un'esclusione» → «Cartella», poi incolla questo percorso (Ctrl+V, già copiato):\n{0}\n\nCon un altro antivirus (Avast, Norton…), aggiungi la stessa cartella alle sue eccezioni.\nPoi clicca di nuovo su «Gioca in VR».",
                "UEVR klinkt sich ins Spiel ein, um VR hinzuzufügen – Virenschutzprogramme halten es daher oft fälschlich für einen Virus.\n\nSo erlaubst du es im Windows Defender:\n1. Windows-Sicherheit → Viren- & Bedrohungsschutz\n2. „Einstellungen verwalten“ → ganz unten „Ausschlüsse hinzufügen oder entfernen“\n3. „Ausschluss hinzufügen“ → „Ordner“ und diesen Pfad einfügen (Strg+V, bereits kopiert):\n{0}\n\nBei einem anderen Virenschutz (Avast, Norton…) denselben Ordner zu den Ausnahmen hinzufügen.\nDann erneut auf „In VR spielen“ klicken." },
            ["av.open"] = new[] {
                "Ouvrir Sécurité Windows maintenant ?", "Open Windows Security now?", "¿Abrir Seguridad de Windows ahora?",
                "Aprire Sicurezza di Windows ora?", "Windows-Sicherheit jetzt öffnen?" },
            ["av.title"] = new[] { "ACR VR – Antivirus", "ACR VR – Antivirus", "ACR VR – Antivirus", "ACR VR – Antivirus", "ACR VR – Virenschutz" },
        };
    }
}
