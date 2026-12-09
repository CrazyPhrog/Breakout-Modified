namespace BreakoutStep1
{
    public enum BlockState { Normal, Hit, Broken }

    // Graphics-independent durability. Broken blocks ignore additional contacts.
    public class Block
    {
        public int HitCount { get; private set; }
        public int HitsRequired { get; private set; }
        public BlockState BlockState { get; private set; }

        public Block(int hitsRequired = 2) { Reset(hitsRequired); }

        public void Reset(int hitsRequired)
        {
            HitsRequired = System.Math.Max(1, hitsRequired);
            HitCount = 0;
            BlockState = BlockState.Normal;
        }

        public virtual void Hit()
        {
            if (BlockState == BlockState.Broken) return;
            HitCount++;
            UpdateBlockState();
        }

        public virtual void UpdateBlockState()
        {
            BlockState = HitCount >= HitsRequired ? BlockState.Broken
                : HitCount > 0 ? BlockState.Hit : BlockState.Normal;
        }
    }
}
