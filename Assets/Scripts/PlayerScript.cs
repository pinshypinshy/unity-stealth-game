using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public static int hp = 2;
    GameManager gameManager;
    // Start is called before the first frame update
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (hp <= 0)
        {
            gameManager.GameOver();
        }
    }

    void EnemyDamage()
    {
        hp--;
        Debug.Log(hp);
    }
}
