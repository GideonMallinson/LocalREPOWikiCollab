using LocalREPOWikiDatabase.Utility;
using LocalREPOWikiDatabase.Views;
using Photon.Voice.Unity;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class InLineMonsterV1 : MonoBehaviour
{
    public monstersPrefabSetting inLineMonster;
    public Transform fullPane;
    public monsterScreenFields expandScreen;
    public GameObject listScreen;

    void Start()
    {
        CreateList(DatabaseHelper.GetMonsters());
    }

    
    public void CreateList(List<MonsterView> monsters)
    {
        foreach (Transform child in fullPane)
        {
            Destroy(child.gameObject);
        }
        
        foreach (MonsterView monster in monsters)
        {
            var row = Instantiate(inLineMonster, fullPane);
            row.Set(monster, OnExpand);
        }

        
    }
    void OnExpand(MonsterView monster)
    {
        MonsterSelection.Current = monster;
    }

}

