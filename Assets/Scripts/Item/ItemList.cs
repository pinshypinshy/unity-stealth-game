using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ItemList
{
    None,
    GreenCrystal,
    BlueCrystal,
    RedCrystal,
    Helmet,
    MiniMap,
    Passcode,
    other
}

public enum ItemCategory
{
    crystal,
    tool,
    memory,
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
            case ItemList.Helmet: return "ヘルメッド";
            case ItemList.MiniMap: return "ミニマップ";
            case ItemList.Passcode: return "暗証番号";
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
            case "Helmet": return ItemList.Helmet;
            case "MiniMap": return ItemList.MiniMap;
            case "Passcode": return ItemList.Passcode;
            default: return ItemList.other;
        }
    }

    public static ItemCategory GetItemCategory(ItemList item)
    {
        switch (item)
        {
            case ItemList.GreenCrystal: return ItemCategory.crystal;
            case ItemList.BlueCrystal: return ItemCategory.crystal;
            case ItemList.RedCrystal: return ItemCategory.crystal;
            case ItemList.Helmet: return ItemCategory.tool;
            case ItemList.MiniMap: return ItemCategory.memory;
            case ItemList.Passcode: return ItemCategory.memory;
            default: return ItemCategory.other;
        }
    }

    public static string GetDisplayCategoryName(ItemCategory category)
    {
        switch (category)
        {
            case ItemCategory.crystal: return "結晶";
            case ItemCategory.tool: return "装備";
            case ItemCategory.memory: return "記憶";
            default: return "不明";
        }
    }

    public static int GetItemPrice(ItemList item)
    {
        switch (item)
        {
            case ItemList.GreenCrystal: return 100;
            case ItemList.BlueCrystal: return 300;
            case ItemList.RedCrystal: return 1000;
            case ItemList.Helmet: return 400;
            default: return 0;
        }
    }

    public static string GetItemDescription(ItemList item)
    {
        switch (item)
        {
            case ItemList.GreenCrystal: return "";
            case ItemList.BlueCrystal: return "";
            case ItemList.RedCrystal: return "";
            case ItemList.Helmet: return "結晶を供給することで記憶を再生できます";
            case ItemList.MiniMap: return "";
            case ItemList.Passcode: return "";
            default: return "不明";
        }
    }
}
