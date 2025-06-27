using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GateScript : MonoBehaviour
{
    string floor_1 = "Floor_1";
    string crystalDepot = "CrystalDepot";
    AudioController audioController;
    PlayerMovement playerMovement;

    void Start()
    {
        audioController = GameObject.Find("AudioController").GetComponent<AudioController>();
        playerMovement = GameObject.Find("Player").GetComponent<PlayerMovement>();
    }

    private void OnTriggerEnter(Collider col)
    {
        if (col.gameObject.tag == "Player")
        {
            audioController.PlayWarpSound();
            StartCoroutine(GoToNextScene());
        }
    }

    IEnumerator GoToNextScene()
    {
        yield return new WaitForSeconds(0.2f);
        playerMovement.isWarping = true;
        yield return new WaitForSeconds(0.5f);

        string sceneName = SceneManager.GetActiveScene().name;
        if (sceneName == floor_1)
        {
            SceneManager.LoadScene(crystalDepot);
        }
        else if (sceneName == crystalDepot)
        {
            SceneManager.LoadScene(floor_1);
        }
        else
        {
            Debug.Log("エラー：現在のシーン名は登録されていません");
        }
    }
}
