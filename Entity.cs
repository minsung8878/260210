using System;
using System.Drawing;

namespace ShepherdGame
{
    public abstract class Entity
    {
        public PointF Position { get; set; }
        public PointF Velocity { get; set; }
        public float Speed { get; set; }
        public float baseSpeed { get; set; }
        public float boostMultiplier { get; set; } = 2.0f;
        public bool IsBoosting { get; protected set; }
        public float BoostTimer { get; protected set; }
        public float Size { get; set; } = 20f;

        protected static Random rand = new Random();

        public Entity(float x, float y, float speed)
        {
            Position = new PointF(x, y);
            baseSpeed = speed;
            Speed = speed;
            SetRandomVelocity();
        }

        public virtual void Move(Rectangle bounds, float deltaTime)
        {
            float currentSpeed = IsBoosting ? Speed * boostMultiplier : Speed;
            float frameFactor = deltaTime / 0.01667f; // Scale based on 60 FPS reference

            Position = new PointF(
                Position.X + Velocity.X * currentSpeed * frameFactor,
                Position.Y + Velocity.Y * currentSpeed * frameFactor
            );

            HandleBoundsCollision(bounds);

            if (IsBoosting)
            {
                BoostTimer -= deltaTime;
                if (BoostTimer <= 0)
                {
                    IsBoosting = false;
                }
            }

            // Occasionally change direction
            if (rand.Next(100) < 2)
            {
                SetRandomVelocity();
            }
        }

        protected virtual void HandleBoundsCollision(Rectangle bounds)
        {
            float x = Position.X;
            float y = Position.Y;
            float vx = Velocity.X;
            float vy = Velocity.Y;

            if (x < bounds.Left) { x = bounds.Left; vx = -vx; }
            if (x > bounds.Right - Size) { x = bounds.Right - Size; vx = -vx; }
            if (y < bounds.Top) { y = bounds.Top; vy = -vy; }
            if (y > bounds.Bottom - Size) { y = bounds.Bottom - Size; vy = -vy; }

            Position = new PointF(x, y);
            Velocity = new PointF(vx, vy);
        }

        public void SetRandomVelocity()
        {
            double angle = rand.NextDouble() * Math.PI * 2;
            Velocity = new PointF((float)Math.Cos(angle), (float)Math.Sin(angle));
        }

        public void ApplyBoost()
        {
            IsBoosting = true;
            BoostTimer = 1.0f; // 1 second
        }

        public abstract void Draw(Graphics g);

        public RectangleF GetBounds()
        {
            return new RectangleF(Position.X, Position.Y, Size, Size);
        }
    }
}
