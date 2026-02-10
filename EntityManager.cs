using System;
using System.Collections.Generic;
using System.Drawing;

namespace ShepherdGame
{
    public class EntityManager
    {
        public List<Sheep> sheepList { get; private set; } = new List<Sheep>();
        public List<Wolf> wolfList { get; private set; } = new List<Wolf>();

        private Random rand = new Random();

        public void InitializeLevel(int level, Rectangle bounds, Rectangle targetArea)
        {
            sheepList.Clear();
            wolfList.Clear();

            int sheepCount = Math.Min(level + 1, 10);
            for (int i = 0; i < sheepCount; i++)
            {
                sheepList.Add(CreateRandomSheep(bounds, targetArea));
            }

            int wolfCount = 0;
            if (level >= 5)
            {
                wolfCount = Math.Min(level - 4, 5);
            }

            float wolfSpeed = 2.0f;
            if (wolfCount >= 5 && level > 9)
            {
                wolfSpeed += (level - 9) * 0.1f;
            }

            for (int i = 0; i < wolfCount; i++)
            {
                wolfList.Add(CreateRandomWolf(bounds, targetArea, wolfSpeed));
            }
        }

        private Sheep CreateRandomSheep(Rectangle bounds, Rectangle targetArea)
        {
            PointF pos;
            do
            {
                pos = new PointF(rand.Next(bounds.Width - 20), rand.Next(bounds.Height - 20));
            } while (targetArea.Contains((int)pos.X, (int)pos.Y)); // Don't start inside targetArea

            return new Sheep(pos.X, pos.Y, 1.5f);
        }

        private Wolf CreateRandomWolf(Rectangle bounds, Rectangle targetArea, float speed)
        {
            PointF pos;
            do
            {
                pos = new PointF(rand.Next(bounds.Width - 20), rand.Next(bounds.Height - 20));
            } while (targetArea.Contains((int)pos.X, (int)pos.Y)); // Don't start inside targetArea

            return new Wolf(pos.X, pos.Y, speed);
        }

        public void UpdateEntities(Rectangle bounds, Rectangle targetArea, GameManager gm, float deltaTime)
        {
            foreach (var sheep in sheepList)
            {
                sheep.Move(bounds, targetArea, gm, deltaTime);
            }

            foreach (var wolf in wolfList)
            {
                wolf.Move(bounds, targetArea, deltaTime);
            }
        }

        public int CheckCollisions()
        {
            HashSet<Sheep> deadSheep = new HashSet<Sheep>();

            foreach (var wolf in wolfList)
            {
                foreach (var sheep in sheepList)
                {
                    if (!sheep.IsSafe && wolf.CheckCollision(sheep))
                    {
                        deadSheep.Add(sheep);
                    }
                }
            }

            int deaths = deadSheep.Count;
            foreach (var dead in deadSheep)
            {
                sheepList.Remove(dead);
            }

            return deaths;
        }

        public void DrawEntities(Graphics g)
        {
            foreach (var sheep in sheepList) sheep.Draw(g);
            foreach (var wolf in wolfList) wolf.Draw(g);
        }
    }
}
