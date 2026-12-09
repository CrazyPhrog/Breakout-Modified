using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary.Util;

namespace BreakoutStep1
{
    public class Game1 : Game
    {
        public const int PlayfieldTop = 64;
        private readonly GraphicsDeviceManager graphics;
        private readonly GameSession session = new GameSession();
        private readonly PaddleController controller;
        private readonly BlockManager blocks;
        private readonly Paddle paddle;
        private readonly Ball ball;

        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            graphics.PreferredBackBufferWidth = 960;
            graphics.PreferredBackBufferHeight = 640;
            Content.RootDirectory = "Content";
            Window.Title = "Breakout Modification - Armored Blocks";

            // Explicit service setup replaces the starter's hidden GameConsole dependency.
            var input = new InputHandler(this);
            input.UpdateOrder = 0;
            Components.Add(input);
            controller = new PaddleController(input);
            Components.Add(new GameCommandComponent(this, controller));
            blocks = new BlockManager(this);
            Components.Add(blocks);
            paddle = new Paddle(this, controller, session);
            Components.Add(paddle);
            ball = new Ball(this, paddle, blocks, session);
            Components.Add(ball);
            Components.Add(new ScoreManager(this, session, blocks));
            blocks.BlockDestroyed += session.AwardPoint;
            blocks.AllBlocksCleared += session.BoardCleared;
            ball.BallMissed += session.LoseBall;
            blocks.LoadLevel(1);
        }

        internal void HandleCommands()
        {
            controller.HandleInput();
            if (!IsActive) return;
            if (controller.ExitPressed) { Exit(); return; }
            if (controller.RestartPressed ||
                (controller.LaunchPressed && (session.State == GameState.Won || session.State == GameState.Lost)))
            {
                session.Reset(); blocks.LoadLevel(1); paddle.SetInitialLocation(); ball.ResetBall();
                return; // A restart press never also launches.
            }
            if (!controller.LaunchPressed) return;
            if (session.State == GameState.LevelClear)
            {
                session.AdvanceLevel(); blocks.LoadLevel(session.Level);
                paddle.SetInitialLocation(); ball.ResetBall();
            }
            else if (session.State == GameState.Ready) ball.LaunchBall();
        }

        protected override void Draw(GameTime time)
        {
            GraphicsDevice.Clear(new Color(17, 25, 43));
            base.Draw(time);
        }
    }

    // Input service updates first, then commands, paddle, and ball.
    internal sealed class GameCommandComponent : GameComponent
    {
        private readonly Game1 game;
        public GameCommandComponent(Game1 game, PaddleController controller) : base(game)
        { this.game = game; UpdateOrder = 1; }
        public override void Update(GameTime time) { game.HandleCommands(); }
    }
}
