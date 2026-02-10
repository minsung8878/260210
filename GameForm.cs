using System;
using System.Drawing;
using System.Windows.Forms;

namespace ShepherdGame
{
    public class GameForm : Form
    {
        private GameManager gameManager;
        private EntityManager entityManager;
        private InputManager inputManager;
        private UIManager uiManager;
        private System.Windows.Forms.Timer gameTimer;
        private System.Diagnostics.Stopwatch stopwatch;
        private double lastTime;

        public GameForm()
        {
            this.Text = "Shepherd Game";
            this.ClientSize = new Size(800, 600);
            this.DoubleBuffered = true;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            entityManager = new EntityManager();
            gameManager = new GameManager(entityManager);
            inputManager = new InputManager(entityManager);
            uiManager = new UIManager();

            gameTimer = new System.Windows.Forms.Timer();
            gameTimer.Interval = 16; // ~60 FPS
            gameTimer.Tick += GameTimer_Tick;

            stopwatch = new System.Diagnostics.Stopwatch();

            this.MouseDown += GameForm_MouseDown;
            this.Load += GameForm_Load;
        }

        private void GameForm_Load(object? sender, EventArgs e)
        {
            gameManager.InitializeLevel(1, this.DisplayRectangle);
            stopwatch.Start();
            lastTime = stopwatch.Elapsed.TotalSeconds;
            gameTimer.Start();
        }

        private void GameForm_MouseDown(object? sender, MouseEventArgs e)
        {
            inputManager.HandleMouseClick(e.Location);
        }

        private void GameTimer_Tick(object? sender, EventArgs e)
        {
            double currentTime = stopwatch.Elapsed.TotalSeconds;
            float deltaTime = (float)(currentTime - lastTime);
            lastTime = currentTime;

            gameManager.UpdateGameState(this.DisplayRectangle, deltaTime);

            if (gameManager.isLevelCleared)
            {
                gameTimer.Stop();
                uiManager.ShowResultPopup(true, gameManager.currentLevel);
                gameManager.InitializeLevel(gameManager.currentLevel + 1, this.DisplayRectangle);
                lastTime = stopwatch.Elapsed.TotalSeconds; // Reset lastTime to avoid huge delta
                gameTimer.Start();
            }
            else if (gameManager.isGameOver)
            {
                gameTimer.Stop();
                DialogResult result = uiManager.ShowResultPopup(false, gameManager.currentLevel);
                if (result == DialogResult.Retry)
                {
                    gameManager.ResetGame(false, this.DisplayRectangle);
                    lastTime = stopwatch.Elapsed.TotalSeconds;
                    gameTimer.Start();
                }
                else
                {
                    this.Close();
                }
            }

            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Draw Target Area
            Rectangle ta = gameManager.targetArea;
            using (SolidBrush targetBrush = new SolidBrush(Color.FromArgb(100, 0, 255, 0))) // Green with transparency
            {
                g.FillRectangle(targetBrush, ta);
                g.DrawRectangle(Pens.Green, ta);
            }

            // Draw Entities
            entityManager.DrawEntities(g);

            // Draw HUD
            uiManager.UpdateHUD(g, gameManager, this.ClientSize.Width);
        }
    }
}
