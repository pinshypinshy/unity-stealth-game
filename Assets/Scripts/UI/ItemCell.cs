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
    private string itemName;
    private int itemCount;
    private bool isOwned; // true: 所持→預ける, false: 預け→所持
    private UIController UI;

    public void Initialize_deposit(string name, int count, bool isOwned, UIController controller)
    {
        itemName = name;
        itemCount = count;
        this.isOwned = isOwned;
        UI = controller;

        itemNameText.text = itemName;
        itemCountText.text = $"x{itemCount}";
    }
    
    public void Initialize_sell(string name, int count, UIController controller)
    {
        itemName = name;
        itemCount = count;
        UI = controller;

        itemNameText.text = itemName;
        itemCountText.text = $"x{itemCount}";
    }

    public void Initialize_buy(string name, int coin, UIController controller)
    {
        itemName = name;
        UI = controller;

        itemNameText.text = itemName;
        itemCountText.text = $"{coin}コイン";
    }

    public void OnClick()
    {
        if (cellType == CellType.deposit)
            UI.TransferItem_deposit(itemName, isOwned);
        if (cellType == CellType.sell)
        {
            UI.selectedCrystal = itemName;
            ItemList itemList = StringToItemList(itemName);
            int price = GetItemPrice(itemList);
            UI.priceDescriptionText.text = price.ToString() + "コインで売る";
        }
        if (cellType == CellType.buy)
        {
            UI.selectedItem = itemName;
        }
    }
}
