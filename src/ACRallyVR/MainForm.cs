using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using ACRallyVR.Core;
using ACRallyVR.Platform;
using ACRallyVR.Ui;

namespace ACRallyVR
{
    /// <summary>
    /// Fenêtre principale : grand bandeau avec l'illustration du jeu, le logo et le bouton
    /// « Jouer en VR », puis trois encadrés côte à côte (jeu, casque, réglages).
    /// </summary>
    public sealed class MainForm : Form
    {
        static readonly Color Green = Theme.Ok;
        static readonly Color Red = Theme.Error;
        static readonly Color Orange = Theme.Warn;
        static readonly Color Grey = Theme.TextDim;

        readonly HeroPanel hero = new HeroPanel();
        readonly AccentButton playButton = new AccentButton();
        readonly Label gameTitle = new Label();
        readonly Label gameDetail = new Label();
        readonly Label headsetTitle = new Label();
        readonly Label headsetDetail = new Label();
        readonly Button recheckButton = new Button();
        readonly RadioButton openXrRadio = new RadioButton();
        readonly RadioButton steamVrRadio = new RadioButton();
        readonly ComboBox recenterBox = new ComboBox();
        readonly ComboBox languageBox = new ComboBox();
        readonly ComboBox presetBox = new ComboBox();
        readonly Label captionGame = Caption(), captionHeadset = Caption(), captionSettings = Caption();
        readonly Label modeLabel = SmallLabel(), recenterLabel = SmallLabel(), presetLabel = SmallLabel();
        readonly Label presetNote = new Label();
        readonly Button wheelButton = new Button();
        readonly Label wheelLabel = new Label();
        WheelBinding wheel = Settings.LoadWheel();
        readonly Label footer = new Label();
        readonly LinkLabel legalLink = new LinkLabel();
        /// <summary>Auteur de l'application (affiché en bas et dans les mentions légales).</summary>
        public const string Author = "nanssou26";
        readonly Version version = typeof(MainForm).Assembly.GetName().Version;
        readonly Timer headsetTimer = new Timer { Interval = 3000 };

        GameInstall game;
        HeadsetStatus headset;
        bool searchingGame;
        bool running;
        VrMode mode = Settings.LoadMode();

        const int W = 940, HeroHeight = 330;

        public MainForm()
        {
            Text = "ACR VR";
            SuspendLayout();
            // Tailles écrites pour un écran à 100 % : Windows les agrandit
            // automatiquement à 125 % / 150 % (sinon les textes sont coupés).
            AutoScaleDimensions = new SizeF(96f, 96f);
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = Theme.Ui(10f);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            ClientSize = new Size(W, 760);
            BackColor = Theme.Background;
            ForeColor = Theme.Text;
            DoubleBuffered = true;
            try { Icon = LogoPainter.MakeIcon(); } catch (Exception) { }

            // ===== Bandeau du haut =====
            // Taille donnée AVANT d'y placer le bouton et la langue : ils sont accrochés au bord
            // droit ; avec une largeur de 0, ils étaient repoussés hors de la fenêtre (V0.6.0 à 0.6.2).
            hero.Size = new Size(W, HeroHeight);
            hero.Dock = DockStyle.Top;

            languageBox.DropDownStyle = ComboBoxStyle.DropDownList;
            languageBox.FlatStyle = FlatStyle.Flat;
            languageBox.BackColor = Theme.Card;
            languageBox.ForeColor = Theme.Text;
            languageBox.Width = 120;
            languageBox.Items.AddRange(Strings.Names);
            languageBox.SelectedIndex = Strings.Lang;
            languageBox.Location = new Point(W - languageBox.Width - 24, 20);
            languageBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            languageBox.Cursor = Cursors.Hand;
            languageBox.SelectedIndexChanged += (s, e) =>
            {
                Strings.Lang = languageBox.SelectedIndex;
                Settings.SaveLanguage(Strings.Lang);
                ApplyTexts();
            };
            hero.Controls.Add(languageBox);


            playButton.Size = new Size(320, 66);
            playButton.Location = new Point(W - playButton.Width - 36, HeroHeight - playButton.Height - 30);
            playButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            playButton.Click += OnPlay;
            hero.Controls.Add(playButton);

            // ===== Trois encadrés =====
            var cards = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, Padding = new Padding(24, 4, 24, 0),
                ColumnCount = 3, RowCount = 1, BackColor = Theme.Background
            };
            for (var i = 0; i < 3; i++) cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            cards.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // Jeu
            StyleTitle(gameTitle);
            StyleDetail(gameDetail, 44);
            recheckButton.AutoSize = true;
            recheckButton.FlatStyle = FlatStyle.Flat;
            recheckButton.FlatAppearance.BorderColor = Theme.CardBorder;
            recheckButton.FlatAppearance.MouseOverBackColor = Theme.CardBorder;
            recheckButton.ForeColor = Theme.Text;
            recheckButton.BackColor = Theme.Card;
            recheckButton.Cursor = Cursors.Hand;
            recheckButton.Click += (s, e) => { StartGameSearch(); RefreshHeadset(); };
            var recheckHolder = new Panel { Height = 40, BackColor = Theme.Card, Padding = new Padding(0, 6, 0, 0) };
            recheckButton.Dock = DockStyle.Left;
            recheckHolder.Controls.Add(recheckButton);
            cards.Controls.Add(Card(captionGame, gameTitle, gameDetail, recheckHolder), 0, 0);

