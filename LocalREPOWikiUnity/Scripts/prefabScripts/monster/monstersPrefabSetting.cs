using LocalREPOWikiDatabase.Views;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class monstersPrefabSetting : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public TextMeshProUGUI nameText;
    
    public TextMeshProUGUI hpText;
    public TextMeshProUGUI dangerText;
    public Image monsterImage;

    public Button expand;

    public void Set(MonsterView monster, Action<MonsterView> onExpand)
    {
        nameText.text = $"Name: {monster.name}";
        hpText.text = $"HP: {monster.health}";
        dangerText.text = $"Danger: {monster.level}";
        monsterImage.sprite = ImageManager.GetSprite(monster.image);

        expand.onClick.RemoveAllListeners();
        expand.onClick.AddListener(() => onExpand(monster));
    }

    public void OnExpand(MonsterView monster)
    {
        MonsterSelection.Current = monster;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
