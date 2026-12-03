using LocalREPOWikiDatabase.Views;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class itemScreenFields : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public TextMeshProUGUI nameTxt;
    public TextMeshProUGUI typeTxt;
    public TextMeshProUGUI minCostTxt;
    public TextMeshProUGUI maxCostTxt;
    public TextMeshProUGUI maxInShopTxt;
    public TextMeshProUGUI descriptionTxt;
    public TextMeshProUGUI effectTxt;
    public TextMeshProUGUI line1Txt;
    public TextMeshProUGUI line2Txt;
    public TextMeshProUGUI line3Txt;

    public Image itemImage;
    ShopItemView shown;

    void OnEnable() { Refresh(); }
    void LateUpdate()
    {
        if (shown != ItemSelection.Current)
        {
            Refresh();
        }
    }
    void Refresh()
    {
        var m = ItemSelection.Current;
        if (m == null) return;
        shown = m;

        nameTxt.text = $"Name: {m.name}";
        typeTxt.text = $"Type: {m.type}";
        minCostTxt.text = $"Min Cost: {m.min_cost}";
        maxCostTxt.text = $"Max Cost: {m.max_cost}";
        maxInShopTxt.text = $"Max in Shop: {m.max_in_shop}";
        effectTxt.text = $"{m.description}";
        descriptionTxt.text = $"Effect: {m.effect}";
        line1Txt.text = $"N/A";
        line2Txt.text = $"N/A";
        line3Txt.text = $"N/A";

        if (m.type == "Melee Weapon" || m.type == "Ranged Weapon")
        {
            WeaponView n = (WeaponView)m;
            
            line1Txt.text = $"Durability: {n.durability}";
            if (n.durability == -1) line1Txt.text = $"Durability: Unknown";
            line2Txt.text = $"Player Damage: {n.player_damage}";
            if (n.player_damage == -1) line2Txt.text = $"Player Damage: Unknown";
            line3Txt.text = $"Monster Damage: {n.monster_damage}";
            if (n.monster_damage == -1) line3Txt.text = $"Monster Damage: Unknown";
        }
        if (m.type == "Explosive")
        {
            ExplosiveView n = (ExplosiveView)m;
            line1Txt.text = $"Range: {n.range}";
            line2Txt.text = $"Player Damage: {n.player_damage}";
            line3Txt.text = $"Monster Damage: {n.monster_damages.min_damage} - {n.monster_damages.max_damage}";
        }
        if (m.type == "Drone")
        {
            DroneView n = (DroneView)m;
            line1Txt.text = $"Durability: {n.durability}";
        }
        var sprite = ImageManager.GetSprite(m.image);
        if (sprite != null) itemImage.sprite = sprite;
    }

    
}
