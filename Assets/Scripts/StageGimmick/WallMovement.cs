using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallMovement : MonoBehaviour
{
    [SerializeField] private Vector3 defaultPos;
    [SerializeField] private Vector3 movedPos;
    [SerializeField] private float speed = 1f;
    [SerializeField] private float ditectionRadius = 3f;
    float currentValue;
    bool isReadyToClose = false;
    public bool isActive = false;
    public bool isValid = false;
    GameManager gameManager;
    AudioController audioController;

    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        audioController = GameObject.Find("AudioController").GetComponent<AudioController>();
    }

    void Update()
    {
        if (!isValid) return;

        CheckInRadius(ditectionRadius);

        if (isActive)
        {
            currentValue += speed * Time.deltaTime;
            if (currentValue > 1f) currentValue = 1f;
        }
        else
        {
            currentValue -= speed * Time.deltaTime;
            if (currentValue < 0f) currentValue = 0f;
        }
        transform.position = Vector3.Lerp(defaultPos, movedPos, currentValue);
    }

    void CheckInRadius(float radius)
    {
        GameObject player = GameObject.Find("Player");
        float distanceToPlayer = Vector3.Distance(player.transform.position, defaultPos);
        if (distanceToPlayer <= radius)
        {
            if (!isActive)
            {
                isActive = true;
                isReadyToClose = false;
                audioController.PlayDoorSound();
                gameManager.AlertNearbyEnemies(defaultPos, 20f, "自動ドアがプレイヤーの検出を報告");
            }
        }
        else
        {
            if (isActive)
            {
                if (!isReadyToClose)
                {
                    isReadyToClose = true;
                    StartCoroutine(isActiveToFalse());
                }
            }
        }
    }

    IEnumerator isActiveToFalse()
    {
        yield return new WaitForSeconds(3.0f);
        isActive = false;
        audioController.PlayDoorSound();
        gameManager.AlertNearbyEnemies(defaultPos, 20f, "自動ドアがプレイヤーの検出を報告");
    }
}
