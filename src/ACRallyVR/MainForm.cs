using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using ACRallyVR.Core;
using ACRallyVR.Platform;

namespace ACRallyVR
{
    /// <summary>Fenêtre principale : un seul gros bouton, deux voyants (jeu, casque).</summary>
    public sealed class MainForm : Form
    {
        static readonly Color Green = Color.FromArgb(46, 160, 67);
        static readonly Color Red = Color.FromArgb(207, 34, 46);
        static readonly Color Orange = Color.FromArgb(210, 120, 0);
        static readonly Color Grey = Color.FromArgb(110, 110, 110);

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
        readonly Timer headsetTimer = new Timer { Interval = 3000 };

        GameInstall game;
        HeadsetStatus headset;
        bool searchingGame;
        bool running;
        VrMode mode = Settings.LoadMode();

        public MainForm()
        {
            Text = "ACRally-VR";
            SuspendLayout();
            // Tailles écrites pour un écran à 100 % : Windows les agrandit
            // automatiquement à 125 % / 150 % (sinon les textes sont coupés).
            AutoScaleDimensions = new SizeF(96f, 96f);
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = new Font("Segoe UI", 10f);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            ClientSize = new Size(600, 600);
            BackColor = Color.White;

            var title = new Label
            {
                Text = "Assetto Corsa Rally en VR",
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                AutoSize = false, Dock = DockStyle.Top, Height = 44,
                TextAlign = ContentAlignment.MiddleCenter
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, Padding = new Padding(20, 6, 20, 10),
                ColumnCount = 1, RowCount = 10
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            StyleTitle(gameTitle);
            StyleDetail(gameDetail, 26);
            StyleTitle(headsetTitle);
            StyleDetail(headsetDetail, 96);

            playButton.Text = "Jouer en VR";
            playButton.Font = new Font("Segoe UI", 15f, FontStyle.Bold);
            playButton.Height = 58;
            playButton.Dock = DockStyle.Top;
            playButton.FlatStyle = FlatStyle.Flat;
            playButton.FlatAppearance.BorderSize = 0;
            playButton.ForeColor = Color.White;
            playButton.Margin = new Padding(0, 10, 0, 4);
            playButton.Click += OnPlay;

            recheckButton.Text = "Revérifier";
            recheckButton.AutoSize = true;
            recheckButton.Anchor = AnchorStyles.None;
            recheckButton.Click += (s, e) => { StartGameSearch(); RefreshHeadset(); };

            // Choix du mode VR (OpenXR recommandé, SteamVR en option).
            var modePanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top, Height = 34, WrapContents = false,
                Margin = new Padding(18, 4, 0, 0)
            };
            var modeLabel = new Label { Text = "Mode VR :", AutoSize = true, Margin = new Padding(0, 6, 8, 0) };
            openXrRadio.Text = "OpenXR (recommandé)";
            openXrRadio.AutoSize = true;
            steamVrRadio.Text = "SteamVR";
            steamVrRadio.AutoSize = true;
            steamVrRadio.Margin = new Padding(16, 3, 0, 0);
            openXrRadio.Checked = mode == VrMode.OpenXR;
            steamVrRadio.Checked = mode == VrMode.SteamVR;
            openXrRadio.CheckedChanged += OnModeChanged;
            modePanel.Controls.Add(modeLabel);
            modePanel.Controls.Add(openXrRadio);
            modePanel.Controls.Add(steamVrRadio);

            // Touche pour recentrer la vue VR (plus pratique que le menu UEVR).
            var recenterPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top, Height = 34, WrapContents = false,
                Margin = new Padding(18, 0, 0, 0)
            };
            var recenterLabel = new Label { Text = "Touche pour recentrer la vue :", AutoSize = true, Margin = new Padding(0, 6, 8, 0) };
            recenterBox.DropDownStyle = ComboBoxStyle.DropDownList;
            recenterBox.Width = 140;
            var savedKey = Settings.LoadRecenterKey();
            foreach (var k in Uevr.RecenterKeys)
            {
                recenterBox.Items.Add(k.Key);
                if (k.Value == savedKey) recenterBox.SelectedIndex = recenterBox.Items.Count - 1;
            }
            if (recenterBox.SelectedIndex < 0) recenterBox.SelectedIndex = 0;
            recenterBox.SelectedIndexChanged += (s, e) =>
                Settings.SaveRecenterKey(Uevr.RecenterKeys[recenterBox.SelectedIndex].Value);
            recenterPanel.Controls.Add(recenterLabel);
            recenterPanel.Controls.Add(recenterBox);

