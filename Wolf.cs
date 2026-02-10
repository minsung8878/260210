using System;
using System.Drawing;

namespace ShepherdGame
{
    public class Wolf : Entity
    {
        public Wolf(float x, float y, float speed) : base(x, y, speed)
        {
            Size = 20f;
        }

        public void Move(Rectangle bounds, Rectangle targetArea, float deltaTime)
        {
            float currentSpeed = IsBoosting ? Speed * boostMultiplier : Speed;
            float frameFactor = deltaTime / 0.01667f;

            PointF nextPos = new PointF(
                Position.X + Velocity.X * currentSpeed * frameFactor,
                Position.Y + Velocity.Y * currentSpeed * frameFactor
            );

            // Check if nextPos enters targetArea
            RectangleF nextBounds = new RectangleF(nextPos.X, nextPos.Y, Size, Size);
            if (nextBounds.IntersectsWith(targetArea))
            {
                // Bounce off targetArea
                SetRandomVelocity(); // Or more complex bounce
            }
            else
            {
                Position = nextPos;
            }

            HandleBoundsCollision(bounds);

            if (IsBoosting)
            {
                BoostTimer -= deltaTime;
                if (BoostTimer <= 0) IsBoosting = false;
            }

            if (rand.Next(100) < 2) SetRandomVelocity();
        }

        public bool CheckCollision(Sheep sheep)
        {
            RectangleF wolfRect = GetBounds();
            RectangleF sheepRect = sheep.GetBounds();
            return wolfRect.IntersectsWith(sheepRect);
        }

        public void OnClicked(bool isDirect, PointF clickPos)
        {
            if (isDirect)
            {
                SetRandomVelocity();
            }
            else
            {
                float dx = Position.X + Size / 2 - clickPos.X;
                float dy = Position.Y + Size / 2 - clickPos.Y;
                float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                if (dist > 0)
                {
                    Velocity = new PointF(dx / dist, dy / dist);
                }
            }
            ApplyBoost();
        }

        public override void Draw(Graphics g)
        {
            g.FillEllipse(Brushes.Red, Position.X, Position.Y, Size, Size);
            g.DrawEllipse(Pens.Black, Position.X, Position.Y, Size, Size);
        }
    }
}
