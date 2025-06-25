using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GateScript : MonoBehaviour
{
    string floor_1 = "Floor_1";
    string crystalDepot = "CrystalDepot";
    private void OnTriggerEnter(Collider col)
    {
        if (col.gameObject.tag == "Player")
        {
            StartCoroutine(GoToNextScene());
        }
    }

    IEnumerator GoToNextScene()
    {
        yield return new WaitForSeconds(0.2f);
        string sceneName = SceneManager.GetActiveScene().name;
        if (sceneName == floor_1)
        {
            SceneManager.LoadScene(crystalDepot);
        }
        else if (sceneName == crystalDepot)
        {
            SceneManager.LoadScene(floor_1);
        }
    }
}
