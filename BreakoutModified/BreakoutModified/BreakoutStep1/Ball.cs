using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary.Sprite;

namespace BreakoutStep1
{
    public enum BallState { OnPaddleStart, Playing }

    public sealed class Ball : DrawableSprite
    {
        private readonly GameSession session;
        private readonly BlockManager manager;
        private readonly Paddle paddle;
        public BallState State { get; private set; } = BallState.OnPaddleStart;
        public event Action BallMissed;

        public Ball(Game game, Paddle paddle, BlockManager manager, GameSession session) : base(game)
        {
            this.paddle = paddle; this.manager = manager; this.session = session;
            UpdateOrder = 20; DrawOrder = 21; ShowMarkers = false;
        }
        protected override void LoadContent()
        {
            spriteTexture = Game.Content.Load<Texture2D>("ballSmall");
            ResetBall();
            base.LoadContent();
        }

        public void ResetBall()
        {
            State = BallState.OnPaddleStart; Speed = 0; Direction = Vector2.Zero;
            if (spriteTexture != null) Dock();
        }
        private void Dock()
        {
            var p = paddle.Bounds;
            Location = new Vector2(p.Center.X - spriteTexture.Width / 2f, p.Top - spriteTexture.Height - 2);
        }

        public void LaunchBall()
        {
            if (State != BallState.OnPaddleStart || session.State != GameState.Ready) return;
            Speed = session.BallSpeed;
            Direction = Vector2.Normalize(new Vector2(.45f, -1));
            State = BallState.Playing; session.Launch();
        }

        public override void Update(GameTime time)
        {
            if (Game.IsActive)
            {
                if (State == BallState.OnPaddleStart) Dock();
                else if (session.State == GameState.Playing)
                    Move((float)time.ElapsedGameTime.TotalSeconds);
            }
            base.Update(time);
        }

        private void Move(float seconds)
        {
            // Resolve the earliest collision along the full movement path.
            // The safety limit prevents an endless loop in pathological overlaps.
            int impacts = 0;
            while (seconds > .000001f && impacts++ < 12 && session.State == GameState.Playing)
            {
                Vector2 delta = Direction * Speed * seconds;
                float earliest = 1f, nx = 0, ny = 0;
                int kind = 0; // 1 wall, 2 paddle, 3 block, 4 bottom
                MonogameBlock target = null;
                Action<float, float, float, int> consider = (t, x, y, type) =>
                {
                    if (t >= 0 && t <= earliest)
                    { earliest = t; nx = x; ny = y; kind = type; target = null; }
                };
                int w = spriteTexture.Width, h = spriteTexture.Height;
                var vp = Game.GraphicsDevice.Viewport;
                if (delta.X < 0) consider((0 - Location.X) / delta.X, 1, 0, 1);
                if (delta.X > 0) consider((vp.Width - w - Location.X) / delta.X, -1, 0, 1);
                if (delta.Y < 0) consider((Game1.PlayfieldTop - Location.Y) / delta.Y, 0, 1, 1);
                if (delta.Y > 0) consider((vp.Height - h - Location.Y) / delta.Y, 0, -1, 4);

                // Top-only paddle crossing; an underside or side overlap cannot bounce.
                var p = paddle.Bounds;
                if (delta.Y > 0 && Location.Y + h <= p.Top + .001f)
                {
                    float t = (p.Top - h - Location.Y) / delta.Y;
                    float x = Location.X + delta.X * t;
                    if (x + w > p.Left && x < p.Right) consider(t, 0, -1, 2);
                }

                foreach (var block in manager.Blocks)
                {
                    if (!block.IsSolid) continue;
                    var b = block.Bounds;
                    float t, bx, by;
                    if (CollisionMath.Sweep(Location.X, Location.Y, delta.X, delta.Y, w, h,
                        b.Left, b.Top, b.Right, b.Bottom, out t, out bx, out by) && t < earliest)
                    { earliest = t; nx = bx; ny = by; kind = 3; target = block; }
                }

                Location += delta * earliest;
                if (kind == 0) break;
                seconds *= 1 - earliest;
                if (kind == 4)
                {
                    BallMissed?.Invoke();
                    ResetBall();
                    break;
                }
                if (kind == 2)
                {
                    float offset = MathHelper.Clamp(
                        (Location.X + w / 2f - p.Center.X) / (p.Width / 2f), -1, 1);
                    float angle = offset * MathHelper.ToRadians(65);
                    Direction = new Vector2((float)Math.Sin(angle), -(float)Math.Cos(angle));
                }
                else
                {
                    if (nx != 0) Direction.X *= -1;
                    if (ny != 0) Direction.Y *= -1;
                    if (kind == 3) manager.Hit(target, this);
                }
                Location += new Vector2(nx, ny) * .01f; // Separate to avoid duplicate damage.
            }
        }
    }
}
