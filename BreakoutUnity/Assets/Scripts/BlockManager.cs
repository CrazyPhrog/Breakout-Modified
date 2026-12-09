using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlockManager : MonoBehaviour
{

    public GameObject prefab;
    public BallController ball;
    public bool LevelCleared { get; private set; }
    private List<GameObject> Bricks;
    private List<GameObject> bricksToRemove;

    public GameObject console;

    void Start()
    {
        this.LoadLevel();   
    }


    public float gridX = 5f; 
    public float gridY = 5f; 
    public float padding = .05f;

    public float startX = -1; //unity units startX
    public float starty = 1; //unity units startY

    public void LoadLevel()
    {
        LevelCleared = false;
        Bricks = new List<GameObject>();
        bricksToRemove = new List<GameObject>();
        for (float y = starty; y < gridY; y = y + padding)
        {
            for (float x = startX; x < gridX; x = x + padding)
            {
                Vector3 pos = new Vector3(x + padding, y + padding, 0);
                GameObject b = (GameObject)Instantiate(prefab, pos, Quaternion.identity, this.transform);
                
                Bricks.Add(b);
            }
        }
    }

    //Win
    void Win()
    {
        LevelCleared = true;
        GameManager.Instance.WinGame();
    }

    void Update()
    {
        if (LevelCleared || Bricks == null)
            return;

        // Loop backward so removing a block doesn't skip the next one.
        for (int i = Bricks.Count - 1; i >= 0; i--)
        {
            GameObject brick = Bricks[i];

            if (brick == null)
            {
                Bricks.RemoveAt(i);
                continue;
            }

            UnityBlock block = brick.GetComponent<UnityBlock>();

            if (block != null &&
                block.BlockState == Assets.Scripts.BlockState.Broken)
            {
                ball.IncreaseSpeed();
            }
        }

        if (Bricks.Count == 0)
            Win();
    }
}