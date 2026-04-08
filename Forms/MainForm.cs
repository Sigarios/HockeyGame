using System;
using System.Windows.Forms;

namespace HockeyGame2.Forms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent(); // теперь этот метод существует
            this.Text = "Hockey Game - Main Menu";
            this.Size = new System.Drawing.Size(400, 300);
            this.StartPosition = FormStartPosition.CenterScreen;

            Button startButton = new Button
            {
                Text = "Start Game",
                Size = new System.Drawing.Size(150, 50),
                Location = new System.Drawing.Point(125, 100)
            };
            startButton.Click += StartButton_Click;
            this.Controls.Add(startButton);
        }

        private void StartButton_Click(object sender, EventArgs e)
        {
            GameForm gameForm = new GameForm();
            gameForm.Show();
            this.Hide();
        }
    }
}
