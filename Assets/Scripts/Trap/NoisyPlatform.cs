using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NoisyPlatform : MonoBehaviour
{
    float alertRadius = 20f;
    [SerializeField] private LayerMask enemyLayer;

    private void OnTriggerEnter(Collider col)
    {
        if (col.gameObject.tag == "Player")
        {
            AlertNearbyEnemies();
            Debug.Log("プレイヤーを検出");
        }
    }

    void AlertNearbyEnemies()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, alertRadius, enemyLayer);
        Debug.Log($"hitsの要素数:{hits.Length}");
        foreach (Collider hit in hits)
        {
            EnemyMovement enemy = hit.GetComponentInParent<EnemyMovement>();
            if (enemy != null)
            {
                enemy.AlertToPosition(transform.position);
                Debug.Log("きしみ床が反応");
            }
        }
    }
    
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, alertRadius);
    }
}
