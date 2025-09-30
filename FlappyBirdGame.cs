using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace FlappyBirdGame
{
    public partial class FlappyBirdForm : Form
    {
        // Oyun değişkenleri
        private int birdY = 200;
        private int birdX = 100;
        private int birdVelocity = 0;
        private int gravity = 1;
        private int jumpStrength = -12;
        private int pipeSpeed = 6;
        private int score = 0;
        private bool gameRunning = false;
        private bool gameStarted = false;
        
        // Boru listesi
        private List<Rectangle> pipes = new List<Rectangle>();
        private int pipeWidth = 80;
        private int pipeGap = 200;
        private int pipeSpacing = 300;
        
        // Görsel kaynakları
        private Image birdImage;
        private Image backgroundImage;
        private Image groundImage;
        private Image pipeImage;
        private Image pipeDownImage;
        
        // Oyun bileşenleri
        private System.Windows.Forms.Timer gameTimer;
        private Random random = new Random();
        
        // Zemin pozisyonu
        private int groundY;
        private int groundX1 = 0;
        private int groundX2;

        public FlappyBirdForm()
        {
            InitializeComponent();
            
            // Double buffering aktif et (titreme önleme)
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | 
                         ControlStyles.UserPaint | 
                         ControlStyles.DoubleBuffer, true);
            this.UpdateStyles();
            
            LoadImages();
            InitializeGame();
        }

        private void InitializeComponent()
        {
            this.Text = "Flappy Bird";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.SkyBlue;
            this.KeyPreview = true;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            
            // Timer kurulumu
            gameTimer = new System.Windows.Forms.Timer();
            gameTimer.Interval = 30; // 33 FPS (daha stabil)
            gameTimer.Tick += GameTimer_Tick;
            
            // Olaylar
            this.KeyDown += FlappyBirdForm_KeyDown;
            this.Paint += FlappyBirdForm_Paint;
            
            groundY = this.Height - 120;
            groundX2 = this.Width;
        }

        private void LoadImages()
        {
            try
            {
                birdImage = Image.FromFile("images/bird.png");
                backgroundImage = Image.FromFile("images/background.png");
                groundImage = Image.FromFile("images/ground.png");
                pipeImage = Image.FromFile("images/pipe.png");
                pipeDownImage = Image.FromFile("images/pipedown.png");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Görsel dosyaları yüklenirken hata oluştu: " + ex.Message);
            }
        }

        private void InitializeGame()
        {
            birdY = 200;
            birdVelocity = 0;
            score = 0;
            pipes.Clear();
            gameRunning = false;
            gameStarted = false;
            
            // İlk boruları ekle
            for (int i = 0; i < 3; i++)
            {
                AddPipe(this.Width + i * pipeSpacing);
            }
        }

        private void AddPipe(int x)
        {
            int pipeHeight = random.Next(100, groundY - pipeGap - 100);
            
            // Üst boru
            pipes.Add(new Rectangle(x, 0, pipeWidth, pipeHeight));
            
            // Alt boru
            pipes.Add(new Rectangle(x, pipeHeight + pipeGap, pipeWidth, groundY - (pipeHeight + pipeGap)));
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            if (!gameRunning) return;

            bool needsRedraw = false;

            // Kuş fiziği
            birdVelocity += gravity;
            birdY += birdVelocity;
            needsRedraw = true;

            // Boruları hareket ettir
            for (int i = pipes.Count - 1; i >= 0; i--)
            {
                Rectangle pipe = pipes[i];
                pipe.X -= pipeSpeed;
                pipes[i] = pipe;
                needsRedraw = true;

                // Ekrandan çıkan boruları kaldır
                if (pipe.X + pipe.Width < 0)
                {
                    pipes.RemoveAt(i);
                }
            }

            // Yeni boru ekle
            if (pipes.Count > 0 && pipes[pipes.Count - 1].X < this.Width - pipeSpacing)
            {
                AddPipe(this.Width);
                needsRedraw = true;
            }

            // Zemin animasyonu
            groundX1 -= pipeSpeed;
            groundX2 -= pipeSpeed;
            
            if (groundX1 <= -this.Width)
            {
                groundX1 = groundX2 + this.Width;
                needsRedraw = true;
            }
            if (groundX2 <= -this.Width)
            {
                groundX2 = groundX1 + this.Width;
                needsRedraw = true;
            }

            // Çarpışma kontrolü
            CheckCollisions();

            // Skor hesaplama
            foreach (Rectangle pipe in pipes)
            {
                if (pipe.Y == 0 && pipe.X + pipe.Width == birdX && pipe.X + pipe.Width < birdX + 10)
                {
                    score++;
                    needsRedraw = true;
                }
            }

            // Sadece gerektiğinde ekranı yeniden çiz
            if (needsRedraw)
            {
                this.Invalidate();
            }
        }

        private void CheckCollisions()
        {
            Rectangle birdRect = new Rectangle(birdX, birdY, 40, 30);

            // Zemin ve tavan kontrolü
            if (birdY <= 0 || birdY >= groundY - 30)
            {
                GameOver();
                return;
            }

            // Boru çarpışması
            foreach (Rectangle pipe in pipes)
            {
                if (birdRect.IntersectsWith(pipe))
                {
                    GameOver();
                    return;
                }
            }
        }

        private void GameOver()
        {
            gameRunning = false;
            gameTimer.Stop();
            
            string message = $"Oyun Bitti!\nSkorunuz: {score}\n\nYeniden oynamak için SPACE tuşuna basın.";
            MessageBox.Show(message, "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Information);
            
            InitializeGame();
        }

        private void FlappyBirdForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                if (!gameStarted)
                {
                    gameStarted = true;
                    gameRunning = true;
                    gameTimer.Start();
                }
                
                if (gameRunning)
                {
                    birdVelocity = jumpStrength;
                }
            }
            
            if (e.KeyCode == Keys.R && !gameRunning)
            {
                InitializeGame();
            }
        }

        private void FlappyBirdForm_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            
            // Arkaplan çiz
            if (backgroundImage != null)
            {
                g.DrawImage(backgroundImage, 0, 0, this.Width, this.Height);
            }

            // Boruları çiz
            foreach (Rectangle pipe in pipes)
            {
                if (pipe.Y == 0) // Üst boru (ters pipe kullan)
                {
                    if (pipeDownImage != null)
                        g.DrawImage(pipeDownImage, pipe);
                    else
                        g.FillRectangle(Brushes.Green, pipe);
                }
                else // Alt boru (düz pipe kullan)
                {
                    if (pipeImage != null)
                        g.DrawImage(pipeImage, pipe);
                    else
                        g.FillRectangle(Brushes.Green, pipe);
                }
            }

            // Zemin çiz
            if (groundImage != null)
            {
                g.DrawImage(groundImage, groundX1, groundY, this.Width, 120);
                g.DrawImage(groundImage, groundX2, groundY, this.Width, 120);
            }
            else
            {
                g.FillRectangle(Brushes.SaddleBrown, 0, groundY, this.Width, 120);
            }

            // Kuş çiz
            if (birdImage != null)
            {
                g.DrawImage(birdImage, birdX, birdY, 40, 30);
            }
            else
            {
                g.FillEllipse(Brushes.Yellow, birdX, birdY, 40, 30);
            }

            // Skor çiz
            using (Font font = new Font("Arial", 24, FontStyle.Bold))
            {
                g.DrawString($"Skor: {score}", font, Brushes.White, 10, 10);
                
                if (!gameStarted)
                {
                    string startText = "SPACE tuşuna basarak başlayın!";
                    SizeF textSize = g.MeasureString(startText, font);
                    g.DrawString(startText, font, Brushes.White, 
                        (this.Width - textSize.Width) / 2, 
                        (this.Height - textSize.Height) / 2);
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                gameTimer?.Dispose();
                birdImage?.Dispose();
                backgroundImage?.Dispose();
                groundImage?.Dispose();
                pipeImage?.Dispose();
                pipeDownImage?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}