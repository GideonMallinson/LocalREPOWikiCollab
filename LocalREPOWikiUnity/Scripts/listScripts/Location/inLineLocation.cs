using LocalREPOWikiDatabase.Utility;
using LocalREPOWikiDatabase.Views;
using Photon.Voice.Unity;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class InLineLocation : MonoBehaviour
{
    public locationsPrefabSetting inLineLocation;
    public Transform fullPane;
    public GameObject listScreen;

    void Start()
    {
        CreateList(DatabaseHelper.GetLocations());
    }

    
    public void CreateList(List<LocationView> locations)
    {
        foreach (Transform child in fullPane)
        {
            Destroy(child.gameObject);
        }
        
        foreach (LocationView location in locations)
        {
            var row = Instantiate(inLineLocation, fullPane);
            row.Set(location);
        }

        
    }
    

}

