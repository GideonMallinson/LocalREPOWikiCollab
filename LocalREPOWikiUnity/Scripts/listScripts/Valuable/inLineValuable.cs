using LocalREPOWikiDatabase.Utility;
using LocalREPOWikiDatabase.Views;
using Photon.Voice.Unity;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class InLineValuable : MonoBehaviour
{
    public valuablesPrefabSetting inLineValuable;
    public Transform fullPane;
    public valuableScreenFields expandScreen;
    public GameObject listScreen;

    void Start()
    {
        CreateList(DatabaseHelper.GetValuables());
    }

    
    public void CreateList(List<ValuableView> valuables)
    {
        foreach (Transform child in fullPane)
        {
            Destroy(child.gameObject);
        }
        
        foreach (ValuableView valuable in valuables)
        {
            var row = Instantiate(inLineValuable, fullPane);
            row.Set(valuable, OnExpand);
        }

        
    }
    void OnExpand(ValuableView valuable)
    {
        ValuableSelection.Current = valuable;
    }

}

