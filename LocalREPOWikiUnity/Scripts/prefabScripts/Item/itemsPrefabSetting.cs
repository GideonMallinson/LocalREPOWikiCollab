using LocalREPOWikiDatabase.Views;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class itemsPrefabSetting : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI typeText;
    public TextMeshProUGUI costText;
    public TextMeshProUGUI effectText;
    public Image itemImage;

    public Button expand;

    public void Set(ShopItemView item, Action<ShopItemView> onExpand)
    {
        var v = item;
        nameText.text = $"Name: {v.name}";
        typeText.text = $"Type: {v.type}";
        costText.text = $"Cost: {v.min_cost} - {v.max_cost}";
        effectText.text = $"Effect: {v.effect}";
        itemImage.sprite = ImageManager.GetSprite(v.image);

        expand.onClick.RemoveAllListeners();
        expand.onClick.AddListener(() => onExpand(v));
    }

    public void OnExpand(ShopItemView item)
    {
        ItemSelection.Current = item;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
