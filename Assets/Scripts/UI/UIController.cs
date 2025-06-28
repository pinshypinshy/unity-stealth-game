using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using static ItemUtil;

public class UIController : MonoBehaviour
{
    [SerializeField] private GameObject startView;
    [SerializeField] private GameObject mainUI;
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
    [SerializeField] private Image alertImageUpper;
    [SerializeField] private Image alertImageDowner;
    float alertSpeed = 0.6f;
    public bool alertSpeedUp;
    float maxAlpha = 50 / 255f;
    public bool isChasing;
    bool wasChasing = false;
    float chaseStartTime;
    float fadeOutSpeed = 2f;
    float currentAlpha = 0f;
    //アイテムボタン
    [SerializeField] private GameObject itemUI;
    bool isVisibleItemView;
    [SerializeField] private Button itemButton;
    [SerializeField] private Text itemButtonText;
    [SerializeField] private RectTransform itemContent;
    private GameObject selectedCell;
    private ItemList selectedItem_item = ItemList.None;
    [SerializeField] private Button selectButton;
    [SerializeField] private Text selectButtonText;
    [SerializeField] private Text descriptionText_itemView;
    //装備の使用の処理
    [SerializeField] private GameObject toolUI;
    [SerializeField] private Text activateButtonText;
    //結晶選択の処理
    [SerializeField] private GameObject crystalSelectUI;
    [SerializeField] private RectTransform crystalContent;
    public ItemList selectedCrystal_crystal = ItemList.None;
    //記憶表示の処理
    [SerializeField] private GameObject memoryUI;
    [SerializeField] private Text memoryText;
    //ボタンとの接続オブジェクト
    private GameObject currentTarget;
    //スクロールビューのセル
    [SerializeField] private GameObject itemCellPrefab;
    [SerializeField] private GameObject itemCategoryCellPrefab;
    //アイテムゲット処理
    public Button getButton;
    //預ける処理
    [SerializeField] private GameObject depositUI;
    [SerializeField] private RectTransform ownedContent;
    [SerializeField] private RectTransform depositedContent;
    [SerializeField] private Button depositButton;
    bool isShowingView = false;
    //売る処理
    [SerializeField] private GameObject sellUI;
    [SerializeField] private RectTransform sellContent;
    [SerializeField] private Button sellButton;
    public Text priceDescriptionText;
    public ItemList selectedCrystal_sell = ItemList.None;
    //買う処理
    [SerializeField] private GameObject buyUI;
    [SerializeField] private RectTransform buyContent;
    [SerializeField] private Button buyButton;
    public Text itemDescriptionText;
    public ItemList selectedItem_buy = ItemList.None;
    //コイン
    [SerializeField] private Text coinText;
    //ミニマップ
    [SerializeField] private Image miniMapView;
    //パスコード
    [SerializeField] private GameObject passcodeUI;
    [SerializeField] private Button passcodeButton;
    [SerializeField] private Text passcodeText;
    [SerializeField] private Text ErrorMessageText;
    int currentDigit = 0;
    int currentCode = 0;
    [SerializeField] private GameObject secretWall;
    //箱に隠れる処理
    [SerializeField] private Button toggleBoxHideButton;
    [SerializeField] private Text toggleBoxHideButtonText;
    //スクリプト参照
    private GameManager gameManager;
    private PlayerScript playerScript_instance;
    private PlayerMovement playerMovement;
    private AudioController audioController;

    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        playerScript_instance = GameObject.Find("Player").GetComponent<PlayerScript>();
        playerMovement = GameObject.Find("Player").GetComponent<PlayerMovement>();
        audioController = GameObject.Find("AudioController").GetComponent<AudioController>();

        if (SceneManager.GetActiveScene().name == "Floor_1")
        {
            hpText.text = $"HP: {PlayerScript.hp}";
        }
        if (SceneManager.GetActiveScene().name != "Floor_1")
        {
            Debug.Log("このシーンでは敵アラートは表示しません");
        }
        if (SceneManager.GetActiveScene().name == "CrystalDepot")
        {
            coinText.text = "コイン: " + PlayerScript.coins;
        }

        if (!GameManager.isStarted)
        {
            Time.timeScale = 0;
            startView.SetActive(true);
        }

        if (PlayerScript.usingTool != ItemList.None)
        {
            UseTool();
        }

