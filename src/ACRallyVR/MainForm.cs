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
        readonly RadioButton openXrRadio = new RadioButton();
        readonly RadioButton steamVrRadio = new RadioButton();
        readonly Timer headsetTimer = new Timer { Interval = 3000 };

        GameInstall game;
        HeadsetStatus headset;
        bool searchingGame;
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
            ClientSize = new Size(600, 520);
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
                ColumnCount = 1, RowCount = 8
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
            layout.Controls.Add(playButton);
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

        bool CanPlay => game?.Executable != null && headset != null && headset.Ready;

        void UpdatePlayButton()
        {
            playButton.Enabled = CanPlay;
            playButton.BackColor = CanPlay ? Green : Color.FromArgb(190, 190, 190);
        }

        void OnPlay(object sender, EventArgs e)
        {
            // Étape 1 : la VR n'est pas encore branchée. On affiche ce qui a été détecté.
            MessageBox.Show(this,
                "Tout est prêt !\n\n" +
                "Jeu : " + game.Executable + "\n" +
                "Casque : " + headset.Title + "\n" +
                "Mode VR : " + (headset.Mode == VrMode.OpenXR ? "OpenXR" : "SteamVR") + "\n\n" +
                "(Version de test : le lancement en VR arrive à la prochaine étape.)",
                "ACRally-VR", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
