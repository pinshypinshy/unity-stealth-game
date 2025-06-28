using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static ItemUtil;

public class ItemCell : MonoBehaviour
{
    public CellType cellType = CellType.notSelected;
    [SerializeField] private Text itemNameText;
    [SerializeField] private Text itemCountText;
    private ItemList itemList;
    private string itemName;
    private int itemCount;
    private bool isOwned; // true: 所持→預ける, false: 預け→所持
    private UIController UI;
    private AudioController audioController;

    void Start()
    {
        audioController = GameObject.Find("AudioController").GetComponent<AudioController>();
    }

    public void Initialize_item(ItemList item, int count, UIController controller)
    {
        itemList = item;

        itemName = itemList.ToString();
        itemCount = count;
        UI = controller;

        itemNameText.text = GetDisplayName(itemList);
        if (GetItemCategory(item) == ItemCategory.crystal)
        {
            this.gameObject.GetComponent<Button>().interactable = false;
            itemCountText.text = $"x{itemCount}";
        }
        else
        {
            itemCountText.text = "";
        }

        if (item == ItemList.MiniMap)
        {
            this.gameObject.GetComponent<Button>().interactable = false;
        }
    }

    public void Initialize_crystal(string name, int count, UIController controller)
    {
        itemList = StringToItemList(name);

        itemName = itemList.ToString();
        itemCount = count;
        UI = controller;

        itemNameText.text = GetDisplayName(itemList);
        itemCountText.text = $"x{itemCount}";
    }

    public void Initialize_deposit(string name, int count, bool isOwned, UIController controller)
    {
        itemList = StringToItemList(name);

        itemName = itemList.ToString();
        itemCount = count;
        this.isOwned = isOwned;
        UI = controller;

        itemNameText.text = GetDisplayName(itemList);
        itemCountText.text = $"x{itemCount}";
    }
    
    public void Initialize_sell(string name, int count, UIController controller)
    {
        itemList = StringToItemList(name);

        itemName = itemList.ToString();
        itemCount = count;
        UI = controller;

        itemNameText.text = GetDisplayName(itemList);
        itemCountText.text = $"x{itemCount}";
    }

    public void Initialize_buy(string name, int coin, UIController controller)
    {
        itemList = StringToItemList(name);

        itemName = itemList.ToString();
        UI = controller;

        itemNameText.text = GetDisplayName(itemList);
        itemCountText.text = $"{coin}コイン";
    }

    public void OnClick()
    {
        if (this.gameObject.GetComponent<Button>().interactable) audioController.PlayButtonSound();
        if (cellType == CellType.item)
        {
            UI.touchedCell_item(itemList, this.gameObject);
        }
        if (cellType == CellType.crystal)
        {
            UI.selectedCrystal_crystal = itemList;
        }
        if (cellType == CellType.deposit)
            UI.TransferItem_deposit(itemName, isOwned);
        if (cellType == CellType.sell)
        {
            UI.selectedCrystal_sell = itemList;
            int price = GetItemPrice(itemList);
            UI.priceDescriptionText.text = price.ToString() + "コインで売る";
        }
        if (cellType == CellType.buy)
        {
            UI.selectedItem_buy = itemList;
            if (itemList == ItemList.Helmet)
            {
                UI.itemDescriptionText.text = GetItemDescription(itemList);
            }
            else
            {
                UI.itemDescriptionText.text = "エラー：不明なアイテム";
            }
        }
    }
}
