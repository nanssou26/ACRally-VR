using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ACRallyVR.Core;
using ACRallyVR.Platform;

namespace ACRallyVR.Ui
{
    /// <summary>
    /// Petite fenêtre « Appuyez sur le bouton de votre volant… » : le premier bouton
    /// enfoncé sur n'importe quel volant / manette est retenu.
    /// OK = bouton choisi (Result) ; Abort = « Retirer » ; Cancel = rien ne change.
    /// </summary>
    sealed class WheelCaptureForm : Form
    {
        readonly Timer timer = new Timer { Interval = 30 };
        readonly Label message = new Label();
        Dictionary<int, uint> baseline;

        public WheelBinding Result { get; private set; }

        public WheelCaptureForm(bool hasBinding)
        {
            Text = "ACR VR";
            AutoScaleDimensions = new SizeF(96f, 96f);
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = Theme.Ui(10f);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = MinimizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(420, 170);
            BackColor = Theme.Card;
            ForeColor = Theme.Text;

            message.Text = Strings.T("wheel.press");
            message.Dock = DockStyle.Top;
            message.Height = 100;
            message.Padding = new Padding(20, 20, 20, 0);
            message.TextAlign = ContentAlignment.MiddleCenter;

            var cancel = DarkButton(Strings.T("wheel.cancel"), DialogResult.Cancel);
            cancel.Location = new Point(ClientSize.Width - cancel.Width - 20, 118);
            CancelButton = cancel;
            Controls.Add(cancel);
            if (hasBinding)
            {
                var remove = DarkButton(Strings.T("wheel.clear"), DialogResult.Abort);
                remove.Location = new Point(20, 118);
                Controls.Add(remove);
            }
            Controls.Add(message);

            timer.Tick += (s, e) => Poll();
            Shown += (s, e) => timer.Start();
            FormClosed += (s, e) => timer.Stop();
        }

        static Button DarkButton(string text, DialogResult result)
        {
            var b = new Button
            {
                Text = text, DialogResult = result, FlatStyle = FlatStyle.Flat, Size = new Size(120, 32),
                BackColor = Theme.Background, ForeColor = Theme.Text, Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderColor = Theme.CardBorder;
            return b;
        }

        void Poll()
        {
            var now = Joysticks.ReadAll();
            if (now.Count == 0)
            {
                message.Text = Strings.T("wheel.press") + "\n\n" + Strings.T("wheel.nodevice");
                baseline = null;
                return;
            }
            if (baseline == null) { baseline = now; return; }   // boutons déjà enfoncés : ignorés

            foreach (var kv in now)
            {
                baseline.TryGetValue(kv.Key, out var before);
                var button = WheelBinding.NewlyPressed(before, kv.Value);
                if (button > 0)
                {
                    timer.Stop();
                    Result = new WheelBinding { Device = kv.Key, Button = button, Name = Joysticks.DeviceName(kv.Key) };
                    DialogResult = DialogResult.OK;
                    return;
                }
            }
            baseline = now;
        }
    }
}