        if (PlayerScript.hasMiniMap)
        {
            if (miniMapView != null) miniMapView.gameObject.SetActive(true);
        }
        else
        {
            if (miniMapView != null) miniMapView.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (SceneManager.GetActiveScene().name == "Floor_1")
        {
            EnemyAlert();
            hpText.text = $"HP: {PlayerScript.hp}";
        }


        if (!GameManager.isStarted)
        {
            if (Input.GetMouseButtonDown(0))
            {
                GameManager.isStarted = true;
                Time.timeScale = 1f;
                startView.SetActive(false);
            }
        }
    }

    //ゲーム結果処理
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
        audioController.PlayButtonSound();
        gameManager.Initialize();
        SceneManager.LoadScene("Floor_1");
        Time.timeScale = 1;
    }

    public void touchedResetButton()
    {
        audioController.PlayButtonSound();
        gameManager.CompletelyInitialize();
        SceneManager.LoadScene("Floor_1");
        Time.timeScale = 1;
    }

    //敵アラート処理
    public void EnemyAlert()
    {
        if (alertSpeedUp) alertSpeed = 0.9f;
        else alertSpeed = 0.6f;

        if (isChasing)
        {
            if (!wasChasing)
            {
                chaseStartTime = Time.time;
                wasChasing = true;
            }
            currentAlpha = Mathf.PingPong((Time.time - chaseStartTime) * alertSpeed, maxAlpha);
        }
        else
        {
            if (wasChasing)
            {
                wasChasing = false;
            }
            currentAlpha = Mathf.MoveTowards(currentAlpha, 0f, fadeOutSpeed * Time.deltaTime);
        }

        Color c = alertImageUpper.color;
        c.a = currentAlpha;
        alertImageUpper.color = c;
        alertImageDowner.color = c;
    }

    //アイテムボタン処理
    public void touchedItemsButton()
    {
        audioController.PlayButtonSound();
        if (!isVisibleItemView)
        {
            HideAllActionButton();
            isShowingView = true;
            isVisibleItemView = true;
            itemButtonText.text = "閉じる";
            itemUI.SetActive(true);
            toolUI.SetActive(false);
            RefreshAllCell_item();
        }
        else
        {
            isShowingView = false;
            isVisibleItemView = false;
            itemButtonText.text = "アイテム/記憶";
            itemUI.SetActive(false);
            if (PlayerScript.usingTool != ItemList.None) toolUI.SetActive(true);
            descriptionText_itemView.gameObject.SetActive(false);
            selectButton.gameObject.SetActive(false);
            selectedItem_item = ItemList.None;
        }
    }

    void RefreshAllCell_item()
    {
        ClearContent(itemContent);

        var crystals = new Dictionary<string, int>();
        var tools = new Dictionary<string, int>();
        var memories = new Dictionary<string, int>();
        foreach (var ownedItem in PlayerScript.ownedItems)
        {
            ItemList item = StringToItemList(ownedItem.Key);
            if (GetItemCategory(item) == ItemCategory.crystal)
            {
                crystals[ownedItem.Key] = ownedItem.Value;
            }
            if (GetItemCategory(item) == ItemCategory.tool)
            {
                tools[ownedItem.Key] = ownedItem.Value;
            }
            if (GetItemCategory(item) == ItemCategory.memory)
            {
                memories[ownedItem.Key] = ownedItem.Value;
            }
        }

        var categories = new List<(string title, Dictionary<string, int> items)>
        {
            ("結晶", crystals), ("装備", tools), ("記憶", memories)
        };
        foreach (var (title, items) in categories)
        {
            if (items.Count == 0) continue;
            CreateCell_category(title, itemContent);
            foreach (var item in items)
            {
                CreateCell_item(item.Key, item.Value, itemContent);
            }
        }
    }

    void CreateCell_category(string name, RectTransform parent)
    {
        GameObject cellObj = Instantiate(itemCategoryCellPrefab, parent);
        ItemCategoryCell cell = cellObj.GetComponent<ItemCategoryCell>();
        cell.Initialize(name, this);
    }

    void CreateCell_item(string name, int count, RectTransform parent)
    {
        GameObject cellObj = Instantiate(itemCellPrefab, parent);
        ItemCell cell = cellObj.GetComponent<ItemCell>();
        cell.cellType = CellType.item;
        cell.Initialize_item(StringToItemList(name), count, this);
    }

    public void touchedCell_item(ItemList item, GameObject currentCell)
    {
        if (GetItemCategory(item) == ItemCategory.crystal) return;
        if (item == ItemList.MiniMap) return;

        Color normalColor = new Color32(142, 142, 142, 255);
        Color selectedColor = new Color32(156, 156, 156, 255);
        Button btn;
        ColorBlock cb;

        if (selectedCell != null && currentCell != selectedCell)
        {
            btn = selectedCell.GetComponent<Button>();
            cb = btn.colors;
            cb.normalColor = normalColor; //ここで編集
            btn.colors = cb;
        }

        selectedCell = currentCell;

        btn = selectedCell.GetComponent<Button>();
        cb = btn.colors;
        cb.normalColor = selectedColor; //ここで編集
        btn.colors = cb;

        selectedItem_item = item;
        if (GetItemCategory(item) == ItemCategory.tool)
        {
            selectButtonText.text = "使用";
        }
        if (GetItemCategory(item) == ItemCategory.memory)
        {
            selectButtonText.text = "確認";
        }
        descriptionText_itemView.text = GetItemDescription(item);
        descriptionText_itemView.gameObject.SetActive(true);
        selectButton.gameObject.SetActive(true);
    }

    public void touchedSelectButton()
    {
        audioController.PlayButtonSound();
        if (GetItemCategory(selectedItem_item) == ItemCategory.tool)
        {
            PlayerScript.usingTool = selectedItem_item;
            UseTool();
            touchedItemsButton();
        }
        if (selectedItem_item == ItemList.Passcode)
        {
            CheckMemory(40, $"{GetDisplayName(selectedItem_item)}：{PlayerScript.ownedItems[selectedItem_item.ToString()]}");
        }
    }

    void UseTool()
    {
        toolUI.SetActive(true);

        if (PlayerScript.usingTool == ItemList.Helmet)
        {
            if (HelmetStatus.chargeLevel < 100f)
            {
                activateButtonText.text = "結晶を補充する";
            }
            else activateButtonText.text = "記憶を再生する";
        }
    }

    public void ActivateTool()
    {
        audioController.PlayButtonSound();
        if (PlayerScript.usingTool == ItemList.Helmet)
        {
            if (HelmetStatus.sleepingMemories.Count == 0)
            {
                Debug.Log("エラー：再生できる記憶がありません");
                return;
            }
            if (HelmetStatus.chargeLevel < 100)
            {
                SelectCrystal();
            }
            else
            {
                ItemList obtainedMemory = HelmetStatus.GetMemory();
                if (obtainedMemory == ItemList.MiniMap)
                {
                    PlayerScript.hasMiniMap = true;
                    PlayerPrefs.SetInt("MiniMap", 1);
                    if (miniMapView != null) miniMapView.gameObject.SetActive(true);
                    //アラートメッセージ
                    CheckMemory(20, "家の間取りを思い出した\n(今後はステージ内で画面左下にマップが表示されます)");
                }
                if (obtainedMemory == ItemList.Passcode)
                {
                    int code = Random.Range(1000, 10000);
                    PlayerScript.ownedItems["Passcode"] = code;
                    PlayerPrefs.SetInt("Passcode", code);

                    CheckMemory(40, $"{GetDisplayName(ItemList.Passcode)}：{PlayerScript.ownedItems[ItemList.Passcode.ToString()]}");
                }
            }
            if (HelmetStatus.chargeLevel < 100f) activateButtonText.text = "結晶を補充する";
            else activateButtonText.text = "記憶を再生する";

            Debug.Log($"chargeLevel:{HelmetStatus.chargeLevel}");
        }
    }

    void SelectCrystal()
    {
        mainUI.SetActive(false);
        isShowingView = true;
        HideAllActionButton();
        crystalSelectUI.SetActive(true);
        RefreshAllCell_crystal();
    }

    void RefreshAllCell_crystal()
    {
        ClearContent(crystalContent);

        foreach (var item_str in PlayerScript.ownedItems)
        {
            ItemList item = StringToItemList(item_str.Key);
            if (GetItemCategory(item) != ItemCategory.crystal) continue;
            CreateCell_crystal(item_str.Key, item_str.Value, crystalContent);
        }
    }

    void CreateCell_crystal(string name, int count, RectTransform parent)
    {
        GameObject cellObj = Instantiate(itemCellPrefab, parent);
        ItemCell cell = cellObj.GetComponent<ItemCell>();
        cell.cellType = CellType.crystal;
        cell.Initialize_crystal(name, count, this);
    }

    public void touchedCrystalConfirmButton()
    {
        audioController.PlayButtonSound();
        if (selectedCrystal_crystal == ItemList.None)
            return;
        PlayerScript.ownedItems[selectedCrystal_crystal.ToString()] -= 1;

        if (PlayerScript.ownedItems[selectedCrystal_crystal.ToString()] <= 0)
        {
            PlayerScript.ownedItems.Remove(selectedCrystal_crystal.ToString());
        }

        string ownedKey = "ownedItems_" + selectedCrystal_crystal.ToString();
        if (PlayerScript.ownedItems.ContainsKey(selectedCrystal_crystal.ToString()))
            PlayerPrefs.SetInt(ownedKey, PlayerScript.ownedItems[selectedCrystal_crystal.ToString()]);
        else
            PlayerPrefs.DeleteKey(ownedKey);

        HelmetStatus.ChargeCrystal(selectedCrystal_crystal);
        CloseCrystalView();
        Debug.Log($"chargeLevel:{HelmetStatus.chargeLevel}");
    }

    public void CloseCrystalView()
    {
        audioController.PlayButtonSound();
        selectedCrystal_crystal = ItemList.None;
        mainUI.SetActive(true);
        crystalSelectUI.SetActive(false);
        isShowingView = false;
        UseTool();
    }

    public void BackToInventory()
    {
        audioController.PlayButtonSound();
        toolUI.SetActive(false);
        PlayerScript.usingTool = ItemList.None;
    }

    void CheckMemory(int size, string message)
    {
        memoryUI.SetActive(true);
        mainUI.SetActive(false);
        memoryText.fontSize = size;
        memoryText.text = message;
    }

    public void CloseMemoryView()
    {
        audioController.PlayButtonSound();
        memoryUI.SetActive(false);
        mainUI.SetActive(true);
        memoryText.text = "";
    }

    //ActionButtonの処理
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

    //スクロールビュー用の関数
    void ClearContent(RectTransform content)
    {
        foreach (Transform child in content)
        {
            Destroy(child.gameObject);
        }
    }

    public void touchedGetButton()
    {
        audioController.PlayGetSound();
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

    //預ける処理
    public void touchedDepositButton()
    {
        audioController.PlayButtonSound();
        mainUI.SetActive(false);
        HideAllActionButton();
        isShowingView = true;
        depositUI.SetActive(true);
        RefreshAllCell_deposit();
    }

    public void CloseDepositView()
    {
        audioController.PlayButtonSound();
        mainUI.SetActive(true);
        isShowingView = false;
        depositUI.SetActive(false);
        ClearContent(ownedContent);
        ClearContent(depositedContent);
    }

    void RefreshAllCell_deposit()
    {
        ClearContent(ownedContent);
        ClearContent(depositedContent);

        foreach (var item_str in PlayerScript.ownedItems)
        {
            ItemList item = StringToItemList(item_str.Key);
            if (GetItemCategory(item) != ItemCategory.crystal) continue;
            CreateCell_deposit(item_str.Key, item_str.Value, true, ownedContent);
        }

        foreach (var item_str in PlayerScript.depositedItems)
        {
            CreateCell_deposit(item_str.Key, item_str.Value, false, depositedContent);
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
    
    //売る処理
    public void touchedSellButton()
    {
        audioController.PlayButtonSound();
        mainUI.SetActive(false);
        HideAllActionButton();
        coinText.gameObject.SetActive(true);
        isShowingView = true;
        sellUI.SetActive(true);
        RefreshAllCell_sell();
    }

    public void CloseSellView()
    {
        audioController.PlayButtonSound();
        mainUI.SetActive(true);
        isShowingView = false;
        sellUI.SetActive(false);
        ClearContent(sellContent);
        selectedCrystal_sell = ItemList.None;
    }

    public void touchedSellConfirmButton()
    {
        if (selectedCrystal_sell == ItemList.None)
            return;
        audioController.PlayButtonSound();
        if (PlayerPrefs.GetInt("ownedItems_Helmet", 0) == 1 || PlayerScript.coins >= 400)
        {
            priceDescriptionText.text = "結晶を売る必要はないようだ";
            return;
        }
        PlayerScript.ownedItems[selectedCrystal_sell.ToString()] -= 1;

        PlayerScript.coins += GetItemPrice(selectedCrystal_sell);
        PlayerPrefs.SetInt("coins", PlayerScript.coins);
        coinText.text = "コイン: " + PlayerScript.coins;

        if (PlayerScript.ownedItems[selectedCrystal_sell.ToString()] <= 0)
        {
            PlayerScript.ownedItems.Remove(selectedCrystal_sell.ToString());
        }

        RefreshAllCell_sell();

        string ownedKey = "ownedItems_" + selectedCrystal_sell.ToString();
        if (PlayerScript.ownedItems.ContainsKey(selectedCrystal_sell.ToString()))
            PlayerPrefs.SetInt(ownedKey, PlayerScript.ownedItems[selectedCrystal_sell.ToString()]);
        else
            PlayerPrefs.DeleteKey(ownedKey);
        selectedCrystal_sell = ItemList.None;
    }

    void RefreshAllCell_sell()
    {
        ClearContent(sellContent);
        priceDescriptionText.text = "";

        foreach (var item_str in PlayerScript.ownedItems)
        {
            ItemList item = StringToItemList(item_str.Key);
            if (GetItemCategory(item) != ItemCategory.crystal) continue;
            CreateCell_sell(item_str.Key, item_str.Value, sellContent);
        }
    }

    void CreateCell_sell(string name, int count, RectTransform parent)
    {
        GameObject cellObj = Instantiate(itemCellPrefab, parent);
        ItemCell cell = cellObj.GetComponent<ItemCell>();
        cell.cellType = CellType.sell;
        cell.Initialize_sell(name, count, this);
    }

    //買う処理
    public void toucedBuyButton()
    {
        audioController.PlayButtonSound();
        mainUI.SetActive(false);
        HideAllActionButton();
        coinText.gameObject.SetActive(true);
        isShowingView = true;
        buyUI.SetActive(true);
        RefreshAllCell_buy();
    }

    public void closeBuyView()
    {
        audioController.PlayButtonSound();
        mainUI.SetActive(true);
        isShowingView = false;
        buyUI.SetActive(false);
        selectedItem_buy = ItemList.None;
        itemDescriptionText.text = "";
    }

    public void toucedBuyConfirmButton()
    {
        audioController.PlayButtonSound();
        if (selectedItem_buy == ItemList.None) return;

        if (PlayerScript.coins < GetItemPrice(selectedItem_buy))
        {
            itemDescriptionText.text = "コインが足りません";
            return;
        }

        if (selectedItem_buy == ItemList.Helmet)
        {
            PlayerScript.ownedItems[selectedItem_buy.ToString()] = 1;
            PlayerPrefs.SetInt("ownedItems_Helmet", 1);

            PlayerScript.coins -= GetItemPrice(selectedItem_buy);
            PlayerPrefs.SetInt("coins", PlayerScript.coins);
            coinText.text = "コイン: " + PlayerScript.coins;
        }
        else
        {
            Debug.Log("設定されていないアイテム");
        }
        RefreshAllCell_buy();
    }

    void RefreshAllCell_buy()
    {
        ClearContent(buyContent);
        itemDescriptionText.text = "";

        
        if (PlayerPrefs.GetInt("ownedItems_Helmet", 0) == 0)
        {
            CreateCell_buy("Helmet", 400, buyContent);
        }
    }

    void CreateCell_buy(string name, int coin, RectTransform parent)
    {
        GameObject cellObj = Instantiate(itemCellPrefab, parent);
        ItemCell cell = cellObj.GetComponent<ItemCell>();
        cell.cellType = CellType.buy;
        cell.Initialize_buy(name, coin, this);
    }

    //パスコード処理
    public void touchedPasscodeButton()
    {
        mainUI.SetActive(false);
        isShowingView = true;
        HideAllActionButton();
        passcodeUI.SetActive(true);
        ErrorMessageText.text = "";
    }

    public void closePasscodeView()
    {
        currentDigit = 0;
        currentCode = 0;
        ErrorMessageText.text = "";
        passcodeText.text = "";
        passcodeUI.SetActive(false);
        isShowingView = false;
        mainUI.SetActive(true);
    }

    public void touchedKeybord(int number)
    {
        audioController.PlayButtonSound();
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
            if (currentCode == PlayerPrefs.GetInt("Passcode", 0))
            {
                secretWall.GetComponent<WallMovement>().isValid = true;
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
        if (currentTarget.tag == "Closet")
        {
            audioController.PlayClosetSound();
        }
        if (currentTarget.tag == "Barrel")
        {
            audioController.PlayBarrelSound();
        }
        if (!PlayerScript.isInBox)
        {
            PlayerScript.isInBox = true;
            playerScript_instance.SetActive_DefaultSkin(false);
            playerMovement.HideInBox(currentTarget);
            toggleBoxHideButtonText.text = "出る";
        }
        else
        {
            PlayerScript.isInBox = false;
            playerScript_instance.SetActive_DefaultSkin(true);
            playerMovement.LeaveBox();
            toggleBoxHideButtonText.text = "隠れる";
        }
    }
}
