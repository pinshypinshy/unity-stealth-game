using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HelmetStatus : MonoBehaviour
{
    public static float chargeLevel;
    public static List<ItemList> sleepingMemories = new List<ItemList> { ItemList.MiniMap, ItemList.Passcode };
    public static int currentIndex;

    void Start()
    {
        chargeLevel = PlayerPrefs.GetFloat("chargeLevel", 0f);
        currentIndex = PlayerPrefs.GetInt("currentIndex", 0);
    }

    public static void ChargeCrystal(ItemList crystal)
    {
        if (sleepingMemories.Count == 0)
        {
            Debug.Log("エラー1：再生できる記憶がありません");
            return;
        }
        switch (crystal)
        {
            case ItemList.GreenCrystal:
                chargeLevel += 20;
                break;
            case ItemList.BlueCrystal:
                chargeLevel += 60;
                break;
            case ItemList.RedCrystal:
                chargeLevel += 200;
                break;
            default:
                Debug.Log("エラー：結晶以外のアイテムはヘルメットに補充できません");
                break;
        }
        SaveData();
    }

    public static ItemList GetMemory()
    {
        if (currentIndex >= sleepingMemories.Count)
        {
            Debug.Log("エラー2：再生できる記憶がありません");
            return ItemList.None;
        }
        if (chargeLevel < 100)
        {
            Debug.Log("エラー：結晶が補充されていません");
            return ItemList.None;
        }

        chargeLevel -= 100;
        ItemList memory = sleepingMemories[currentIndex];
        currentIndex++;
        SaveData();
        return memory;
    }

    static void SaveData()
    {
        PlayerPrefs.SetFloat("chargeLevel", chargeLevel);
        PlayerPrefs.SetInt("currentIndex", currentIndex);
    }
}
