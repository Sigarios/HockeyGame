using System;
using System.Drawing;
using System.Windows.Forms;

namespace HockeyGame2.Forms
{
    public partial class GameForm : Form
    {
        private Controller gameCtrl;
        private Timer loopTimer;
        private Rectangle pitch;
        private Rectangle gateLeft;
        private Rectangle gateRight;
        private bool btnW, btnA, btnS, btnD;

        public GameForm()
        {
            InitializeComponent();
            DoubleBuffered = true;
            KeyPreview = true;

            pitch = new Rectangle(50, 50, 700, 400);
            gateLeft = new Rectangle(40, 210, 10, 80);
            gateRight = new Rectangle(750, 210, 10, 80);

            gameCtrl = new Controller(pitch, gateLeft, gateRight);

            loopTimer = new Timer { Interval = 16 };
            loopTimer.Tick += (s, e) => { gameCtrl.ProcessFrame(btnW, btnA, btnS, btnD); Invalidate(); };
            loopTimer.Start();

            KeyDown += OnPress;
            KeyUp += OnRelease;
            Paint += OnRender;
            ClientSize = new Size(800, 500);
            Text = "Ice Arena";
        }

        private void OnPress(object s, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W || e.KeyCode == Keys.Up) btnW = true;
            if (e.KeyCode == Keys.A || e.KeyCode == Keys.Left) btnA = true;
            if (e.KeyCode == Keys.S || e.KeyCode == Keys.Down) btnS = true;
            if (e.KeyCode == Keys.D || e.KeyCode == Keys.Right) btnD = true;
            if (e.KeyCode == Keys.Space)
            {
                gameCtrl.ExecutePass(btnW, btnA, btnS, btnD);
            }
        }

        private void OnRelease(object s, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W || e.KeyCode == Keys.Up) btnW = false;
            if (e.KeyCode == Keys.A || e.KeyCode == Keys.Left) btnA = false;
            if (e.KeyCode == Keys.S || e.KeyCode == Keys.Down) btnS = false;
            if (e.KeyCode == Keys.D || e.KeyCode == Keys.Right) btnD = false;
        }

        private void OnRender(object s, PaintEventArgs e)
        {
            var gfx = e.Graphics;
            gfx.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            gfx.FillRectangle(Brushes.WhiteSmoke, pitch);
            gfx.DrawRectangle(Pens.DarkBlue, pitch);
            gfx.FillRectangle(Brushes.DarkGray, gateLeft);
            gfx.DrawRectangle(Pens.Black, gateLeft);
            gfx.FillRectangle(Brushes.DarkGray, gateRight);
            gfx.DrawRectangle(Pens.Black, gateRight);

            foreach (var athlete in gameCtrl.Roster)
            {
                using (var br = new SolidBrush(athlete.Color))
                    gfx.FillEllipse(br, athlete.X - athlete.Radius, athlete.Y - athlete.Radius, athlete.Radius * 2, athlete.Radius * 2);

                if (athlete.IsUserControlled)
                    gfx.DrawEllipse(Pens.Orange, athlete.X - athlete.Radius - 3, athlete.Y - athlete.Radius - 3, athlete.Radius * 2 + 6, athlete.Radius * 2 + 6);
            }

            var item = gameCtrl.GamePuck;
            gfx.FillEllipse(Brushes.Black, item.X - item.Radius, item.Y - item.Radius, item.Radius * 2, item.Radius * 2);

            int sec = gameCtrl.TicksRemaining / 60;
            gfx.DrawString($"Home: {gameCtrl.ScoreUser} - Away: {gameCtrl.ScoreAI}   Clock: {sec / 60:D2}:{sec % 60:D2}", new Font("Consolas", 14, FontStyle.Bold), Brushes.Black, 250, 10);
        }
    }
}