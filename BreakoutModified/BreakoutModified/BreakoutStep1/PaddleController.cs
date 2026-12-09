using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary.Util;

namespace BreakoutStep1
{
    // Input commands only: this controller no longer launches or owns a Ball.
    public sealed class PaddleController
    {
        private readonly IInputHandler input;
        public Vector2 Direction { get; private set; }
        public bool LaunchPressed { get; private set; }
        public bool RestartPressed { get; private set; }
        public bool ExitPressed { get; private set; }

        public PaddleController(IInputHandler input) { this.input = input; }
        public void HandleInput()
        {
            var keyboard = input.KeyboardState;
            int left = keyboard.IsKeyDown(Keys.Left) || keyboard.IsKeyDown(Keys.A) ? 1 : 0;
            int right = keyboard.IsKeyDown(Keys.Right) || keyboard.IsKeyDown(Keys.D) ? 1 : 0;
            Direction = new Vector2(right - left, 0);
            LaunchPressed = input.WasKeyPressed(Keys.Space) || input.WasKeyPressed(Keys.Up);
            RestartPressed = input.WasKeyPressed(Keys.R);
            ExitPressed = keyboard.IsKeyDown(Keys.Escape);
        }
    }
}
