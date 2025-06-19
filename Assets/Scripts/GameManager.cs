using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    UIController UI;
    // Start is called before the first frame update
    void Start()
    {
        UI = GameObject.Find("UIController").GetComponent<UIController>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void GameOver()
    {
        foreach (var itemName in PlayerScript.ownedItems)
        {
            string ownedKey = "ownedItems_" + itemName;
            PlayerPrefs.DeleteKey(ownedKey);
        }
        PlayerScript.ownedItems = PlayerScript.defaultOwnedItems;
        UI.GameOver();
        Time.timeScale = 0;
    }

    public void GameClear()
    {
        //UI.GameClear();
        //Time.timeScale = 0;
    }

    public void Initialize()
    {
        PlayerScript.hp = PlayerScript.defaultHp;
        PlayerScript.ownedItems = PlayerScript.defaultOwnedItems;
    }

    public void CompletelyInitialize()
    {
        Initialize();
        PlayerPrefs.DeleteAll();
    }
}
