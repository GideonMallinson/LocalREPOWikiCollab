using TMPro;
using UnityEngine;
using UnityEngine.UI;
using LocalREPOWikiDatabase.Utility;
using System.Collections.Generic;
using LocalREPOWikiDatabase.Views;

public class ExampleScript : MonoBehaviour
{

    public TextMeshProUGUI name_field;
    public TextMeshProUGUI orb_value_field;
    public Image image;
    public TextMeshProUGUI all_monsters_field;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        List<MonsterView> monsters = DatabaseHelper.GetMonsters();

        MonsterView first = monsters[0];

        name_field.text = "Name: " + first.name;
        orb_value_field.text = $"Orb Value: {first.min_orb_value} - {first.max_orb_value}";

        image.sprite = ImageManager.GetSprite(first.image);

        foreach (MonsterView monster in monsters)
            all_monsters_field.text += $"\n{monster.name} | Level {monster.level}";
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
