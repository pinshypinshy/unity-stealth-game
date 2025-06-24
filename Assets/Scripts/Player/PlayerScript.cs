using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public static int hp = 3;
    public static int defaultHp = 3;
    public static int coins = 0;
    public static bool isInBox = false;
    bool damaged = false;
    public static Dictionary<string, int> ownedItems = new Dictionary<string, int>();
    public static Dictionary<string, int> defaultOwnedItems = new Dictionary<string, int>();
    public static Dictionary<string, int> depositedItems = new Dictionary<string, int>();
    [SerializeField] GameObject defaultSkin;
    GameManager gameManager;
    // Start is called before the first frame update
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();

        string[] itemNames = { "GreenCrystal", "BlueCrystal" };
        foreach (string itemName in itemNames)
        {
            int ownedCount = PlayerPrefs.GetInt($"ownedItems_{itemName}", 0);
            if (ownedCount != 0)
                ownedItems[itemName] = ownedCount;
            int depositedCount = PlayerPrefs.GetInt($"depositedItems_{itemName}", 0);
            if (depositedCount != 0)
                depositedItems[itemName] = depositedCount;
        }

        if (PlayerPrefs.GetInt("passcode", 0) != 0)
        {
            ownedItems["暗証番号"] = PlayerPrefs.GetInt("passcode", 0);
            Debug.Log("暗証番号" + ownedItems["暗証番号"]);
        }
        coins = PlayerPrefs.GetInt("coins", 0);
    }

    // Update is called once per frame
    void Update()
    {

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
