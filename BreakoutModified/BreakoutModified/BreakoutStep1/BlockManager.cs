using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace BreakoutStep1
{
    public sealed class BlockManager : GameComponent
    {
        private readonly List<MonogameBlock> blocks = new List<MonogameBlock>();
        public IEnumerable<MonogameBlock> Blocks => blocks;
        public int Remaining { get; private set; }
        public event Action BlockDestroyed;
        public event Action AllBlocksCleared;

        public BlockManager(Game game) : base(game)
        {
            // Register a fixed pool once; level changes don't mutate Components mid-update.
            for (int i = 0; i < 50; i++)
            {
                var block = new MonogameBlock(game);
                block.Deactivate();
                blocks.Add(block);
                game.Components.Add(block);
            }
        }

        public void LoadLevel(int level)
        {
            foreach (var b in blocks) b.Deactivate();
            Remaining = 0;
            int rows = level + 2; // Three, four, five rows.
            for (int row = 0; row < rows; row++)
            for (int col = 0; col < 10; col++)
            {
                // New arrangements provide gaps and different shot routes.
                if (level == 2 && (row + col) % 5 == 0) continue;
                if (level == 3 && row == 0 && (col < 2 || col > 7)) continue;
                int hits = row == 0 || (level > 1 && (row + col) % 4 == 0) ? 2 : 1;
                float x = (960 - (10 * 64 + 9 * 8)) / 2f + col * 72;
                blocks[Remaining].Configure(new Vector2(x, 106 + row * 38), hits);
                Remaining++;
            }
        }

        public void Hit(MonogameBlock block, Ball ball)
        {
            if (!block.HitByBall(ball)) return;
            Remaining--;
            BlockDestroyed?.Invoke(); // One point only when the block disappears.
            if (Remaining == 0) AllBlocksCleared?.Invoke();
        }
    }
}
