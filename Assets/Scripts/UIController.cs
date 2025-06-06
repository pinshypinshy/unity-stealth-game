using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    [SerializeField] private Text gameOverText;
    [SerializeField] private Text gameClearText;
    [SerializeField] private Image resultBackground;
    bool isVisibleItemView;
    [SerializeField] private Image itemView;
    [SerializeField] private Text itemButtonText;
    [SerializeField] private Text itemListText;
    public Button getButton;

    public void touchedItemsButton()
    {
        if (!isVisibleItemView)
        {
            isVisibleItemView = true;
            itemButtonText.text = "閉じる";
            itemView.gameObject.SetActive(true);
            itemListText.gameObject.SetActive(true);
            itemListText.text = SearchOwnedItems();
        }
        else
        {
            isVisibleItemView = false;
            itemButtonText.text = "アイテム";
            itemView.gameObject.SetActive(false);
            itemListText.gameObject.SetActive(false);
        }
    }

    string SearchOwnedItems()
    {
        if (PlayerScript.ownedItems.Count == 0)
        {
            return "アイテムがありません。";
        }

        string newText = "";
        foreach (KeyValuePair<string, int> pair in PlayerScript.ownedItems)
        {
            newText += pair.Key + " " + pair.Value.ToString() + "\n";
        }
        return newText;
    }

    public void GameOver()
    {
        gameOverText.gameObject.SetActive(true);
        resultBackground.gameObject.SetActive(true);
    }

    public void GameClear()
    {
        gameClearText.gameObject.SetActive(true);
        resultBackground.gameObject.SetActive(true);
    }
}
