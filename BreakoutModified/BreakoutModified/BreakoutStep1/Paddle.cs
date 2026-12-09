using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary.Sprite;

namespace BreakoutStep1
{
    public sealed class Paddle : DrawableSprite
    {
        private readonly PaddleController controller;
        private readonly GameSession session;
        public int PaddleWidth { get; private set; } = 112;
        public const int PaddleHeight = 24;
        public Rectangle Bounds => new Rectangle((int)Location.X, (int)Location.Y, PaddleWidth, PaddleHeight);

        public Paddle(Game game, PaddleController controller, GameSession session) : base(game)
        {
            this.controller = controller; this.session = session;
            Speed = 500; UpdateOrder = 10; DrawOrder = 20; ShowMarkers = false;
        }

        protected override void LoadContent()
        {
            spriteTexture = Game.Content.Load<Texture2D>("paddleBig");
            SetInitialLocation();
            base.LoadContent();
        }

        public void SetInitialLocation()
        {
            PaddleWidth = 112 - (session.Level - 1) * 16;
            Location = new Vector2((Game.GraphicsDevice.Viewport.Width - PaddleWidth) / 2f,
                Game.GraphicsDevice.Viewport.Height - 54);
        }

        public override void Update(GameTime time)
        {
            if (Game.IsActive && (session.State == GameState.Ready || session.State == GameState.Playing))
            {
                Direction = controller.Direction;
                Location += Direction * Speed * (float)time.ElapsedGameTime.TotalSeconds;
                Location.X = MathHelper.Clamp(Location.X, 0, Game.GraphicsDevice.Viewport.Width - PaddleWidth);
            }
            base.Update(time);
        }

        public override void Draw(SpriteBatch batch) { batch.Draw(spriteTexture, Bounds, Color.White); }
    }
}
