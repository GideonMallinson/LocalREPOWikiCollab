using LocalREPOWikiDatabase.Views;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class monsterScreenFields : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI hpText;
    public TextMeshProUGUI dangerText;
    public TextMeshProUGUI strength;
    public TextMeshProUGUI mass;
    public TextMeshProUGUI orb;
    public TextMeshProUGUI crouch;
    public TextMeshProUGUI damage;
    public TextMeshProUGUI ability;
    public TextMeshProUGUI behavior;
    public TextMeshProUGUI detection;
    public TextMeshProUGUI tips;
    public Image monsterImage;
    MonsterView shown;

    void OnEnable() { Refresh(); }
    void LateUpdate()
    {
        if (shown != MonsterSelection.Current)
        {
            Refresh();
        }
    }
    void Refresh()
    {
        var m = MonsterSelection.Current;
        if (m == null) return;
        shown = m;

        nameText.text = $"Name: {m.name}";
        hpText.text = $"HP: {m.health}";
        dangerText.text = $"Danger Level: {m.level}";
        strength.text = $"Strength: {m.strength_breakpoint}";
        mass.text = $"Mass: {m.mass}";
        orb.text = $"Orb Value: {m.min_orb_value} - {m.max_orb_value}";
        crouch.text = $"Crouch: {m.crouched_attack}";
        damage.text = $"Damage: {m.damages}";
        ability.text = $"{m.ability}";
        behavior.text = $"{m.behavior}";
        detection.text = $"{m.detection_types}";
        tips.text = $"{m.tips}";

        var sprite = ImageManager.GetSprite(m.image);
        if (sprite != null) monsterImage.sprite = sprite;
    }

    
}
