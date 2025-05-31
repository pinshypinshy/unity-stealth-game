using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    public Text gameOverText;
    public Image gameOverBackground;

    public void GameOver()
    {
        gameOverText.gameObject.SetActive(true);
        gameOverBackground.gameObject.SetActive(true);
    }
}
