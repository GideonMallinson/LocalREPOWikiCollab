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
        damage.text = $"Damage: ";
        foreach (MonsterDamageView damageEntry in m.damages)
        {
            damage.text += $"{damageEntry.type}:{damageEntry.amount} ";
        }
        ability.text = $"{m.ability}";
        behavior.text = $"{m.behavior}";
        detection.text = $"Detection --\n";
        foreach (string entry in m.detection_types)
        {
            detection.text += $"{entry} \n";
        }
        tips.text = $"";
        foreach (string entry in m.tips)
        {
            tips.text += $"{entry} \n";
        }
        var sprite = ImageManager.GetSprite(m.image);
        if (sprite != null) monsterImage.sprite = sprite;
    }

    
}
