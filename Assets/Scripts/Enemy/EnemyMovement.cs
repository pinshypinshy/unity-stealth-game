using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    private Transform player;
    [SerializeField] private Transform[] patrolPoints;
    private int currentPatrolIndex = 0;
    private bool isChasing = false;
    private float detectionRadius = 16f;
    private float fieldOfViewAngle = 140f;
    private Quaternion defaultRotation;
    private bool isDefaultRotation = false;
    bool checkedInSight = false;
    UIController UI;


    NavMeshAgent agent;
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.Find("Player").GetComponent<Transform>();
        agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        defaultRotation = transform.rotation;
        UI = GameObject.Find("UIController").GetComponent<UIController>();
    }

    // Update is called once per frame
    void Update()
    {
        float distanceToPlayer = Vector3.Distance(player.position, transform.position);

        if (distanceToPlayer <= detectionRadius)
        {
            //警告レベル設定
            if (distanceToPlayer <= detectionRadius * 0.4) UI.alertSpeedUp = true;
            else UI.alertSpeedUp = false;

            if (IsPlayerInSight())
            {
                if (!PlayerScript.isInBox) StartChasing();
            }
            else
            {
                if (isChasing && PlayerScript.isInBox && !checkedInSight)
                {
                    StartCoroutine(CheckInSight());
                }
            }

            //目的地に到達した時
            if (!agent.pathPending && agent.remainingDistance < 0.5f)
            {
                if (isChasing) agent.SetDestination(player.position);
                else GoToNextPatrolPoint();
            }
        }
        else
        {
            if (isChasing)
            {
                StopChasing();
            }

            //目的地に到達した時
            if (!agent.pathPending && agent.remainingDistance < 0.3f)
            {
                GoToNextPatrolPoint();
            }
        }
        
    }

    public void StartChasing()
    {
        if (PlayerScript.isTransparent == true) return;
        isChasing = true;
        UI.isChasing = true;
        isDefaultRotation = false;
        agent.SetDestination(player.position);
    }

    IEnumerator CheckInSight()
    {
        checkedInSight = true;
        yield return new WaitForSeconds(0.1f);
        if (!IsPlayerInSight())
        {
            isChasing = false;
            StartCoroutine(StopChasingAfterDelay(4f));
        }
        checkedInSight = false;
    }

    IEnumerator StopChasingAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        StopChasing();
    }

    void StopChasing()
    {
        isChasing = false;
        UI.isChasing = false;

        if (patrolPoints.Length >= 2)
        {
            GoToNextPatrolPoint();
        }
        else if (patrolPoints.Length == 1)
        {
            agent.SetDestination(patrolPoints[currentPatrolIndex].position);
        }
        else if (patrolPoints.Length == 0)
        {
            agent.ResetPath();
        }
    }

    void GoToNextPatrolPoint()
    {
        if (patrolPoints.Length == 0) return;
        if (patrolPoints.Length == 1)
        {
            if (!isDefaultRotation) ReturnDefaultRatation();
        }

        agent.SetDestination(patrolPoints[currentPatrolIndex].position);
        currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
    }

    void ReturnDefaultRatation()
    {
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            defaultRotation,
            120f * Time.deltaTime
        );

        // 一致したら終了
        if (Quaternion.Angle(transform.rotation, defaultRotation) < 1f)
        {
            transform.rotation = defaultRotation;
            isDefaultRotation = true;
        }
    }

    bool IsPlayerInSight()
    {
        Vector3 directionToPlayer = player.position - transform.position;
        float angle = Vector3.Angle(transform.forward, directionToPlayer);

        if (angle < fieldOfViewAngle * 0.5f)
        {
            // 正面方向に入ってる
            RaycastHit hit;
            if (Physics.Raycast(transform.position + Vector3.up + transform.forward * 0.5f, directionToPlayer.normalized, out hit, detectionRadius))
            {
                if (!PlayerScript.isInBox)
                {
                    if (hit.collider.CompareTag("Player")) return true;
                }
                if (PlayerScript.isInBox)
                {
                    if (isHideObjTag(hit.collider.gameObject.tag)) return true;
                }
            }
        }
        return false;
    }

    bool isHideObjTag(string checkingTag)
    {
        string[] tags = { "Barrel", "Closet", "Box" };
        foreach (var tag in tags)
        {
            if (checkingTag == tag) return true;
        }
        return false;
    }

    public void AlertToPosition(Vector3 alertPos)
    {
        if (isChasing) return;
        agent.SetDestination(alertPos);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        // 視野角の可視化
        Vector3 forward = transform.forward * detectionRadius;
        Vector3 left = Quaternion.Euler(0, -fieldOfViewAngle / 2, 0) * forward;
        Vector3 right = Quaternion.Euler(0, fieldOfViewAngle / 2, 0) * forward;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, transform.position + left);
        Gizmos.DrawLine(transform.position, transform.position + right);
    }
}
