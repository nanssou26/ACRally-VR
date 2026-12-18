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
        readonly Timer headsetTimer = new Timer { Interval = 3000 };

        GameInstall game;
        HeadsetStatus headset;
        bool searchingGame;

        public MainForm()
        {
            Text = "ACRally-VR";
            Font = new Font("Segoe UI", 10f);
            AutoScaleMode = AutoScaleMode.Dpi;
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            ClientSize = new Size(560, 430);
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
                ColumnCount = 1, RowCount = 7
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            StyleTitle(gameTitle);
            StyleDetail(gameDetail, 36);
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

            var warning = new Label
            {
                Text = "La VR fonctionne en solo uniquement. Ne l'utilisez pas en multijoueur.",
                ForeColor = Grey, AutoSize = false, Dock = DockStyle.Top, Height = 24,
                TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 8.5f)
            };

            layout.Controls.Add(gameTitle);
            layout.Controls.Add(gameDetail);
            layout.Controls.Add(headsetTitle);
            layout.Controls.Add(headsetDetail);
            layout.Controls.Add(playButton);
            layout.Controls.Add(recheckButton);
            layout.Controls.Add(warning);

            Controls.Add(layout);
            Controls.Add(title);

            headsetTimer.Tick += (s, e) => RefreshHeadset();
            Load += (s, e) => { StartGameSearch(); RefreshHeadset(); headsetTimer.Start(); };
            FormClosed += (s, e) => headsetTimer.Stop();
        }

        static void StyleTitle(Label l)
        {
            l.AutoSize = false; l.Dock = DockStyle.Top; l.Height = 28;
            l.Font = new Font("Segoe UI", 11.5f, FontStyle.Bold);
            l.Margin = new Padding(0, 8, 0, 0);
        }

        static void StyleDetail(Label l, int height)
        {
            l.AutoSize = false; l.Dock = DockStyle.Top; l.Height = height;
            l.ForeColor = Grey; l.Margin = new Padding(22, 0, 0, 0);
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
                gameDetail.Text = game.Folder;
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

        // ---------- Casque ----------

        void RefreshHeadset()
        {
            Task.Run(() => HeadsetProbe.Check()).ContinueWith(t =>
            {
                if (t.IsFaulted || IsDisposed) return;
                headset = t.Result;
                headsetTitle.Text = (headset.Ready ? "✔  " : headset.Connection == Connection.None ? "✖  " : "!  ") + headset.Title;
                headsetTitle.ForeColor = headset.Ready ? Green : headset.Connection == Connection.None ? Red : Orange;
                headsetDetail.Text = headset.Advice;
                UpdatePlayButton();
            }, TaskScheduler.FromCurrentSynchronizationContext());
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
                "Mode VR choisi : " + headset.Runtime + "\n\n" +
                "(Version de test : le lancement en VR arrive à la prochaine étape.)",
                "ACRally-VR", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
