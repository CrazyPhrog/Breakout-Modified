using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace BreakoutStep1
{
    // Draws session data. It doesn't own collision or gameplay input.
    public sealed class ScoreManager : DrawableGameComponent
    {
        private readonly GameSession session;
        private readonly BlockManager blocks;
        private SpriteBatch batch;
        private SpriteFont font;
        private Texture2D pixel;

        public ScoreManager(Game game, GameSession session, BlockManager blocks) : base(game)
        { this.session = session; this.blocks = blocks; DrawOrder = 100; }
        protected override void LoadContent()
        {
            batch = new SpriteBatch(GraphicsDevice);
            font = Game.Content.Load<SpriteFont>("Arial");
            pixel = new Texture2D(GraphicsDevice, 1, 1);
            pixel.SetData(new[] { Color.White });
            base.LoadContent();
        }

        public override void Draw(GameTime time)
        {
            batch.Begin();
            batch.Draw(pixel, new Rectangle(0, 0, 960, Game1.PlayfieldTop), new Color(32, 46, 69));
            batch.DrawString(font, "SCORE " + session.Score + "     LIVES " + session.Lives
                + "     LEVEL " + session.Level + "/" + GameSession.TotalLevels
                + "     BLOCKS " + blocks.Remaining, new Vector2(22, 12), Color.White);
            batch.DrawString(font, "Arrows / A D: move    Space / Up: launch or continue    R: restart    Esc: quit",
                new Vector2(22, 35), new Color(167, 212, 238));
            string title = "", detail = "";
            switch (session.State)
            {
                case GameState.Ready: title = "READY"; detail = "Press Space or Up to launch"; break;
                case GameState.LevelClear: title = "LEVEL CLEAR"; detail = "Press Space for a faster level and smaller paddle"; break;
                case GameState.Won: title = "YOU WIN!"; detail = "All three levels cleared. Space to restart"; break;
                case GameState.Lost: title = "GAME OVER"; detail = "No lives remaining. Space to restart"; break;
            }
            if (title.Length > 0)
            {
                batch.Draw(pixel, new Rectangle(100, 365, 760, 100), new Color(35, 53, 78));
                Center(title, 382, 1.5f, Color.White);
                Center(detail, 423, 1, new Color(163, 232, 231));
            }
            batch.End();
            base.Draw(time);
        }
        private void Center(string text, float y, float scale, Color color)
        {
            Vector2 size = font.MeasureString(text) * scale;
            batch.DrawString(font, text, new Vector2((960 - size.X) / 2, y), color,
                0, Vector2.Zero, scale, SpriteEffects.None, 0);
        }
        protected override void UnloadContent()
        { pixel.Dispose(); batch.Dispose(); base.UnloadContent(); }
    }
}
