using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonDisplay : MonoBehaviour
{
    [SerializeField] private GameObject target;
    [SerializeField] private ButtonType buttonType;
    [SerializeField] private float displayDistance = 4.0f;
    private Transform player;
    private Camera mainCamera;
    UIController UI;

    void Start()
    {
        player = GameObject.Find("Player").GetComponent<Transform>();
        mainCamera = Camera.main;
        UI = GameObject.Find("UIController").GetComponent<UIController>();
    }

    void Update()
    {
        float distance = Vector3.Distance(target.transform.position, player.position);
        // アイテムがカメラに映っているか確認
        Vector3 viewportPoint = mainCamera.WorldToViewportPoint(target.transform.position);
        bool isVisible = viewportPoint.z > 0 &&
                         viewportPoint.x > 0 && viewportPoint.x < 1 &&
                         viewportPoint.y > 0 && viewportPoint.y < 1;
        // 条件を満たしていればボタンを表示
        if (distance <= displayDistance)
        {
            if (isVisible) UI.ShowAnyButton(target, buttonType);
        }
        else
        {
            UI.HideAnyButton(target);
        }
    }
}