            // Casque
            StyleTitle(headsetTitle);
            StyleDetail(headsetDetail, 150);
            cards.Controls.Add(Card(captionHeadset, headsetTitle, headsetDetail), 1, 0);

            // Réglages
            StyleRadio(openXrRadio);
            StyleRadio(steamVrRadio);
            openXrRadio.Checked = mode == VrMode.OpenXR;
            steamVrRadio.Checked = mode == VrMode.SteamVR;
            openXrRadio.CheckedChanged += OnModeChanged;
            recenterBox.DropDownStyle = ComboBoxStyle.DropDownList;
            recenterBox.FlatStyle = FlatStyle.Flat;
            recenterBox.BackColor = Theme.Background;
            recenterBox.ForeColor = Theme.Text;
            var savedKey = Settings.LoadRecenterKey();
            foreach (var k in Uevr.RecenterKeys)
            {
                recenterBox.Items.Add(Strings.T(k.Key));
                if (k.Value == savedKey) recenterBox.SelectedIndex = recenterBox.Items.Count - 1;
            }
            if (recenterBox.SelectedIndex < 0) recenterBox.SelectedIndex = 0;
            recenterBox.SelectedIndexChanged += (s, e) =>
                Settings.SaveRecenterKey(Uevr.RecenterKeys[recenterBox.SelectedIndex].Value);
            var boxHolder = new Panel { Height = 32, BackColor = Theme.Card };
            recenterBox.Dock = DockStyle.Top;
            boxHolder.Controls.Add(recenterBox);

            presetBox.DropDownStyle = ComboBoxStyle.DropDownList;
            presetBox.FlatStyle = FlatStyle.Flat;
            presetBox.BackColor = Theme.Background;
            presetBox.ForeColor = Theme.Text;
            presetBox.Items.AddRange(new object[] { "", "", "", "" });
            presetBox.SelectedIndex = (int)Settings.LoadPreset();
            presetBox.SelectedIndexChanged += (s, e) => Settings.SavePreset((GraphicsPreset)presetBox.SelectedIndex);
            var presetHolder = new Panel { Height = 32, BackColor = Theme.Card };
            presetBox.Dock = DockStyle.Top;
            presetHolder.Controls.Add(presetBox);

            presetNote.AutoSize = false; presetNote.Height = 34; presetNote.ForeColor = Grey;
            presetNote.BackColor = Theme.Card; presetNote.Font = Theme.Ui(8f);

            // Bouton du volant pour recentrer (en plus de la touche du clavier)
            wheelButton.FlatStyle = FlatStyle.Flat;
            wheelButton.FlatAppearance.BorderColor = Theme.CardBorder;
            wheelButton.FlatAppearance.MouseOverBackColor = Theme.CardBorder;
            wheelButton.BackColor = Theme.Background;
            wheelButton.ForeColor = Theme.Text;
            wheelButton.AutoSize = true;
            wheelButton.Cursor = Cursors.Hand;
            wheelButton.Dock = DockStyle.Left;
            wheelButton.Click += (s, e) => AssignWheelButton();
            wheelLabel.AutoSize = false; wheelLabel.Height = 22; wheelLabel.ForeColor = Grey;
            wheelLabel.BackColor = Theme.Card; wheelLabel.TextAlign = ContentAlignment.MiddleLeft;
            wheelLabel.AutoEllipsis = true; wheelLabel.Font = Theme.Ui(8.5f);
            var wheelRow = new Panel { Height = 38, BackColor = Theme.Card, Padding = new Padding(0, 6, 0, 0) };
            wheelRow.Controls.Add(wheelButton);

