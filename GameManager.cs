using System;
using System.Drawing;
using System.Linq;

namespace ShepherdGame
{
    public class GameManager
    {
        public int currentLevel { get; private set; } = 1;
        public int targetSheepCount { get; private set; }
        public int liveSheepCount => entityManager.sheepList.Count;
        public int safeSheepCount => entityManager.sheepList.Count(s => s.IsSafe);
        public int deathSheepCount { get; private set; }
        public int startSheepCount { get; private set; }

        public bool isGameOver { get; private set; }
        public bool isLevelCleared { get; private set; }

        public Rectangle targetArea { get; private set; }

        private EntityManager entityManager;
        private Random rand = new Random();

        public GameManager(EntityManager em)
        {
            this.entityManager = em;
        }

        public void InitializeLevel(int level, Rectangle screenBounds)
        {
            currentLevel = level;
            startSheepCount = Math.Min(currentLevel + 1, 10);
            targetSheepCount = (int)Math.Round(startSheepCount * 0.7);
            deathSheepCount = 0;
            isGameOver = false;
            isLevelCleared = false;

            GenerateTargetArea(screenBounds);
            entityManager.InitializeLevel(currentLevel, screenBounds, targetArea);
        }

        private void GenerateTargetArea(Rectangle screenBounds)
        {
            double areaPercentage;
            if (currentLevel <= 10)
                areaPercentage = rand.Next(15, 21) / 100.0;
            else
                areaPercentage = rand.Next(10, 16) / 100.0;

            double totalArea = screenBounds.Width * screenBounds.Height;
            double targetAreaPixels = totalArea * areaPercentage;

            // Pick a random width between 20% and 40% of screen width
            int width = rand.Next((int)(screenBounds.Width * 0.2), (int)(screenBounds.Width * 0.4));
            int height = (int)(targetAreaPixels / width);

            int x = rand.Next(0, screenBounds.Width - width);
            int y = rand.Next(0, screenBounds.Height - height);

            targetArea = new Rectangle(x, y, width, height);
        }

        public bool CheckAreaEntry(Entity entity)
        {
            if (targetArea.Contains((int)(entity.Position.X + entity.Size / 2), (int)(entity.Position.Y + entity.Size / 2)))
            {
                return true;
            }
            return false;
        }

        public void UpdateGameState(Rectangle screenBounds, float deltaTime)
        {
            if (isGameOver || isLevelCleared) return;

            entityManager.UpdateEntities(screenBounds, targetArea, this, deltaTime);
            int newDeaths = entityManager.CheckCollisions();
            deathSheepCount += newDeaths;

            // Check Win Condition
            if (safeSheepCount >= targetSheepCount)
            {
                isLevelCleared = true;
            }

            // Check Loss Condition
            if (deathSheepCount >= startSheepCount * 0.3)
            {
                isGameOver = true;
            }
        }

        public void ResetGame(bool fullReset, Rectangle screenBounds)
        {
            if (fullReset)
                currentLevel = 1;

            InitializeLevel(currentLevel, screenBounds);
        }
    }
}
