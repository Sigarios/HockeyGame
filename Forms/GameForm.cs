using System;
using System.Drawing;
using System.Windows.Forms;

namespace HockeyGame2.Forms
{
    public partial class GameForm : Form
    {
        private float playerX, playerY;
        private const float playerRadius = 15;
        private const float playerSpeed = 5;
        private Rectangle rinkBounds;
        private Timer gameTimer;

        public GameForm()
        {
            InitializeComponent(); 
            this.DoubleBuffered = true;
            this.KeyPreview = true;
            this.Paint += GameForm_Paint;
            this.KeyDown += GameForm_KeyDown;

            int rinkLeft = 50;
            int rinkTop = 50;
            int rinkWidth = 700;
            int rinkHeight = 400;
            rinkBounds = new Rectangle(rinkLeft, rinkTop, rinkWidth, rinkHeight);

            playerX = rinkBounds.Left + rinkBounds.Width / 2;
            playerY = rinkBounds.Top + rinkBounds.Height / 2;

            gameTimer = new Timer();
            gameTimer.Interval = 16;
            gameTimer.Tick += GameTimer_Tick;
            gameTimer.Start();

            this.Size = new Size(800, 500);
            this.Text = "Hockey Game - Match";
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            Invalidate();
        }

        private void GameForm_KeyDown(object sender, KeyEventArgs e)
        {
            float moveX = 0, moveY = 0;
            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.A) moveX = -playerSpeed;
            if (e.KeyCode == Keys.Right || e.KeyCode == Keys.D) moveX = playerSpeed;
            if (e.KeyCode == Keys.Up || e.KeyCode == Keys.W) moveY = -playerSpeed;
            if (e.KeyCode == Keys.Down || e.KeyCode == Keys.S) moveY = playerSpeed;

            float newX = playerX + moveX;
            float newY = playerY + moveY;
            if (newX - playerRadius >= rinkBounds.Left && newX + playerRadius <= rinkBounds.Right)
                playerX = newX;
            if (newY - playerRadius >= rinkBounds.Top && newY + playerRadius <= rinkBounds.Bottom)
                playerY = newY;
        }

        private void GameForm_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.FillRectangle(Brushes.LightBlue, rinkBounds);
            g.DrawRectangle(Pens.Black, rinkBounds);

            int centerX = rinkBounds.Left + rinkBounds.Width / 2;
            int centerY = rinkBounds.Top + rinkBounds.Height / 2;
            g.DrawEllipse(Pens.Black, centerX - 50, centerY - 50, 100, 100);

            g.FillEllipse(Brushes.Red, playerX - playerRadius, playerY - playerRadius, playerRadius * 2, playerRadius * 2);
            g.DrawEllipse(Pens.Black, playerX - playerRadius, playerY - playerRadius, playerRadius * 2, playerRadius * 2);
        }
    }
}
