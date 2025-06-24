using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    UIController UI;

    void Start()
    {
        UI = GameObject.Find("UIController").GetComponent<UIController>();
    }

    private void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.tag == "Player")
        {
            col.gameObject.GetComponent<PlayerScript>().EnemyDamage();
            this.gameObject.GetComponent<EnemyMovement>().StartChasing();
            if (PlayerScript.isInBox) UI.touchedToggleBoxHideButton();
        }
    }
}
