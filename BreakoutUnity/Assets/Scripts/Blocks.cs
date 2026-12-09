using UnityEngine;

public class Blocks : MonoBehaviour
{
    public enum BlockState { Normal, Hit, Broken }

    public BlockState state = BlockState.Normal;
    private SpriteRenderer visual;

    void Awake()
    {
        visual = GetComponent<SpriteRenderer>();
        visual.color = Color.cyan;
    }

    public void ReceiveHit()
    {
        switch (state)
        {
            case BlockState.Normal:
                state = BlockState.Hit;
                visual.color = Color.yellow;
                break;

            case BlockState.Hit:
                state = BlockState.Broken;
                visual.enabled = false;
                break;
        }

        Debug.Log("Block state: " + state);
    }
}