using System;
using System.Collections.Generic;
using System.Drawing;
using System.Media;
using System.Windows.Forms;
using WMPLib;

namespace Light_Year
{
    public partial class GameForm : Form
    {
        //Juan David Perez Avila
        const int SCREEN_W = 600;
        const int SCREEN_H = 900;

        // tamaños base
        int PLATFORM_WIDTH = 160;
        int PLATFORM_HEIGHT = 36;

        int PLAYER_W = 56;
        int PLAYER_H = 64;

        //Musica
        WindowsMediaPlayer musicPlayer = new WindowsMediaPlayer();
        SoundPlayer sndDeath;

        string musicLevel1;
        string musicLevel2;
        string musicLevel3;
        int currentMusicLevel = 0;

        Random rng = new Random();

        Image imgAstronaut;
        Image imgPlatTierra;
        Image imgPlatNube;
        Image imgPlatEspacio;

        Image imgFondoTierra;
        Image imgFondoCielo;
        Image imgFondoEspacio;

        // Coin
        Image imgCoin;
        int coinCount = 0;

        int PLATFORM_REAL_HEIGHT;
        int PLAYER_REAL_FEET;

        int score = 0;
        float worldOffset = 0;

        float playerX = SCREEN_W / 2 - 80 / 2;
        float playerY = SCREEN_H - 150;
        float velY = 0;
        float velX = 0;
        float moveSpeed = 4f;
        float friction = 0.85f;
        bool grounded = false;

        private Timer loopTimer = new Timer();

        int level = 1;
        float speedMultiplier = 1f;

        class Platform
        {
            public float x, y;
            public float speedX;
            public Image sprite;
            public bool isCurrent = false;
        }

        class Coin
        {
            public float x, y;
            public bool collected = false;
        }

        List<Platform> platforms = new List<Platform>();
        List<Coin> coins = new List<Coin>();

        public GameForm()
        {
            InitializeComponent();
            DoubleBuffered = true;

            Width = SCREEN_W;
            Height = SCREEN_H;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            LoadAssetsAndTrim();

            string basePath = System.IO.Path.Combine(Application.StartupPath, "assets");

            // Asignar rutas ----
            musicLevel1 = System.IO.Path.Combine(basePath, "Jumper.wav");
            musicLevel2 = System.IO.Path.Combine(basePath, "Bloodlust.wav");
            musicLevel3 = System.IO.Path.Combine(basePath, "SLAUGHTERHOUSE.wav");

            musicPlayer.URL = musicLevel1;
            currentMusicLevel = 1;
            musicPlayer.settings.setMode("loop", true);
            musicPlayer.settings.volume = 50;
            musicPlayer.controls.play();

            sndDeath = new SoundPlayer(System.IO.Path.Combine(basePath, "Mario.wav"));

            GenerateInitialPlatforms();

            if (platforms.Count > 0)
            {
                var first = platforms[0];
                playerX = first.x + (PLATFORM_WIDTH / 2f) - (PLAYER_W / 2f);
                playerY = first.y - PLAYER_H;
            }

            loopTimer.Interval = 16;
            loopTimer.Tick += GameLoop;
            loopTimer.Start();
        }

        Bitmap TrimTransparent(Bitmap src)
        {
            int minX = src.Width, minY = src.Height;
            int maxX = 0, maxY = 0;

            for (int y = 0; y < src.Height; y++)
            {
                for (int x = 0; x < src.Width; x++)
                {
                    if (src.GetPixel(x, y).A > 10)
                    {
                        if (x < minX) minX = x;
                        if (y < minY) minY = y;
                        if (x > maxX) maxX = x;
                        if (y > maxY) maxY = y;
                    }
                }
            }

            if (maxX < minX || maxY < minY)
                return src;

            int w = maxX - minX + 1;
            int h = maxY - minY + 1;
            Bitmap trimmed = new Bitmap(w, h);
            using (Graphics g = Graphics.FromImage(trimmed))
            {
                g.DrawImage(src, new Rectangle(0, 0, w, h),
                    new Rectangle(minX, minY, w, h), GraphicsUnit.Pixel);
            }
            return trimmed;
        }

        int GetBottomOpaquePixel(Image img)
        {
            using (Bitmap bmp = new Bitmap(img))
            {
                for (int y = bmp.Height - 1; y >= 0; y--)
                {
                    for (int x = 0; x < bmp.Width; x++)
                        if (bmp.GetPixel(x, y).A > 10)
                            return y;
                }
                return bmp.Height - 1;
            }
        }

