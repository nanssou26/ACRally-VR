using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using ACRallyVR.Core;
using ACRallyVR.Platform;
using ACRallyVR.Ui;

namespace ACRallyVR
{
    /// <summary>Fenêtre principale : logo, trois encadrés (jeu, casque, réglages) et un gros bouton.</summary>
    public sealed class MainForm : Form
    {
        static readonly Color Green = Theme.Ok;
        static readonly Color Red = Theme.Error;
        static readonly Color Orange = Theme.Warn;
        static readonly Color Grey = Theme.TextDim;

        readonly Label gameTitle = new Label();
        readonly Label gameDetail = new Label();
        readonly Label headsetTitle = new Label();
        readonly Label headsetDetail = new Label();
        readonly Button playButton = new Button();
        readonly Button recheckButton = new Button();
        readonly Label statusLabel = new Label();
        readonly RadioButton openXrRadio = new RadioButton();
        readonly RadioButton steamVrRadio = new RadioButton();
        readonly ComboBox recenterBox = new ComboBox();
        readonly ComboBox languageBox = new ComboBox();
        readonly LogoControl logo = new LogoControl();
        readonly Label captionGame = Caption(), captionHeadset = Caption(), captionSettings = Caption();
        readonly Label modeLabel = RowLabel(), recenterLabel = RowLabel();
        readonly Label footer = new Label();
        readonly Version version = typeof(MainForm).Assembly.GetName().Version;
        readonly Timer headsetTimer = new Timer { Interval = 3000 };

        GameInstall game;
        HeadsetStatus headset;
        bool searchingGame;
        bool running;
        VrMode mode = Settings.LoadMode();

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
            ClientSize = new Size(600, 680);
            BackColor = Theme.Background;
            ForeColor = Theme.Text;
            try { Icon = LogoControl.MakeIcon(); } catch (Exception) { }

            logo.Dock = DockStyle.Top;
            logo.Height = 112;

            // Choix de la langue, en haut à droite du bandeau
            languageBox.DropDownStyle = ComboBoxStyle.DropDownList;
            languageBox.FlatStyle = FlatStyle.Flat;
            languageBox.BackColor = Theme.Card;
            languageBox.ForeColor = Theme.Text;
            languageBox.Width = 110;
            languageBox.Items.AddRange(Strings.Names);
            languageBox.SelectedIndex = Strings.Lang;
            languageBox.Location = new Point(600 - languageBox.Width - 16, 14);
            languageBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            languageBox.Cursor = Cursors.Hand;
            languageBox.SelectedIndexChanged += (s, e) =>
            {
                Strings.Lang = languageBox.SelectedIndex;
                Settings.SaveLanguage(Strings.Lang);
                ApplyTexts();
            };
            logo.Controls.Add(languageBox);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, Padding = new Padding(20, 4, 20, 8),
                ColumnCount = 1, RowCount = 7, BackColor = Theme.Background
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            // --- Encadré « Jeu »
            StyleTitle(gameTitle);
            StyleDetail(gameDetail, 24);
            var gameCard = Card(76, captionGame, gameTitle, gameDetail);

            // --- Encadré « Casque »
            StyleTitle(headsetTitle);
            StyleDetail(headsetDetail, 72);
            var headsetCard = Card(130, captionHeadset, headsetTitle, headsetDetail);

            // --- Encadré « Réglages » : mode VR + touche pour recentrer
            var modeRow = Row();
            modeRow.Controls.Add(modeLabel);
            StyleRadio(openXrRadio);
            StyleRadio(steamVrRadio);
            steamVrRadio.Margin = new Padding(14, 3, 0, 0);
            openXrRadio.Checked = mode == VrMode.OpenXR;
            steamVrRadio.Checked = mode == VrMode.SteamVR;
            openXrRadio.CheckedChanged += OnModeChanged;
            modeRow.Controls.Add(openXrRadio);
            modeRow.Controls.Add(steamVrRadio);

