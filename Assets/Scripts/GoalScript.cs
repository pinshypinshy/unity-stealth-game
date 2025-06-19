using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoalScript : MonoBehaviour
{
    public GameObject putButton;
    private Transform player;
    private Camera mainCamera;
    [SerializeField] private GameObject greenCrystalPrefab;
    GameManager gameManager;
    
    int goalCrystalNumber = 3;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.Find("Player").GetComponent<Transform>();
        mainCamera = Camera.main;
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        float distance = Vector3.Distance(transform.position, player.position);
        // アイテムがカメラに映っているか確認
        Vector3 viewportPoint = mainCamera.WorldToViewportPoint(transform.position);
        bool isVisible = viewportPoint.z > 0 &&
                         viewportPoint.x > 0 && viewportPoint.x < 1 &&
                         viewportPoint.y > 0 && viewportPoint.y < 1;
        // 条件を満たしていればボタンを表示
        if (isVisible && distance <= 2.0f)
        {
            if (PlayerScript.ownedItems.ContainsKey("GreenCrystal"))
            {
                if (PlayerScript.ownedItems["GreenCrystal"] >= 1)
                {
                    putButton.SetActive(true);
                }
            }
        }
        else
        {
            putButton.SetActive(false);
        }
    }

    public void touchedPutButton()
    {
        if (PlayerScript.ownedItems.ContainsKey("GreenCrystal"))
        {
            if (PlayerScript.ownedItems["GreenCrystal"] >= 1)
            {
                //プレイヤーのインベントリから消す
                PlayerScript.ownedItems["GreenCrystal"] -= 1;
                putButton.SetActive(false);
                //Vector3 putPos = transform.position + new Vector3(0, 0.75f, 0);
                //Instantiate(greenCrystalPrefab, putPos, Quaternion.identity);
                //結晶を預ける
                if (PlayerScript.depositedItems.ContainsKey("GreenCrystal"))
                {
                    PlayerScript.depositedItems["GreenCrystal"] += 1;
                    if (PlayerScript.depositedItems["GreenCrystal"] == goalCrystalNumber)
                    {
                        gameManager.GameClear();
                    }
                }
                else
                {
                    PlayerScript.depositedItems["GreenCrystal"] = 1;
                }
            }
        }
    }
}