        void LoadAssetsAndTrim()
        {
            string basePath = System.IO.Path.Combine(Application.StartupPath, "assets");

            Bitmap a = (Bitmap)Image.FromFile(System.IO.Path.Combine(basePath, "astronaut.png"));
            Bitmap pT = (Bitmap)Image.FromFile(System.IO.Path.Combine(basePath, "plataforma_tierra.png"));
            Bitmap pN = (Bitmap)Image.FromFile(System.IO.Path.Combine(basePath, "plataforma_nube.png"));
            Bitmap pE = (Bitmap)Image.FromFile(System.IO.Path.Combine(basePath, "plataforma_espacio.png"));

            imgAstronaut = TrimTransparent(a);
            imgPlatTierra = TrimTransparent(pT);
            imgPlatNube = TrimTransparent(pN);
            imgPlatEspacio = TrimTransparent(pE);

            imgFondoTierra = Image.FromFile(System.IO.Path.Combine(basePath, "fondo_tierra.png"));
            imgFondoCielo = Image.FromFile(System.IO.Path.Combine(basePath, "fondo_cielo.png"));
            imgFondoEspacio = Image.FromFile(System.IO.Path.Combine(basePath, "fondo_espacio.png"));

            imgCoin = Image.FromFile(System.IO.Path.Combine(basePath, "coin.png"));

            PLATFORM_WIDTH = Math.Min(160, imgPlatTierra.Width);
            PLATFORM_HEIGHT = Math.Min(36, imgPlatTierra.Height);

            PLAYER_W = Math.Min(56, imgAstronaut.Width);
            PLAYER_H = Math.Min(64, imgAstronaut.Height);

            PLATFORM_REAL_HEIGHT = GetBottomOpaquePixel(imgPlatTierra) + 1;
            PLAYER_REAL_FEET = GetBottomOpaquePixel(imgAstronaut) + 1;
        }

        void GenerateInitialPlatforms()
        {
            platforms.Clear();
            float y = SCREEN_H - 100;

            for (int i = 0; i < 10; i++)
            {
                var p = new Platform()
                {
                    x = (i == 0) ? (SCREEN_W / 2 - PLATFORM_WIDTH / 2)
                                : rng.Next(50, SCREEN_W - PLATFORM_WIDTH - 50),

                    y = y - i * 140,
                    sprite = imgPlatTierra,
                    speedX = (i == 0) ? 0
                        : (float)(rng.NextDouble() * 2 + 1) * (rng.Next(0, 2) == 0 ? -1 : 1),

                    isCurrent = (i == 0)
                };

                platforms.Add(p);

                // coin con 30% probabilidad
                if (rng.Next(0, 100) < 30)
                {
                    coins.Add(new Coin()
                    {
                        x = p.x + PLATFORM_WIDTH / 2 - 16,
                        y = p.y - 40
                    });
                }
            }
        }

        void AddNewPlatform()
        {
            Image sprite;
            if (Math.Abs(worldOffset) < 3000) sprite = imgPlatTierra;
            else if (Math.Abs(worldOffset) < 8000) sprite = imgPlatNube;
            else sprite = imgPlatEspacio;

            Platform p = new Platform()
            {
                x = rng.Next(50, SCREEN_W - PLATFORM_WIDTH - 50),
                y = -140,
                sprite = sprite,
                speedX = (float)(rng.NextDouble() * 2 + 1) * (rng.Next(0, 2) == 0 ? -1 : 1)
            };

            platforms.Add(p);

            // coin con 30% probabilidad
            if (rng.Next(0, 100) < 30)
            {
                coins.Add(new Coin()
                {
                    x = p.x + PLATFORM_WIDTH / 2 - 16,
                    y = p.y - 40
                });
            }
        }