            var recenterRow = Row();
            recenterRow.Controls.Add(recenterLabel);
            recenterBox.DropDownStyle = ComboBoxStyle.DropDownList;
            recenterBox.FlatStyle = FlatStyle.Flat;
            recenterBox.BackColor = Theme.Background;
            recenterBox.ForeColor = Theme.Text;
            recenterBox.Width = 140;
            var savedKey = Settings.LoadRecenterKey();
            foreach (var k in Uevr.RecenterKeys)
            {
                recenterBox.Items.Add(Strings.T(k.Key));
                if (k.Value == savedKey) recenterBox.SelectedIndex = recenterBox.Items.Count - 1;
            }
            if (recenterBox.SelectedIndex < 0) recenterBox.SelectedIndex = 0;
            recenterBox.SelectedIndexChanged += (s, e) =>
                Settings.SaveRecenterKey(Uevr.RecenterKeys[recenterBox.SelectedIndex].Value);
            recenterRow.Controls.Add(recenterBox);
            var settingsCard = Card(108, captionSettings, modeRow, recenterRow);

            // --- Gros bouton rouge
            playButton.Font = Theme.Ui(15f, FontStyle.Bold);
            playButton.Height = 62;
            playButton.Dock = DockStyle.Top;
            playButton.FlatStyle = FlatStyle.Flat;
            playButton.FlatAppearance.BorderSize = 0;
            playButton.FlatAppearance.MouseOverBackColor = Theme.AccentHover;
            playButton.FlatAppearance.MouseDownBackColor = Theme.Accent;
            playButton.ForeColor = Color.White;
            playButton.Cursor = Cursors.Hand;
            playButton.Margin = new Padding(0, 12, 0, 4);
            playButton.Click += OnPlay;

            statusLabel.AutoSize = false; statusLabel.Dock = DockStyle.Top; statusLabel.Height = 26;
            statusLabel.TextAlign = ContentAlignment.MiddleCenter;
            statusLabel.Font = Theme.Ui(10f, FontStyle.Bold);
            statusLabel.ForeColor = Theme.Info;

            recheckButton.AutoSize = true;
            recheckButton.Anchor = AnchorStyles.None;
            recheckButton.FlatStyle = FlatStyle.Flat;
            recheckButton.FlatAppearance.BorderColor = Theme.CardBorder;
            recheckButton.FlatAppearance.MouseOverBackColor = Theme.Card;
            recheckButton.ForeColor = Theme.Text;
            recheckButton.BackColor = Theme.Background;
            recheckButton.Cursor = Cursors.Hand;
            recheckButton.Click += (s, e) => { StartGameSearch(); RefreshHeadset(); };

            footer.ForeColor = Grey; footer.AutoSize = false; footer.Dock = DockStyle.Top; footer.Height = 30;
            footer.TextAlign = ContentAlignment.MiddleCenter; footer.Font = Theme.Ui(8.5f);

            ApplyTexts();

            layout.Controls.Add(gameCard);
            layout.Controls.Add(headsetCard);
            layout.Controls.Add(settingsCard);
            layout.Controls.Add(playButton);
            layout.Controls.Add(statusLabel);
            layout.Controls.Add(recheckButton);
            layout.Controls.Add(footer);

            Controls.Add(layout);
            Controls.Add(logo);

            headsetTimer.Tick += (s, e) => RefreshHeadset();
            Load += (s, e) => { StartGameSearch(); RefreshHeadset(); headsetTimer.Start(); };
            FormClosed += (s, e) => headsetTimer.Stop();
            ResumeLayout(true);
        }

        /// <summary>Met tous les textes dans la langue choisie.</summary>
        void ApplyTexts()
        {
            logo.Subtitle = Strings.T("subtitle");
            logo.Invalidate();
            captionGame.Text = Strings.T("caption.game");
            captionHeadset.Text = Strings.T("caption.headset");
            captionSettings.Text = Strings.T("caption.settings");
            modeLabel.Text = Strings.T("vrmode");
            openXrRadio.Text = Strings.T("openxr");
            steamVrRadio.Text = "SteamVR";
            recenterLabel.Text = Strings.T("recenter");
            var keyIndex = recenterBox.SelectedIndex;
            for (var i = 0; i < Uevr.RecenterKeys.Length && i < recenterBox.Items.Count; i++)
                recenterBox.Items[i] = Strings.T(Uevr.RecenterKeys[i].Key);
            if (keyIndex >= 0) recenterBox.SelectedIndex = keyIndex;
            playButton.Text = Strings.T("play");
            recheckButton.Text = Strings.T("recheck");
            footer.Text = Strings.F("footer", version.Major + "." + version.Minor + "." + version.Build);
            if (!searchingGame && IsHandleCreated) ShowGame();
            if (IsHandleCreated) RefreshHeadset();
        }

