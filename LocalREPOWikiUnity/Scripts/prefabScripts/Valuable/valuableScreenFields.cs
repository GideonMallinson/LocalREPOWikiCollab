using LocalREPOWikiDatabase.Views;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class valuableScreenFields : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public TextMeshProUGUI nameTxt;
    public TextMeshProUGUI valueTxt;
    public TextMeshProUGUI sizeTxt;
    public TextMeshProUGUI strTxt;
    public TextMeshProUGUI massTxt;
    public TextMeshProUGUI durabilityTxt;
    public TextMeshProUGUI damageTxt;
    public TextMeshProUGUI locationTxt;
    public TextMeshProUGUI effectTxt;
    public TextMeshProUGUI trapTxt;
    public TextMeshProUGUI descriptionTxt;
    public Image valuableImage;
    ValuableView shown;

    void OnEnable() { Refresh(); }
    void LateUpdate()
    {
        if (shown != ValuableSelection.Current)
        {
            Refresh();
        }
    }
    void Refresh()
    {
        var m = ValuableSelection.Current;
        if (m == null) return;
        shown = m;

        nameTxt.text = $"{m.name}";
        valueTxt.text = $"Value: {m.min_value} - {m.max_value}";
        sizeTxt.text = $"Size: {m.size}";
        strTxt.text = $"Strength: {m.strength_breakpoint}";
        massTxt.text = $"Mass: {m.mass}";
        durabilityTxt.text = $"Durability: {m.durability_type}";
        damageTxt.text = $"Damage: {m.impact_damage}";
        locationTxt.text = $"Location: {m.location}";
        effectTxt.text = $"Effect: {m.effect}";
        trapTxt.text = $"Trap: {m.trap_description}";
        descriptionTxt.text = $"Description: {m.description }";

        var sprite = ImageManager.GetSprite(m.image);
        if (sprite != null) valuableImage.sprite = sprite;
    }

    
}