        private void GameLoop(object sender, EventArgs e)
        {
            // gravedad
            velY += 0.65f;
            playerY += velY;
            grounded = false;

            Platform current = null;

            // COLISIÓN
            foreach (var p in platforms)
            {
                float playerFeetY = playerY + PLAYER_H;

                if (playerFeetY >= p.y &&
                    playerFeetY <= p.y + PLATFORM_HEIGHT &&
                    playerX + PLAYER_W > p.x &&
                    playerX < p.x + PLATFORM_WIDTH &&
                    velY > 0)
                {
                    playerY = p.y - PLAYER_H;
                    velY = 0;
                    grounded = true;

                    foreach (var pl in platforms) pl.isCurrent = false;
                    p.isCurrent = true;
                    current = p;
                }
            }

            if (grounded)
            {
                if (Math.Abs(worldOffset) < 3000)
                {
                    level = 1;
                    speedMultiplier = 2.2f;
                }
                else if (Math.Abs(worldOffset) < 8000)
                {
                    level = 2;
                    speedMultiplier = 4.2f;
                }
                else
                {
                    level = 3;
                    speedMultiplier = 6.7f;
                }

                SetMusicForLevel(level);
            }

            // movimiento horizontal
            playerX += velX;

            if (grounded)
                velX *= friction;

            // mover plataformas
            foreach (var p in platforms)
            {
                p.x += p.speedX * speedMultiplier;

                if (p.x <= 0 || p.x + PLATFORM_WIDTH >= SCREEN_W)
                    p.speedX *= -1;

                if (p.isCurrent && grounded)
                {
                    playerX += p.speedX * speedMultiplier;
                }
            }

            // Colisión con coins
            foreach (var c in coins)
            {
                if (!c.collected)
                {
                    if (playerX + PLAYER_W > c.x &&
                        playerX < c.x + 32 &&
                        playerY + PLAYER_H > c.y &&
                        playerY < c.y + 32)
                    {
                        c.collected = true;
                        coinCount++;
                    }
                }
            }

            // MUERTE
            if (!grounded && playerY > SCREEN_H + 150)
            {
                loopTimer.Stop();

                musicPlayer.controls.stop();
                sndDeath.Play();

                this.Hide();
                DeathMenu dm = new DeathMenu(score);
                dm.Show();
                return;
            }

            // SUBIR MUNDO
            if (playerY < SCREEN_H / 2)
            {
                float diff = (SCREEN_H / 2) - playerY;
                playerY = SCREEN_H / 2;
                worldOffset -= diff;

                foreach (var p in platforms) p.y += diff;
                foreach (var c in coins) c.y += diff;

                score = (int)(Math.Abs(worldOffset) / 10);

                if (platforms.Count > 0 && platforms[platforms.Count - 1].y > 0)
                    AddNewPlatform();
            }

            // eliminar plataformas viejas
            for (int i = platforms.Count - 1; i >= 0; i--)
                if (platforms[i].y > SCREEN_H + 200)
                    platforms.RemoveAt(i);

            Invalidate();
        }

        void SetMusicForLevel(int newLevel)
        {
            if (newLevel == currentMusicLevel)
                return;

            string newSong = musicLevel1;

            if (newLevel == 1) newSong = musicLevel1;
            else if (newLevel == 2) newSong = musicLevel2;
            else newSong = musicLevel3;

            musicPlayer.URL = newSong;
            musicPlayer.controls.play();

            currentMusicLevel = newLevel;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (grounded)
            {
                velY = -14;
                grounded = false;

                for (int i = platforms.Count - 1; i >= 0; i--)
                    if (platforms[i].isCurrent)
                    {
                        platforms.RemoveAt(i);
                        break;
                    }
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
                velX = -moveSpeed;

            if (e.KeyCode == Keys.Right)
                velX = moveSpeed;

            if (e.KeyCode == Keys.Space && grounded)
            {
                velY = -14;
                grounded = false;

                for (int i = platforms.Count - 1; i >= 0; i--)
                    if (platforms[i].isCurrent)
                    {
                        platforms.RemoveAt(i);
                        break;
                    }
            }
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.Right)
                velX = 0;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;

            Image fondo = imgFondoTierra;

            if (Math.Abs(worldOffset) < 3000) fondo = imgFondoTierra;
            else if (Math.Abs(worldOffset) < 8000) fondo = imgFondoCielo;
            else fondo = imgFondoEspacio;

            g.DrawImage(fondo, 0, 0, SCREEN_W, SCREEN_H);

            // plataformas
            foreach (var p in platforms)
                g.DrawImage(p.sprite, p.x, p.y, PLATFORM_WIDTH, PLATFORM_HEIGHT);

            // coins
            foreach (var c in coins)
                if (!c.collected)
                    g.DrawImage(imgCoin, c.x, c.y, 50, 50);

            // jugador
            g.DrawImage(imgAstronaut, playerX, playerY, PLAYER_W, PLAYER_H);

            // UI Score
            g.DrawString("Score: " + score,
                new Font("Arial", 22, FontStyle.Bold),
                Brushes.White, 20, 20);

            // UI Coins
            g.DrawString("Coins: " + coinCount,
                new Font("Arial", 20, FontStyle.Bold),
                Brushes.Yellow, 20, 60);
        }
    }
}
