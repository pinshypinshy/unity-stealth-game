using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ItemCell : MonoBehaviour
{
    [SerializeField] private TMP_Text itemNameText;
    [SerializeField] private TMP_Text itemCountText;
    private string itemName;
    private int itemCount;
    private bool isOwned; // true: 所持→預ける, false: 預け→所持
    private UIController UI;

    public void Initialize(string name, int count, bool isOwned, UIController controller)
    {
        itemName = name;
        itemCount = count;
        this.isOwned = isOwned;
        UI = controller;

        itemNameText.text = itemName;
        itemCountText.text = $"x{itemCount}";
    }

    public void OnClick()
    {
        UI.TransferItem(itemName, isOwned);
    }
}
