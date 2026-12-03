using LocalREPOWikiDatabase.Utility;
using LocalREPOWikiDatabase.Views;
using Photon.Voice.Unity;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class InLineItem : MonoBehaviour
{
    public itemsPrefabSetting inLineItem;
    public Transform fullPane;
    public itemScreenFields expandScreen;
    public GameObject listScreen;

    void Start()
    {
        CreateList(DatabaseHelper.GetShopItems());
    }

    
    public void CreateList(List<ShopItemView> items)
    {
        foreach (Transform child in fullPane)
        {
            Destroy(child.gameObject);
        }
        
        foreach (ShopItemView item in items)
        {
            var row = Instantiate(inLineItem, fullPane);
            row.Set(item, OnExpand);
        }

        
    }
    void OnExpand(ShopItemView item)
    {
        ItemSelection.Current = item;
    }

}

