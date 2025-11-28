using System;
using System.Drawing;
using System.Windows.Forms;

namespace Light_Year
{
    public partial class DeathMenu : Form
    {
        int finalScore;

        public DeathMenu(int score)
        {
            finalScore = score;

            InitializeComponent();
            Width = 600;
            Height = 900;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            DoubleBuffered = true;

            string basePath = System.IO.Path.Combine(Application.StartupPath, "assets");

            // --- Fondo ---
            BackgroundImage = Image.FromFile(System.IO.Path.Combine(basePath, "fondo_restart.png"));
            BackgroundImageLayout = ImageLayout.Stretch;

            // --- Texto del score ---
            Label lblScore = new Label();
            lblScore.Text = "Score: " + finalScore;
            lblScore.ForeColor = Color.White;
            lblScore.Font = new Font("Arial", 32, FontStyle.Bold);
            lblScore.BackColor = Color.Transparent;
            lblScore.AutoSize = true;
            lblScore.Location = new Point(Width / 2 - 120, 200);

            Controls.Add(lblScore);

            // --- Botón Restart transparente usando PictureBox ---
            PictureBox btnRestart = new PictureBox();
            btnRestart.Size = new Size(250, 250);
            btnRestart.Location = new Point(Width / 2 - 125, 330);
            btnRestart.BackColor = Color.Transparent;
            btnRestart.Image = Image.FromFile(System.IO.Path.Combine(basePath, "restart.png"));
            btnRestart.SizeMode = PictureBoxSizeMode.StretchImage;
            btnRestart.Cursor = Cursors.Hand;

            btnRestart.Click += (s, e) =>
            {
                GameForm game = new GameForm();
                game.Show();
                Close();
            };

            Controls.Add(btnRestart);

            // --- Botón EXIT sin bordes ---
            Button btnExit = new Button();
            btnExit.Text = "SALIR";
            btnExit.Font = new Font("Arial", 24, FontStyle.Bold);
            btnExit.Size = new Size(250, 80);
            btnExit.Location = new Point(Width / 2 - 125, 620);

            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.BackColor = Color.FromArgb(60, 0, 0, 0); // leve transparencia
            btnExit.ForeColor = Color.White;

            btnExit.Click += (s, e) => Application.Exit();

            Controls.Add(btnExit);
        }
    }
}