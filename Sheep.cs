using System;
using System.Drawing;

namespace ShepherdGame
{
    public class Sheep : Entity
    {
        public bool IsSafe { get; set; } = false;

        public Sheep(float x, float y, float speed) : base(x, y, speed)
        {
            Size = 15f;
        }

        public void Move(Rectangle bounds, Rectangle targetArea, GameManager gm, float deltaTime)
        {
            if (IsSafe)
            {
                // Move within targetArea only
                float currentSpeed = IsBoosting ? Speed * boostMultiplier : Speed;
                float frameFactor = deltaTime / 0.01667f;

                Position = new PointF(
                    Position.X + Velocity.X * currentSpeed * frameFactor,
                    Position.Y + Velocity.Y * currentSpeed * frameFactor
                );

                HandleTargetAreaCollision(targetArea);

                if (IsBoosting)
                {
                    BoostTimer -= deltaTime;
                    if (BoostTimer <= 0) IsBoosting = false;
                }

                if (rand.Next(100) < 2) SetRandomVelocity();
            }
            else
            {
                base.Move(bounds, deltaTime);

                // Check if entered targetArea
                if (gm.CheckAreaEntry(this))
                {
                    IsSafe = true;
                }
            }
        }

        private void HandleTargetAreaCollision(Rectangle area)
        {
            float x = Position.X;
            float y = Position.Y;
            float vx = Velocity.X;
            float vy = Velocity.Y;

            if (x < area.Left) { x = area.Left; vx = -vx; }
            if (x > area.Right - Size) { x = area.Right - Size; vx = -vx; }
            if (y < area.Top) { y = area.Top; vy = -vy; }
            if (y > area.Bottom - Size) { y = area.Bottom - Size; vy = -vy; }

            Position = new PointF(x, y);
            Velocity = new PointF(vx, vy);
        }

        public void OnClicked(bool isDirect, PointF clickPos)
        {
            if (isDirect)
            {
                SetRandomVelocity();
            }
            else
            {
                // Flee from click position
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
            Brush brush = IsSafe ? Brushes.LightBlue : Brushes.Blue;
            g.FillEllipse(brush, Position.X, Position.Y, Size, Size);
            g.DrawEllipse(Pens.Black, Position.X, Position.Y, Size, Size);
        }
    }
}