        // ---------- Petits outils de mise en page ----------

        /// <summary>Encadré arrondi ; les éléments sont empilés de haut en bas.</summary>
        static CardPanel Card(int height, params Control[] items)
        {
            var card = new CardPanel { Dock = DockStyle.Top, Height = height, Margin = new Padding(0, 6, 0, 6) };
            for (var i = items.Length - 1; i >= 0; i--)
            {
                items[i].Dock = DockStyle.Top;
                if (items[i].BackColor != Theme.Background) items[i].BackColor = Theme.Card;
                card.Controls.Add(items[i]);
            }
            return card;
        }

        static Label Caption() => new Label
        {
            AutoSize = false, Height = 18, ForeColor = Theme.Accent,
            Font = Theme.Ui(8f, FontStyle.Bold), BackColor = Theme.Card
        };

        static FlowLayoutPanel Row() => new FlowLayoutPanel
        {
            Height = 34, WrapContents = false, BackColor = Theme.Card, Padding = new Padding(0, 4, 0, 0)
        };

        static Label RowLabel() => new Label
        {
            AutoSize = false, Width = 140, Height = 26, ForeColor = Theme.TextDim,
            TextAlign = ContentAlignment.MiddleLeft, BackColor = Theme.Card, Margin = new Padding(0, 0, 6, 0)
        };

        static void StyleRadio(RadioButton r)
        {
            r.AutoSize = true; r.ForeColor = Theme.Text; r.BackColor = Theme.Card;
            r.Margin = new Padding(0, 3, 0, 0); r.Cursor = Cursors.Hand;
        }

        static void StyleTitle(Label l)
        {
            l.AutoSize = false; l.Height = 28;
            l.AutoEllipsis = true; // « … » + bulle avec le texte complet si trop long
            l.Font = Theme.Ui(11.5f, FontStyle.Bold);
            l.BackColor = Theme.Card;
        }

        static void StyleDetail(Label l, int height)
        {
            l.AutoSize = false; l.Height = height;
            l.ForeColor = Grey; l.Padding = new Padding(24, 0, 0, 0);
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
            playButton.BackColor = CanPlay ? Theme.Accent : Theme.Disabled;
        }

        async void OnPlay(object sender, EventArgs e)
        {
            if (!CanPlay) return;
            running = true;
            UpdatePlayButton();
            openXrRadio.Enabled = steamVrRadio.Enabled = recheckButton.Enabled = recenterBox.Enabled = false;
            try
            {
                await VrLauncher.Run(game, headset.Mode, Uevr.RecenterKeys[recenterBox.SelectedIndex].Value,
                    text => statusLabel.Text = text);
                statusLabel.ForeColor = Green;
                MessageBox.Show(this,
                    Strings.T("done.title") + "\n\n" +
                    Strings.T("done.menu") + "\n" +
                    (recenterBox.SelectedIndex > 0 ? Strings.F("done.recenter", recenterBox.SelectedItem) + "\n" : "") +
                    Strings.T("done.camera") + "\n" +
                    Strings.T("done.settings") + "\n" +
                    Strings.T("done.brightness"),
                    "ACR VR", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (AntivirusException ex)
            {
                AppFolders.WriteLog("ERREUR : " + ex.Message);
                statusLabel.ForeColor = Red;
                statusLabel.Text = Strings.T("run.av.blocked");
                ShowAntivirusHelp(ex.Message);
            }
            catch (Exception ex)
            {
                AppFolders.WriteLog("ERREUR : " + ex);
                statusLabel.ForeColor = Red;
                statusLabel.Text = Strings.T("run.failed");
                MessageBox.Show(this, ex.Message + "\n\n" + Strings.F("run.details", AppFolders.Log),
                    "ACR VR", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                running = false;
                openXrRadio.Enabled = steamVrRadio.Enabled = recheckButton.Enabled = recenterBox.Enabled = true;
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
