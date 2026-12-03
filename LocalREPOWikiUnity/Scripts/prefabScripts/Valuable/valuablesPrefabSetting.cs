using LocalREPOWikiDatabase.Views;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class valuablesPrefabSetting : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public TextMeshProUGUI nameText;
    
    public TextMeshProUGUI sizeText;
    public TextMeshProUGUI valueText;
    public Image valuableImage;

    public Button expand;

    public void Set(ValuableView valuable, Action<ValuableView> onExpand)
    {
        var v = valuable;
        nameText.text = $"Name: {v.name}";
        sizeText.text = $"Size: {v.size}";
        valueText.text = $"Value: {v.min_value} - {v.max_value}";
        valuableImage.sprite = ImageManager.GetSprite(v.image);

        expand.onClick.RemoveAllListeners();
        expand.onClick.AddListener(() => onExpand(v));
    }

    public void OnExpand(ValuableView valuable)
    {
        ValuableSelection.Current = valuable;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