            cards.Controls.Add(Card(captionSettings, modeLabel, openXrRadio, steamVrRadio, Spacer(6),
                presetLabel, presetHolder, presetNote, recenterLabel, boxHolder, wheelRow, wheelLabel), 2, 0);

            // Pied de page centré : mentions courtes + lien « Mentions légales »
            footer.ForeColor = Grey; footer.AutoSize = true; footer.Font = Theme.Ui(8.5f);
            footer.Margin = new Padding(0, 0, 4, 0);
            legalLink.AutoSize = true; legalLink.Font = Theme.Ui(8.5f); legalLink.Margin = new Padding(0);
            legalLink.LinkColor = Theme.Text; legalLink.ActiveLinkColor = Theme.Accent; legalLink.VisitedLinkColor = Theme.Text;
            legalLink.LinkBehavior = LinkBehavior.HoverUnderline;
            legalLink.LinkClicked += (s, e) => MessageBox.Show(this,
                Strings.F("legal.text", Author, VersionText), Strings.T("legal.link"),
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            var footerFlow = new FlowLayoutPanel
            {
                AutoSize = true, WrapContents = false, BackColor = Theme.Background, Anchor = AnchorStyles.None
            };
            footerFlow.Controls.Add(footer);
            footerFlow.Controls.Add(legalLink);
            var footerBar = new Panel { Dock = DockStyle.Bottom, Height = 34, BackColor = Theme.Background };
            footerBar.Controls.Add(footerFlow);
            footerBar.Layout += (s, e) => footerFlow.Location = new Point(
                (footerBar.Width - footerFlow.Width) / 2, (footerBar.Height - footerFlow.Height) / 2);

            Controls.Add(cards);
            Controls.Add(footerBar);
            Controls.Add(hero);

            ApplyTexts();

            headsetTimer.Tick += (s, e) => RefreshHeadset();
            Load += (s, e) =>
            {
                StartGameSearch(); RefreshHeadset(); headsetTimer.Start();
                LoadArtwork();
            };
            FormClosed += (s, e) => headsetTimer.Stop();
            ResumeLayout(true);
        }

        /// <summary>Photo de fond (intégrée) et logo du jeu (cache Steam du joueur), sans bloquer la fenêtre.</summary>
        void LoadArtwork()
        {
            hero.Background = SteamArtLoader.LoadBackground();
            Task.Run(() => SteamArtLoader.LoadLogo()).ContinueWith(t =>
            {
                if (!t.IsFaulted && !IsDisposed) hero.GameLogo = t.Result;
            }, TaskScheduler.FromCurrentSynchronizationContext());
        }

        void ShowWheel() => wheelLabel.Text = wheel == null
            ? Strings.T("wheel.none")
            : Strings.F("wheel.bound", string.IsNullOrEmpty(wheel.Name) ? "#" + (wheel.Device + 1) : wheel.Name, wheel.Button);

        void AssignWheelButton()
        {
            using (var dlg = new WheelCaptureForm(wheel != null))
            {
                var r = dlg.ShowDialog(this);
                if (r == DialogResult.OK) wheel = dlg.Result;
                else if (r == DialogResult.Abort) wheel = null;
                else return;
            }
            Settings.SaveWheel(wheel);
            // Le volant envoie la touche de recentrage : il en faut une (F9 par défaut).
            if (wheel != null && recenterBox.SelectedIndex == 0)
                recenterBox.SelectedIndex = Array.FindIndex(Uevr.RecenterKeys, k => k.Value == Uevr.DefaultRecenterKey);
            ShowWheel();
        }

        /// <summary>Barre de titre sombre (Windows 10 20H1+ / Windows 11).</summary>
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            try
            {
                var on = 1;
                if (DwmSetWindowAttribute(Handle, 20, ref on, 4) != 0) DwmSetWindowAttribute(Handle, 19, ref on, 4);
            }
            catch (Exception) { }
        }

        [System.Runtime.InteropServices.DllImport("dwmapi.dll")]
        static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

        void SetStatus(string text, Color color) => hero.SetStatus(text, color);

        string VersionText => version.Major + "." + version.Minor + "." + version.Build;

