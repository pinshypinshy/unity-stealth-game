using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NoisyPlatform : MonoBehaviour
{
    float alertRadius = 30f;
    private GameManager gameManager;
    private AudioController audioController;

    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        audioController = GameObject.Find("AudioController").GetComponent<AudioController>();
    }

    private void OnTriggerEnter(Collider col)
    {
        if (col.gameObject.tag == "Player")
        {
            gameManager.AlertNearbyEnemies(transform.position, alertRadius, "きしみ床がプレイヤーの検出を報告");
            audioController.PlayTrapSound();
        }
    }
    
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, alertRadius);
    }
}
