using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ItemList
{
    GreenCrystal,
    BlueCrystal,
    RedCrystal,
    other
}

public static class ItemUtil
{
    public static string GetDisplayName(ItemList item)
    {
        switch (item)
        {
            case ItemList.GreenCrystal: return "緑の結晶";
            case ItemList.BlueCrystal: return "青の結晶";
            case ItemList.RedCrystal: return "赤の結晶";
            default: return "不明";
        }
    }

    public static ItemList StringToItemList(string item)
    {
        switch (item)
        {
            case "GreenCrystal": return ItemList.GreenCrystal;
            case "BlueCrystal": return ItemList.BlueCrystal;
            case "RedCrystal": return ItemList.RedCrystal;
            default: return ItemList.other;
        }
    }

    public static int GetItemPrice(ItemList item)
    {
        switch (item)
        {
            case ItemList.GreenCrystal: return 100;
            case ItemList.BlueCrystal: return 300;
            case ItemList.RedCrystal: return 1000;
            default: return 0;
        }
    }
}
