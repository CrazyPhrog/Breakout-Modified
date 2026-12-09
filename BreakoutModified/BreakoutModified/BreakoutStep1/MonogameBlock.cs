using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary.Sprite;

namespace BreakoutStep1
{
    // The starter's drawable wrapper still contains a graphics-free Block.
    public class MonogameBlock : DrawableSprite
    {
        private readonly Block block = new Block();
        private Texture2D normalTexture, hitTexture;
        public const int Width = 64, Height = 28;
        public BlockState BlockState => block.BlockState;
        public bool IsSolid => Visible && BlockState != BlockState.Broken;
        public Rectangle Bounds => new Rectangle((int)Location.X, (int)Location.Y, Width, Height);

        public MonogameBlock(Game game) : base(game)
        {
            DrawOrder = 10;
            ShowMarkers = false;
        }

        protected override void LoadContent()
        {
            normalTexture = Game.Content.Load<Texture2D>("block_blue");
            hitTexture = Game.Content.Load<Texture2D>("block_bubble");
            spriteTexture = normalTexture;
            base.LoadContent();
        }

        public void Configure(Vector2 position, int hitsRequired)
        {
            Location = position;
            block.Reset(hitsRequired);
            Visible = true;
        }

        public void Deactivate() { Visible = false; }
        public bool HitByBall(Ball ball)
        {
            if (!IsSolid) return false;
            block.Hit();
            if (BlockState == BlockState.Broken) Visible = false;
            return BlockState == BlockState.Broken;
        }

        public override void Draw(SpriteBatch batch)
        {
            // Use constant dimensions even though block_bubble.png is 1px shorter.
            Texture2D texture = BlockState == BlockState.Hit ? hitTexture : normalTexture;
            Color tint = block.HitsRequired == 2 && BlockState == BlockState.Normal
                ? new Color(255, 191, 132) : Color.White;
            batch.Draw(texture, Bounds, tint);
        }
    }
}
