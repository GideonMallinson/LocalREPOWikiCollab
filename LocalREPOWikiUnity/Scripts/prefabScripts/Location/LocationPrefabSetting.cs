using LocalREPOWikiDatabase.Views;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class locationsPrefabSetting : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public TextMeshProUGUI nameText;
    
    public TextMeshProUGUI descriptionText;
    public Image locationImage;

    public void Set(LocationView location)
    {
        var v = location;
        nameText.text = $"Name: {v.name}";
        descriptionText.text = $"Encountering Type: {v.encountering_type}";
        locationImage.sprite = ImageManager.GetSprite(v.image);
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
