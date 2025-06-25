using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static ItemUtil;

public class ItemCategoryCell : MonoBehaviour
{
    [SerializeField] private Text itemCategoryText;
    private string categoryName;
    private UIController UI;

    public void Initialize(string name, UIController controller)
    {
        categoryName = name;
        UI = controller;

        itemCategoryText.text = categoryName;
    }
}
