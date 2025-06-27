using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static bool isStarted = false;
    UIController UI;
    AudioController audioController;
    [SerializeField] private LayerMask enemyLayer;
    // Start is called before the first frame update
    void Start()
    {
        UI = GameObject.Find("UIController").GetComponent<UIController>();
        audioController = GameObject.Find("AudioController").GetComponent<AudioController>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void GameOver()
    {
        foreach (var item in PlayerScript.ownedItems)
        {
            if (item.Key == "Passcode") continue;
            string ownedKey = "ownedItems_" + item.Key;
            PlayerPrefs.DeleteKey(ownedKey);
        }
        PlayerScript.ownedItems = PlayerScript.defaultOwnedItems;
        UI.GameOver();
        Time.timeScale = 0;
    }

    public void GameClear()
    {
        UI.GameClear();
        Time.timeScale = 0;
    }

    public void Initialize()
    {
        PlayerScript.hp = PlayerScript.defaultHp;
        PlayerScript.ownedItems = PlayerScript.defaultOwnedItems;
        PlayerScript.isInBox = false;
    }

    public void CompletelyInitialize()
    {
        Initialize();
        PlayerPrefs.DeleteAll();
    }

    public void AlertNearbyEnemies(Vector3 alertPos, float alertRadius, string alertMessage)
    {
        Collider[] hits = Physics.OverlapSphere(alertPos, alertRadius, enemyLayer);

        if (hits.Length > 0)
        {
            audioController.PlayAlertSound();
            Debug.Log(alertMessage);
        }

        foreach (Collider hit in hits)
        {
            EnemyMovement enemy = hit.GetComponentInParent<EnemyMovement>();
            if (enemy != null)
            {
                enemy.AlertToPosition(alertPos);
            }
        }
    }
}
