using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrystalScript : MonoBehaviour
{
    private Transform player;
    private Camera mainCamera;
    UIController UI;
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.Find("Player").GetComponent<Transform>();
        mainCamera = Camera.main;
        UI = GameObject.Find("UIController").GetComponent<UIController>();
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
            UI.getButton.gameObject.SetActive(true);
        }
        else
        {
            UI.getButton.gameObject.SetActive(false);
        }
    }

    public void touchedGetButton()
    {
        UI.getButton.gameObject.SetActive(false);
        Destroy(this.gameObject);

        if (PlayerScript.ownedItems.ContainsKey("GreenCrystal"))
        {
            PlayerScript.ownedItems["GreenCrystal"] += 1;
        }
        else
        {
            PlayerScript.ownedItems["GreenCrystal"] = 1;
        }
    }
}