        /// <summary>Met tous les textes dans la langue choisie.</summary>
        void ApplyTexts()
        {
            hero.Subtitle = Strings.T("subtitle");
            captionGame.Text = Strings.T("caption.game");
            captionHeadset.Text = Strings.T("caption.headset");
            captionSettings.Text = Strings.T("caption.settings");
            modeLabel.Text = Strings.T("vrmode");
            openXrRadio.Text = Strings.T("openxr");
            steamVrRadio.Text = "SteamVR";
            recenterLabel.Text = Strings.T("recenter");
            presetLabel.Text = Strings.T("preset");
            var presetIndex = presetBox.SelectedIndex;
            presetBox.Items[0] = Strings.T("preset.mine");
            presetBox.Items[1] = Strings.T("preset.low");
            presetBox.Items[2] = Strings.T("preset.medium");
            presetBox.Items[3] = Strings.T("preset.high");
            if (presetIndex >= 0) presetBox.SelectedIndex = presetIndex;
            presetNote.Text = Strings.T("preset.note");
            wheelButton.Text = Strings.T("wheel.button");
            ShowWheel();
            var keyIndex = recenterBox.SelectedIndex;
            for (var i = 0; i < Uevr.RecenterKeys.Length && i < recenterBox.Items.Count; i++)
                recenterBox.Items[i] = Strings.T(Uevr.RecenterKeys[i].Key);
            if (keyIndex >= 0) recenterBox.SelectedIndex = keyIndex;
            playButton.Text = Strings.T("play");
            recheckButton.Text = Strings.T("recheck");
            footer.Text = Strings.F("footer", Author, VersionText);
            legalLink.Text = Strings.T("legal.link");
            if (!searchingGame && IsHandleCreated) ShowGame();
            if (IsHandleCreated) RefreshHeadset();
        }

        // ---------- Petits outils de mise en page ----------

        /// <summary>Encadré arrondi ; les éléments sont empilés de haut en bas.</summary>
        static CardPanel Card(params Control[] items)
        {
            var card = new CardPanel { Dock = DockStyle.Fill, Margin = new Padding(8, 0, 8, 0) };
            for (var i = items.Length - 1; i >= 0; i--)
            {
                items[i].Dock = DockStyle.Top;
                card.Controls.Add(items[i]);
            }
            return card;
        }

        static Label Caption() => new Label
        {
            AutoSize = false, Height = 24, ForeColor = Theme.Accent,
            Font = Theme.Ui(8.5f, FontStyle.Bold), BackColor = Theme.Card
        };

        static Label SmallLabel() => new Label
        {
            AutoSize = false, Height = 22, ForeColor = Theme.TextDim, BackColor = Theme.Card
        };

        static Panel Spacer(int h) => new Panel { Height = h, BackColor = Theme.Card };

        static void StyleRadio(RadioButton r)
        {
            r.AutoSize = false; r.Height = 26; r.ForeColor = Theme.Text; r.BackColor = Theme.Card;
            r.Cursor = Cursors.Hand;
        }

        static void StyleTitle(Label l)
        {
            l.AutoSize = false; l.Height = 50;
            l.AutoEllipsis = true; // « … » + bulle avec le texte complet si trop long
            l.Font = Theme.Ui(11.5f, FontStyle.Bold);
            l.BackColor = Theme.Card;
        }

        static void StyleDetail(Label l, int height)
        {
            l.AutoSize = false; l.Height = height;
            l.ForeColor = Grey;
            l.AutoEllipsis = true;
            l.BackColor = Theme.Card;
        }

        // ---------- Jeu ----------

        void StartGameSearch()
        {
            if (searchingGame) return;
            searchingGame = true;
            gameTitle.Text = Strings.T("game.searching");
            gameTitle.ForeColor = Grey;
            gameDetail.Text = "";
            Task.Run(() => SteamLocator.FindGame()).ContinueWith(t =>
            {
                searchingGame = false;
                game = t.IsFaulted ? null : t.Result;
                ShowGame();
            }, TaskScheduler.FromCurrentSynchronizationContext());
        }

        void ShowGame()
        {
            if (game != null && game.Executable != null)
            {
                // Session VR précédente terminée (outil fermé entre-temps) : réglages d'origine.
                var project = Uevr.ProfileFolderName(game.Executable);
                Task.Run(() => GameSettingsSwitcher.RestoreIfPending(project));
                gameTitle.Text = Strings.T("game.found");
                gameTitle.ForeColor = Green;
                gameDetail.Text = ShortPath(game.Folder);
            }
            else if (game != null)
            {
                gameTitle.Text = Strings.T("game.incomplete");
                gameTitle.ForeColor = Red;
                gameDetail.Text = Strings.T("game.incomplete.help");
            }
            else
            {
                gameTitle.Text = Strings.T("game.missing");
                gameTitle.ForeColor = Red;
                gameDetail.Text = Strings.T("game.missing.help");
            }
            UpdatePlayButton();
        }