            var warning = new Label
            {
                Text = "La VR fonctionne en solo uniquement. Ne l'utilisez pas en multijoueur.",
                ForeColor = Grey, AutoSize = false, Dock = DockStyle.Top, Height = 40,
                TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 8.5f)
            };

            layout.Controls.Add(gameTitle);
            layout.Controls.Add(gameDetail);
            layout.Controls.Add(headsetTitle);
            layout.Controls.Add(headsetDetail);
            layout.Controls.Add(modePanel);
            layout.Controls.Add(recenterPanel);
            statusLabel.AutoSize = false; statusLabel.Dock = DockStyle.Top; statusLabel.Height = 26;
            statusLabel.TextAlign = ContentAlignment.MiddleCenter;
            statusLabel.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            statusLabel.ForeColor = Color.FromArgb(30, 90, 170);
            layout.Controls.Add(playButton);
            layout.Controls.Add(statusLabel);
            layout.Controls.Add(recheckButton);
            layout.Controls.Add(warning);

            Controls.Add(layout);
            Controls.Add(title);

            headsetTimer.Tick += (s, e) => RefreshHeadset();
            Load += (s, e) => { StartGameSearch(); RefreshHeadset(); headsetTimer.Start(); };
            FormClosed += (s, e) => headsetTimer.Stop();
            ResumeLayout(true);
        }

        static void StyleTitle(Label l)
        {
            l.AutoSize = false; l.Dock = DockStyle.Top; l.Height = 30;
            l.AutoEllipsis = true; // « … » + bulle avec le texte complet si trop long
            l.Font = new Font("Segoe UI", 11.5f, FontStyle.Bold);
            l.Margin = new Padding(0, 8, 0, 0);
        }

        static void StyleDetail(Label l, int height)
        {
            l.AutoSize = false; l.Dock = DockStyle.Top; l.Height = height;
            l.ForeColor = Grey; l.Margin = new Padding(22, 0, 0, 0);
            l.AutoEllipsis = true;
        }

        // ---------- Jeu ----------

        void StartGameSearch()
        {
            if (searchingGame) return;
            searchingGame = true;
            gameTitle.Text = "…  Recherche du jeu";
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
                gameTitle.Text = "✔  Assetto Corsa Rally trouvé";
                gameTitle.ForeColor = Green;
                gameDetail.Text = ShortPath(game.Folder);
            }
            else if (game != null)
            {
                gameTitle.Text = "✖  Jeu trouvé, mais incomplet";
                gameTitle.ForeColor = Red;
                gameDetail.Text = "Dans Steam : clic droit sur le jeu → Propriétés → Fichiers installés → Vérifier l'intégrité.";
            }
            else
            {
                gameTitle.Text = "✖  Assetto Corsa Rally introuvable";
                gameTitle.ForeColor = Red;
                gameDetail.Text = "Installez le jeu avec Steam, puis cliquez sur « Revérifier ».";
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
            playButton.BackColor = CanPlay ? Green : Color.FromArgb(190, 190, 190);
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
                    "La VR est activée ! Mettez votre casque.\n\n" +
                    "• Menu VR (réglages) : touche Inser du clavier, ou L3 + R3 à la manette.\n" +
                    (recenterBox.SelectedIndex > 0 ? "• Recentrer la vue : touche " + recenterBox.SelectedItem + ".\n" : "") +
                    "• Si l'image est mal placée dans la voiture : réglez la caméra dans le menu pause du jeu.\n" +
                    "• Luminosité, HDR et génération d'images sont réglés pour la VR. " +
                    "Vos réglages habituels reviennent quand vous quittez le jeu (gardez ACRally-VR ouvert).\n" +
                    "• Image trop claire ou trop sombre ? Changez la luminosité dans le jeu : " +
                    "elle sera retenue pour vos prochaines sessions VR.",
                    "ACRally-VR", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (AntivirusException ex)
            {
                AppFolders.WriteLog("ERREUR : " + ex.Message);
                statusLabel.ForeColor = Red;
                statusLabel.Text = "Bloqué par l'antivirus.";
                ShowAntivirusHelp(ex.Message);
            }
            catch (Exception ex)
            {
                AppFolders.WriteLog("ERREUR : " + ex);
                statusLabel.ForeColor = Red;
                statusLabel.Text = "La VR n'a pas pu être activée.";
                MessageBox.Show(this, ex.Message + "\n\nDétails dans : " + AppFolders.Log,
                    "ACRally-VR", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                "\n\nOuvrir Sécurité Windows maintenant ?",
                "ACRally-VR – Antivirus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes) return;
            try { System.Diagnostics.Process.Start("windowsdefender://threatsettings"); }
            catch (Exception)
            {
                try { System.Diagnostics.Process.Start("windowsdefender:"); } catch (Exception) { }
            }
        }
    }
}
