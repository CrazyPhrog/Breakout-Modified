using BreakoutStep1;

int count = 0;
void Check(bool result, string name)
{
    if (!result) throw new Exception("FAIL: " + name);
    Console.WriteLine("PASS: " + name); count++;
}

var block = new Block(2);
Check(block.BlockState == BlockState.Normal, "Block starts Normal");
block.Hit();
Check(block.BlockState == BlockState.Hit && block.HitCount == 1, "First armored hit");
block.Hit(); block.Hit();
Check(block.BlockState == BlockState.Broken && block.HitCount == 2, "Broken ignores extra hit");
block.Reset(1); block.Hit();
Check(block.BlockState == BlockState.Broken, "One-hit block");

var session = new GameSession();
Check(session.State == GameState.Ready && session.Lives == 3, "Initial ready and lives");
session.LoseBall(); Check(session.Lives == 3, "Cannot lose a ball while Ready");
session.Launch(); session.AwardPoint(); session.BoardCleared();
Check(session.State == GameState.LevelClear && session.Score == 1, "Clear state and score");
float speed = session.BallSpeed;
session.AdvanceLevel();
Check(session.Level == 2 && session.BallSpeed > speed && session.State == GameState.Ready, "Harder level");
session.Launch(); session.BoardCleared(); session.AdvanceLevel();
session.Launch(); session.BoardCleared();
Check(session.State == GameState.Won, "Third level win");
session.Reset();
for (int i = 0; i < 3; i++) { session.Launch(); session.LoseBall(); }
session.LoseBall();
Check(session.State == GameState.Lost && session.Lives == 0, "Three misses lose once each");
session.Reset();
Check(session.Score == 0 && session.Level == 1 && session.Lives == 3, "Restart clears run");

float t, nx, ny;
bool hit = CollisionMath.Sweep(0, 40, 200, 0, 16, 16, 100, 20, 164, 80, out t, out nx, out ny);
Check(hit && Math.Abs(t - .42f) < .00001 && nx == -1 && ny == 0, "Fast left face contact");
hit = CollisionMath.Sweep(200, 40, -100, 0, 16, 16, 100, 20, 164, 80, out t, out nx, out ny);
Check(hit && nx == 1, "Right face");
hit = CollisionMath.Sweep(120, -50, 0, 100, 16, 16, 100, 20, 164, 80, out t, out nx, out ny);
Check(hit && ny == -1 && Math.Abs(t - .54f) < .00001, "Top face");
hit = CollisionMath.Sweep(120, 110, 0, -60, 16, 16, 100, 20, 164, 80, out t, out nx, out ny);
Check(hit && ny == 1, "Bottom face");
hit = CollisionMath.Sweep(84, 40, -100, 0, 16, 16, 100, 20, 164, 80, out t, out nx, out ny);
Check(!hit, "Touching while moving away does not re-hit");
hit = CollisionMath.Sweep(0, 100, 200, 0, 16, 16, 100, 20, 164, 80, out t, out nx, out ny);
Check(!hit, "Miss outside slab");
hit = CollisionMath.Sweep(0, 0, 100, 100, 16, 16, 100, 100, 164, 128, out t, out nx, out ny);
Check(hit && nx == -1 && ny == -1, "Corner reflects both axes");
Console.WriteLine("Passed " + count + " checks.");
