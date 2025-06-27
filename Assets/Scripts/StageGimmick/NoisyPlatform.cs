using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NoisyPlatform : MonoBehaviour
{
    float alertRadius = 30f;
    private GameManager gameManager;
    private AudioController audioController;
    private PlayerMovement playerMovement;

    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        audioController = GameObject.Find("AudioController").GetComponent<AudioController>();
        playerMovement = GameObject.Find("Player").GetComponent<PlayerMovement>();
    }

    private void OnTriggerEnter(Collider col)
    {
        if (col.gameObject.tag == "Player")
        {
            gameManager.AlertNearbyEnemies(transform.position, alertRadius, "きしみ床がプレイヤーの検出を報告");
            playerMovement.isOnTrap = true;
        }
    }

    private void OnTriggerExit(Collider col)
    {
        if (col.gameObject.tag == "Player")
        {
            playerMovement.isOnTrap = false;
        }
    }
    
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, alertRadius);
    }
}
