using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UIController : MonoBehaviour
{
    [SerializeField] private Text gameOverText;
    [SerializeField] private Text gameClearText;
    [SerializeField] private Image resultBackground;
    [SerializeField] private Button retryButton;
    bool isVisibleItemView;
    [SerializeField] private Image itemView;
    [SerializeField] private Text itemButtonText;
    [SerializeField] private Text itemListText;
    public Button getButton;
    private GameObject currentTarget;

    [SerializeField] private ScrollRect ownedView;
    [SerializeField] private RectTransform ownedContent;
    [SerializeField] private ScrollRect depositedView;
    [SerializeField] private RectTransform depositedContent;
    [SerializeField] private GameObject itemCellPrefab;
    private GameManager gameManager;

    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    public void GameOver()
    {
        gameOverText.gameObject.SetActive(true);
        resultBackground.gameObject.SetActive(true);
        retryButton.gameObject.SetActive(true);
    }

    public void GameClear()
    {
        gameClearText.gameObject.SetActive(true);
        resultBackground.gameObject.SetActive(true);
        retryButton.gameObject.SetActive(true);
    }

    public void touchedRetryButton()
    {
        SceneManager.LoadScene("Floor_1");
        Time.timeScale = 1;
        gameManager.Initialize();
    }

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

    public void ShowGetButton(GameObject target)
    {
        if (currentTarget != null && currentTarget != target)
            return;

        getButton.gameObject.SetActive(true);
        currentTarget = target;
    }

    public void HideGetButton(GameObject target)
    {
        if (currentTarget == target)
        {
            getButton.gameObject.SetActive(false);
            currentTarget = null;
        }
    }

    public void touchedGetButton()
    {
        getButton.gameObject.SetActive(false);
        string itemName = currentTarget.GetComponent<ItemGetScript>().itemName;
        Destroy(currentTarget);
        currentTarget = null;

        if (PlayerScript.ownedItems.ContainsKey(itemName))
        {
            PlayerScript.ownedItems[itemName] += 1;
        }
        else
        {
            PlayerScript.ownedItems[itemName] = 1;
        }
    }

    public void touchedDepositButton()
    {
        ownedView.gameObject.SetActive(true);
        depositedView.gameObject.SetActive(true);
        RefreshAllCell();
    }

    public void CloseDepositView()
    {
        ownedView.gameObject.SetActive(false);
        depositedView.gameObject.SetActive(false);
        ClearContent(ownedContent);
        ClearContent(depositedContent);
    }

    public void RefreshAllCell()
    {
        ClearContent(ownedContent);
        ClearContent(depositedContent);

        foreach (var item in PlayerScript.ownedItems)
        {
            CreateCell(item.Key, item.Value, true, ownedContent);
        }

        foreach (var item in PlayerScript.depositedItem)
        {
            CreateCell(item.Key, item.Value, false, depositedContent);
        }
    }

    void ClearContent(RectTransform content)
    {
        foreach (Transform child in content)
        {
            Destroy(child.gameObject);
        }
    }

    void CreateCell(string name, int count, bool isOwned, RectTransform parent)
    {
        GameObject cellObj = Instantiate(itemCellPrefab, parent);
        ItemCell cell = cellObj.GetComponent<ItemCell>();
        cell.Initialize(name, count, isOwned, this);
    }

    public void TransferItem(string name, bool fromOwned)
    {
        Dictionary<string, int> source = fromOwned ? PlayerScript.ownedItems : PlayerScript.depositedItem;
        Dictionary<string, int> target = fromOwned ? PlayerScript.depositedItem : PlayerScript.ownedItems;

        if (source.ContainsKey(name))
        {
            int count = source[name];
            source.Remove(name);

            if (target.ContainsKey(name))
                target[name] += count;
            else
                target[name] = count;

            RefreshAllCell();
        }
    }
}
