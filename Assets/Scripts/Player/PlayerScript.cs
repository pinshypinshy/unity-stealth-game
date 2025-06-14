using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public static int hp = 3;
    public static int defaultHp = 3;
    public static bool isInBox = false;
    public static Dictionary<string, int> ownedItems = new Dictionary<string, int>();
    public static Dictionary<string, int> defaultOwnedItems = new Dictionary<string, int>();
    public static Dictionary<string, int> depositedItem = new Dictionary<string, int>();
    GameManager gameManager;
    // Start is called before the first frame update
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void EnemyDamage()
    {
        hp--;
        Debug.Log("HP: " + hp);
        if (hp <= 0)
        {
            gameManager.GameOver();
        }
    }
}
