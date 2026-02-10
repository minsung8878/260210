using System;
using System.Drawing;

namespace ShepherdGame
{
    public class InputManager
    {
        private EntityManager entityManager;

        public InputManager(EntityManager em)
        {
            this.entityManager = em;
        }

        public void HandleMouseClick(Point clickPos)
        {
            PointF p = new PointF(clickPos.X, clickPos.Y);

            // Process Sheep
            foreach (var sheep in entityManager.sheepList)
            {
                if (sheep.GetBounds().Contains(p))
                {
                    sheep.OnClicked(true, p);
                }
                else if (GetDistance(sheep.Position, p) < 50)
                {
                    sheep.OnClicked(false, p);
                }
            }

            // Process Wolves
            foreach (var wolf in entityManager.wolfList)
            {
                if (wolf.GetBounds().Contains(p))
                {
                    wolf.OnClicked(true, p);
                }
                else if (GetDistance(wolf.Position, p) < 50)
                {
                    wolf.OnClicked(false, p);
                }
            }
        }

        private float GetDistance(PointF p1, PointF p2)
        {
            float dx = p1.X - p2.X;
            float dy = p1.Y - p2.Y;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }
    }
}
