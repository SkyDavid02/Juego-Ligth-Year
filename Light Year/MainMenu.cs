using System;
using System.Drawing;
using System.Windows.Forms;
using WMPLib;

namespace Light_Year
{
    public partial class MainMenu : Form
    {
        WindowsMediaPlayer menuMusic = new WindowsMediaPlayer();

        public MainMenu()
        {
            InitializeComponent();
            Width = 600;
            Height = 900;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            DoubleBuffered = true;

            string basePath = System.IO.Path.Combine(Application.StartupPath, "assets");

            // --- Música del menú ---
            menuMusic.URL = System.IO.Path.Combine(basePath, "Wii.wav");
            menuMusic.settings.setMode("loop", true);
            menuMusic.settings.volume = 50;
            menuMusic.controls.play();

            // --- Fondo del menú ---
            BackgroundImage = Image.FromFile(System.IO.Path.Combine(basePath, "fondo_play.png"));
            BackgroundImageLayout = ImageLayout.Stretch;

            // --- Título del juego ---
            Label lblTitle = new Label();
            lblTitle.Text = "LIGHT YEAR";
            lblTitle.Font = new Font("Arial", 42, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.AutoSize = false;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Size = new Size(600, 100);
            lblTitle.Location = new Point(0, 120);

            Controls.Add(lblTitle);

            // --- Botón Play transparente usando PictureBox ---
            PictureBox btnPlay = new PictureBox();
            btnPlay.Size = new Size(250, 250);
            btnPlay.Location = new Point(Width / 2 - 125, Height / 2 + 40);
            btnPlay.Image = Image.FromFile(System.IO.Path.Combine(basePath, "play.png"));
            btnPlay.SizeMode = PictureBoxSizeMode.StretchImage;
            btnPlay.BackColor = Color.Transparent; // transparencia REAL

            btnPlay.Cursor = Cursors.Hand; // mano al pasar el mouse

            btnPlay.Click += (s, e) =>
            {
                menuMusic.controls.stop();

                GameForm game = new GameForm();
                game.Show();
                Hide();
            };

            Controls.Add(btnPlay);
        }
    }
}