        /// <summary>« D:\…\common\Assetto Corsa Rally » : la fin du chemin reste lisible.</summary>
        static string ShortPath(string path)
        {
            var parts = path.Split('\\');
            if (parts.Length <= 4) return path;
            return parts[0] + "\\…\\" + string.Join("\\", parts, parts.Length - 2, 2);
        }

        // ---------- Casque ----------

        void RefreshHeadset()
        {
            var wanted = mode;
            Task.Run(() => HeadsetProbe.Check(wanted)).ContinueWith(t =>
            {
                if (t.IsFaulted || IsDisposed || t.Result.Mode != mode) return;
                headset = t.Result;
                headsetTitle.Text = (headset.Ready ? "✔  " : headset.Connection == Connection.None ? "✖  " : "!  ") + headset.Title;
                headsetTitle.ForeColor = headset.Ready ? Green : headset.Connection == Connection.None ? Red : Orange;
                headsetDetail.Text = headset.Advice;
                UpdatePlayButton();
            }, TaskScheduler.FromCurrentSynchronizationContext());
        }

        void OnModeChanged(object sender, EventArgs e)
        {
            mode = openXrRadio.Checked ? VrMode.OpenXR : VrMode.SteamVR;
            Settings.SaveMode(mode);
            RefreshHeadset();
        }

        // ---------- Bouton ----------

        bool CanPlay => !running && game?.Executable != null && headset != null && headset.Ready;

        void UpdatePlayButton()
        {
            playButton.Enabled = CanPlay;
        }

        async void OnPlay(object sender, EventArgs e)
        {
            if (!CanPlay) return;
            running = true;
            UpdatePlayButton();
            openXrRadio.Enabled = steamVrRadio.Enabled = recheckButton.Enabled = recenterBox.Enabled = presetBox.Enabled = wheelButton.Enabled = false;
            try
            {
                await VrLauncher.Run(game, headset.Mode, Uevr.RecenterKeys[recenterBox.SelectedIndex].Value,
                    (GraphicsPreset)presetBox.SelectedIndex, wheel,
                    text => SetStatus(text, Theme.Info));
                SetStatus(Strings.T("run.done"), Green);
                MessageBox.Show(this,
                    Strings.T("done.title") + "\n\n" +
                    Strings.T("done.menu") + "\n" +
                    (recenterBox.SelectedIndex > 0 ? Strings.F("done.recenter", recenterBox.SelectedItem) + "\n" : "") +
                    (wheel != null && recenterBox.SelectedIndex > 0
                        ? Strings.F("done.recenter.wheel", wheel.Button, wheel.Name) + "\n" : "") +
                    Strings.T("done.camera") + "\n" +
                    Strings.T("done.settings") + "\n" +
                    Strings.T("done.brightness"),
                    "ACR VR", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (AntivirusException ex)
            {
                AppFolders.WriteLog("ERREUR : " + ex.Message);
                SetStatus(Strings.T("run.av.blocked"), Red);
                ShowAntivirusHelp(ex.Message);
            }
            catch (Exception ex)
            {
                AppFolders.WriteLog("ERREUR : " + ex);
                SetStatus(Strings.T("run.failed"), Red);
                MessageBox.Show(this, ex.Message + "\n\n" + Strings.F("run.details", AppFolders.Log),
                    "ACR VR", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                running = false;
                openXrRadio.Enabled = steamVrRadio.Enabled = recheckButton.Enabled = recenterBox.Enabled = presetBox.Enabled = wheelButton.Enabled = true;
                UpdatePlayButton();
            }
        }

        /// <summary>Explique comment autoriser UEVR et ouvre Sécurité Windows.</summary>
        void ShowAntivirusHelp(string problem)
        {
            try { Clipboard.SetText(AppFolders.Uevr); } catch (Exception) { }
            var answer = MessageBox.Show(this, problem + "\n\n" + AntivirusException.Steps +
                "\n\n" + Strings.T("av.open"),
                Strings.T("av.title"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes) return;
            try { System.Diagnostics.Process.Start("windowsdefender://threatsettings"); }
            catch (Exception)
            {
                try { System.Diagnostics.Process.Start("windowsdefender:"); } catch (Exception) { }
            }
        }
    }
}
