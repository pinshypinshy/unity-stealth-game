using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using static ItemUtil;

public class UIController : MonoBehaviour
{
    //HP
    [SerializeField] private Text hpText;
    //ゲーム結果
    [SerializeField] private Text gameOverText;
    [SerializeField] private Text gameClearText;
    [SerializeField] private Image resultBackground;
    [SerializeField] private Button retryButton;
    [SerializeField] private Button resetButton;
    [SerializeField] private Button resetButton_clear;
    //敵アラート
    [SerializeField] private Image alartImageUpper;
    [SerializeField] private Image alartImageDowner;
    float alartSpeed = 0.6f;
    public bool alartSpeedUp;
    float maxAlpha = 50 / 255f;
    public bool isChasing;
    bool wasChasing = false;
    float chaseStartTime;
    float fadeOutSpeed = 2f;
    float currentAlpha = 0f;
    //アイテムボタン
    bool isVisibleItemView;
    [SerializeField] private Button itemButton;
    [SerializeField] private Image itemView;
    [SerializeField] private Text itemButtonText;
    [SerializeField] private Text itemListText;
    //ボタンとの接続オブジェクト
    private GameObject currentTarget;
    //アイテムゲット処理
    public Button getButton;
    //預ける処理
    [SerializeField] private ScrollRect ownedView;
    [SerializeField] private RectTransform ownedContent;
    [SerializeField] private ScrollRect depositedView;
    [SerializeField] private RectTransform depositedContent;
    [SerializeField] private GameObject itemCellPrefab;
    [SerializeField] private GameObject depositedTitle;
    [SerializeField] private GameObject ownedTitle;
    [SerializeField] private GameObject closeDepositButton;
    [SerializeField] private Button depositButton;
    bool isShowingView = false;
    //売る処理
    [SerializeField] private ScrollRect sellView;
    [SerializeField] private RectTransform sellContent;
    [SerializeField] private GameObject sellTitle;
    [SerializeField] private GameObject sellConfirmButton;
    [SerializeField] private GameObject cancelSellButton;
    [SerializeField] private Button sellButton;
    public Text priceDescriptionText;
    public string selectedCrystal = "";
    //買う処理
    [SerializeField] private ScrollRect buyView;
    [SerializeField] private RectTransform buyContent;
    [SerializeField] private GameObject buyTitle;
    [SerializeField] private GameObject buyConfirmButton;
    [SerializeField] private GameObject cancelBuyButton;
    [SerializeField] private Button buyButton;
    [SerializeField] private Text itemDescriptionText;
    public string selectedItem = "";
    //コイン
    [SerializeField] private Text coinText;
    //パスコード
    [SerializeField] private Button passcodeButton;
    [SerializeField] private Text passcodeText;
    [SerializeField] private Image passcodeTextBackground;
    [SerializeField] private GameObject keybord;
    [SerializeField] private Text ErrorMessageText;
    [SerializeField] private GameObject closePasscodeButton;
    int currentDigit = 0;
    int currentCode = 0;
    [SerializeField] private GameObject secretWall;
    //箱に隠れる処理
    [SerializeField] private Button toggleBoxHideButton;
    [SerializeField] private Text toggleBoxHideButtonText;
    //スクリプト参照
    private GameManager gameManager;
    private PlayerScript playerScript;
    private PlayerMovement playerMovement;

    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        playerScript = GameObject.Find("Player").GetComponent<PlayerScript>();
        playerMovement = GameObject.Find("Player").GetComponent<PlayerMovement>();
        if (SceneManager.GetActiveScene().name != "Floor_1")
        {
            Debug.Log("このシーンでは敵アラートは表示しません");
        }
        if (SceneManager.GetActiveScene().name == "CrystalDepot")
        {
            coinText.text = "コイン: " + PlayerScript.coins;
        }
    }

    void Update()
    {
        if (SceneManager.GetActiveScene().name == "Floor_1")
        {
            EnemyAlart();
            hpText.text = $"HP: {PlayerScript.hp}";
        }

    }

    public void GameOver()
    {
        gameOverText.gameObject.SetActive(true);
        resultBackground.gameObject.SetActive(true);
        retryButton.gameObject.SetActive(true);
        resetButton.gameObject.SetActive(true);
    }

    public void GameClear()
    {
        gameClearText.gameObject.SetActive(true);
        resultBackground.gameObject.SetActive(true);
        resetButton_clear.gameObject.SetActive(true);
    }

    public void touchedRetryButton()
    {
        gameManager.Initialize();
        SceneManager.LoadScene("Floor_1");
        Time.timeScale = 1;
    }

    public void touchedResetButton()
    {
        gameManager.CompletelyInitialize();
        SceneManager.LoadScene("Floor_1");
        Time.timeScale = 1;
    }

    public void EnemyAlart()
    {
        if (alartSpeedUp) alartSpeed = 0.9f;
        else alartSpeed = 0.6f;

        if (isChasing)
        {
            if (!wasChasing)
            {
                chaseStartTime = Time.time;
                wasChasing = true;
            }
            currentAlpha = Mathf.PingPong((Time.time - chaseStartTime) * alartSpeed, maxAlpha);
        }
        else
        {
            if (wasChasing)
            {
                wasChasing = false;
            }
            currentAlpha = Mathf.MoveTowards(currentAlpha, 0f, fadeOutSpeed * Time.deltaTime);
        }

        Color c = alartImageUpper.color;
        c.a = currentAlpha;
        alartImageUpper.color = c;
        alartImageDowner.color = c;
    }

    public void touchedItemsButton()
    {
        if (!isVisibleItemView)
        {
            HideAllActionButton();
            isShowingView = true;
            isVisibleItemView = true;
            itemButtonText.text = "閉じる";
            itemView.gameObject.SetActive(true);
            itemListText.gameObject.SetActive(true);
            itemListText.text = SearchOwnedItems();
        }
        else
        {
            isShowingView = false;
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

    public void ShowAnyButton(GameObject target, ButtonType buttonType)
    {
        if (currentTarget != null && currentTarget != target)
            return;
        if (isShowingView)
            return;

        if (buttonType == ButtonType.getButton)
        {
            HideAllActionButton();
            getButton.gameObject.SetActive(true);
        }
        if (buttonType == ButtonType.brokerButton)
        {
            HideAllActionButton();
            depositButton.gameObject.SetActive(true);
            sellButton.gameObject.SetActive(true);
            buyButton.gameObject.SetActive(true);
        }
        if (buttonType == ButtonType.passcodeButton)
        {
            HideAllActionButton();
            passcodeButton.gameObject.SetActive(true);
        }
        if (buttonType == ButtonType.toggleBoxHideButton)
        {
            HideAllActionButton();
            toggleBoxHideButton.gameObject.SetActive(true);
        }
        currentTarget = target;
    }

    public void HideAnyButton(GameObject target)
    {
        if (currentTarget == target)
        {
            HideAllActionButton();
            currentTarget = null;
        }
    }

    void HideAllActionButton()
    {
        if (getButton != null)
            getButton.gameObject.SetActive(false);
        if (depositButton != null)
            depositButton.gameObject.SetActive(false);
        if (sellButton != null)
            sellButton.gameObject.SetActive(false);
        if (buyButton != null)
            buyButton.gameObject.SetActive(false);
        if (passcodeButton != null)
            passcodeButton.gameObject.SetActive(false);
        if (toggleBoxHideButton != null)
            toggleBoxHideButton.gameObject.SetActive(false);
    }

    void SetActive_AllMainUI(bool isActive)
    {
        itemButton.gameObject.SetActive(isActive);
        if (coinText != null)
            coinText.gameObject.SetActive(isActive);
        if (hpText != null)
            hpText.gameObject.SetActive(isActive);
    }

    public void touchedGetButton()
    {
        getButton.gameObject.SetActive(false);
        string itemName = currentTarget.GetComponent<ItemGetScript>().itemName;
        string itemID = currentTarget.GetComponent<ItemGetScript>().itemID;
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

        if (itemName == "RedCrystal")
        {
            gameManager.GameClear();
            return;
        }
        PlayerPrefs.SetInt(itemID, 1);
        PlayerPrefs.SetInt("ownedItems_" + itemName, PlayerScript.ownedItems[itemName]);
    }

    public void touchedDepositButton()
    {
        SetActive_AllMainUI(false);
        HideAllActionButton();
        isShowingView = true;
        SetActive_DepositUI(true);
        RefreshAllCell_deposit();
    }

    public void CloseDepositView()
    {
        SetActive_AllMainUI(true);
        isShowingView = false;
        SetActive_DepositUI(false);
        ClearContent(ownedContent);
        ClearContent(depositedContent);
    }

    void SetActive_DepositUI(bool isActive)
    {
        ownedView.gameObject.SetActive(isActive);
        depositedView.gameObject.SetActive(isActive);
        ownedTitle.SetActive(isActive);
        depositedTitle.SetActive(isActive);
        closeDepositButton.SetActive(isActive);
    }

    public void touchedSellButton()
    {
        SetActive_AllMainUI(false);
        HideAllActionButton();
        coinText.gameObject.SetActive(true);
        isShowingView = true;
        SetActive_SellUI(true);
        RefreshAllCell_sell();
    }

    public void CloseSellView()
    {
        SetActive_AllMainUI(true);
        isShowingView = false;
        SetActive_SellUI(false);
        ClearContent(sellContent);
        selectedCrystal = "";
    }

    public void touchedSellConfirmButton()
    {
        if (selectedCrystal == "")
            return;
        PlayerScript.ownedItems[selectedCrystal] -= 1;

        ItemList itemList = StringToItemList(selectedCrystal);
        PlayerScript.coins += GetItemPrice(itemList);
        PlayerPrefs.SetInt("coins", PlayerScript.coins);
        coinText.text = "コイン: " + PlayerScript.coins;

        if (PlayerScript.ownedItems[selectedCrystal] <= 0)
        {
            PlayerScript.ownedItems.Remove(selectedCrystal);
        }

        RefreshAllCell_sell();

        string ownedKey = "ownedItems_" + selectedCrystal;
        if (PlayerScript.ownedItems.ContainsKey(selectedCrystal))
            PlayerPrefs.SetInt(ownedKey, PlayerScript.ownedItems[selectedCrystal]);
        else
            PlayerPrefs.DeleteKey(ownedKey);
        selectedCrystal = "";
    }

    void SetActive_SellUI(bool isActive)
    {
        sellView.gameObject.SetActive(isActive);
        sellTitle.SetActive(isActive);
        sellConfirmButton.SetActive(isActive);
        cancelSellButton.SetActive(isActive);
        priceDescriptionText.gameObject.SetActive(isActive);
    }

    public void toucedBuyButton()
    {
        SetActive_AllMainUI(false);
        HideAllActionButton();
        coinText.gameObject.SetActive(true);
        isShowingView = true;
        SetActive_BuyUI(true);
        RefreshAllCell_buy();
    }

    public void closeBuyView()
    {
        SetActive_AllMainUI(true);
        isShowingView = false;
        SetActive_BuyUI(false);
        selectedItem = "";
        itemDescriptionText.text = "";
    }

    public void toucedBuyConfirmButton()
    {
        if (selectedItem == "") return;

        if (PlayerScript.coins < 500)
        {
            itemDescriptionText.text = "コインが足りません";
            return;
        }

        if (selectedItem == "暗証番号")
        {
            int code = Random.Range(1000, 10000);
            PlayerScript.ownedItems["暗証番号"] = code;
            PlayerPrefs.SetInt("passcode", code);

            PlayerScript.coins -= 500;
            PlayerPrefs.SetInt("coins", PlayerScript.coins);
            coinText.text = "コイン: " + PlayerScript.coins;
        }
        else
        {
            Debug.Log("設定されていないアイテム");
        }

        RefreshAllCell_buy();
        itemDescriptionText.text = "暗証番号はアイテム一覧で確認できます";
    }

    void SetActive_BuyUI(bool isActive)
    {
        buyView.gameObject.SetActive(isActive);
        buyTitle.SetActive(isActive);
        buyConfirmButton.SetActive(isActive);
        cancelBuyButton.SetActive(isActive);
        itemDescriptionText.gameObject.SetActive(isActive);
    }

    void ClearContent(RectTransform content)
    {
        foreach (Transform child in content)
        {
            Destroy(child.gameObject);
        }
    }

    void RefreshAllCell_deposit()
    {
        ClearContent(ownedContent);
        ClearContent(depositedContent);

        foreach (var item in PlayerScript.ownedItems)
        {
            CreateCell_deposit(item.Key, item.Value, true, ownedContent);
        }

        foreach (var item in PlayerScript.depositedItems)
        {
            CreateCell_deposit(item.Key, item.Value, false, depositedContent);
        }
    }

    void CreateCell_deposit(string name, int count, bool isOwned, RectTransform parent)
    {
        GameObject cellObj = Instantiate(itemCellPrefab, parent);
        ItemCell cell = cellObj.GetComponent<ItemCell>();
        cell.cellType = CellType.deposit;
        cell.Initialize_deposit(name, count, isOwned, this);
    }

    public void TransferItem_deposit(string name, bool fromOwned)
    {
        Dictionary<string, int> source = fromOwned ? PlayerScript.ownedItems : PlayerScript.depositedItems;
        Dictionary<string, int> target = fromOwned ? PlayerScript.depositedItems : PlayerScript.ownedItems;

        if (!source.ContainsKey(name))
            return;

        source[name] -= 1;
        if (source[name] <= 0)
        {
            source.Remove(name);
        }

        if (target.ContainsKey(name))
            target[name] += 1;
        else
            target[name] = 1;

        string ownedKey = "ownedItems_" + name;
        string depositedKey = "depositedItems_" + name;
        if (PlayerScript.ownedItems.ContainsKey(name))
            PlayerPrefs.SetInt(ownedKey, PlayerScript.ownedItems[name]);
        else
            PlayerPrefs.DeleteKey(ownedKey);

        if (PlayerScript.depositedItems.ContainsKey(name))
            PlayerPrefs.SetInt(depositedKey, PlayerScript.depositedItems[name]);
        else
            PlayerPrefs.DeleteKey(depositedKey);

        RefreshAllCell_deposit();
    }

    void RefreshAllCell_sell()
    {
        ClearContent(sellContent);
        priceDescriptionText.text = "";

        foreach (var item in PlayerScript.ownedItems)
        {
            CreateCell_sell(item.Key, item.Value, sellContent);
        }
    }

    void CreateCell_sell(string name, int count, RectTransform parent)
    {
        GameObject cellObj = Instantiate(itemCellPrefab, parent);
        ItemCell cell = cellObj.GetComponent<ItemCell>();
        cell.cellType = CellType.sell;
        cell.Initialize_sell(name, count, this);
    }

    void RefreshAllCell_buy()
    {
        ClearContent(buyContent);
        itemDescriptionText.text = "";

        if (PlayerPrefs.GetInt("passcode", 0) == 0)
        {
            CreateCell_buy("暗証番号", 500, buyContent);
        }
    }

    void CreateCell_buy(string name, int coin, RectTransform parent)
    {
        GameObject cellObj = Instantiate(itemCellPrefab, parent);
        ItemCell cell = cellObj.GetComponent<ItemCell>();
        cell.cellType = CellType.buy;
        cell.Initialize_buy(name, coin, this);
    }

    public void touchedPasscodeButton()
    {
        SetActive_AllMainUI(false);
        isShowingView = true;
        HideAllActionButton();
        SetActive_PasscodeUI(true);
        ErrorMessageText.text = "";
    }

    public void closePasscodeView()
    {
        currentDigit = 0;
        currentCode = 0;
        ErrorMessageText.text = "";
        passcodeText.text = "";
        SetActive_PasscodeUI(false);
        isShowingView = false;
        SetActive_AllMainUI(true);
    }

    void SetActive_PasscodeUI(bool isActive)
    {
        passcodeText.gameObject.SetActive(isActive);
        passcodeTextBackground.gameObject.SetActive(isActive);
        keybord.SetActive(isActive);
        ErrorMessageText.gameObject.SetActive(isActive);
        closePasscodeButton.SetActive(isActive);
    }

    public void touchedKeybord(int number)
    {
        ErrorMessageText.text = "";
        if (number == 0 && currentDigit == 0)
        {
            ErrorMessageText.text = "最初に0は入力できません";
            return;
        }
        currentDigit += 1;
        currentCode = currentCode * 10 + number;
        passcodeText.text = currentCode.ToString();
        if (currentDigit == 4)
        {
            if (currentCode == PlayerPrefs.GetInt("passcode", 0))
            {
                Destroy(secretWall);
                closePasscodeView();
            }
            else
            {
                currentDigit = 0;
                currentCode = 0;
                ErrorMessageText.text = "パスコードが違います";
            }
        }
    }

    public void touchedToggleBoxHideButton()
    {
        if (!PlayerScript.isInBox)
        {
            PlayerScript.isInBox = true;
            playerScript.SetActive_DefaultSkin(false);
            playerMovement.HideInBox(currentTarget);
            toggleBoxHideButtonText.text = "出る";
        }
        else
        {
            PlayerScript.isInBox = false;
            playerScript.SetActive_DefaultSkin(true);
            playerMovement.LeaveBox();
            toggleBoxHideButtonText.text = "隠れる";
        }
    }
}
