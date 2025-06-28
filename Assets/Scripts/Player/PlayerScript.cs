using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public static int hp = 3;
    public static int defaultHp = 3;
    public static int coins = 0;
    public static bool isInBox = false;
    public static bool isTransparent = false;
    public static bool hasMiniMap = false;
    public static ItemList usingTool = ItemList.None;
    bool damaged = false;
    public static Dictionary<string, int> ownedItems = new Dictionary<string, int>();
    public static Dictionary<string, int> defaultOwnedItems = new Dictionary<string, int>();
    public static Dictionary<string, int> depositedItems = new Dictionary<string, int>();
    [SerializeField] GameObject defaultSkin;
    [SerializeField] GameObject helmetObj;
    GameManager gameManager;
    // Start is called before the first frame update
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();

        string[] itemNames = { "GreenCrystal", "BlueCrystal", "RedCrystal", "Helmet" };
        foreach (string itemName in itemNames)
        {
            int ownedCount = PlayerPrefs.GetInt($"ownedItems_{itemName}", 0);
            if (ownedCount != 0)
                ownedItems[itemName] = ownedCount;
            int depositedCount = PlayerPrefs.GetInt($"depositedItems_{itemName}", 0);
            if (depositedCount != 0)
                depositedItems[itemName] = depositedCount;
        }

        if (PlayerPrefs.GetInt("MiniMap", 0) == 0)
        {
            hasMiniMap = false;
        }
        else
        {
            ownedItems["MiniMap"] = 1;
            hasMiniMap = true;
        }

        if (PlayerPrefs.GetInt("Passcode", 0) != 0)
        {
            ownedItems["Passcode"] = PlayerPrefs.GetInt("Passcode", 0);
            Debug.Log("Passcode" + ownedItems["Passcode"]);
        }
        coins = PlayerPrefs.GetInt("coins", 0);
    }

    void Update()
    {
        if (usingTool == ItemList.Helmet)
        {
            helmetObj.SetActive(true);
        }
        else
        {
            helmetObj.SetActive(false);
        }
    }

    public void EnemyDamage()
    {
        if (damaged) return;
        StartCoroutine(MinusHp());
        damaged = true;
    }

    IEnumerator MinusHp()
    {
        yield return new WaitForSeconds(0.5f);
        hp--;
        damaged = false;
        if (hp <= 0)
        {
            gameManager.GameOver();
        }
    }

    public void SetActive_DefaultSkin(bool isActive)
    {
        defaultSkin.SetActive(isActive);
    }
}
