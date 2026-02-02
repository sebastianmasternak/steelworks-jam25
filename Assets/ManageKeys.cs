using UnityEngine;
using System;
using TMPro;

public class ManageKeys : MonoBehaviour
{
    public CoffinKeyCheck[] coffinKeyChecks = new CoffinKeyCheck[9];
    public int keysFound = 0;
    public TextMeshProUGUI textM;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var random = new System.Random();
        int firstKeyIndex = random.Next(0, coffinKeyChecks.Length);
        int secondKeyIndex = random.Next(0, coffinKeyChecks.Length); 
        while (secondKeyIndex == firstKeyIndex)
        {
            secondKeyIndex = random.Next(0, coffinKeyChecks.Length);
        }
        coffinKeyChecks[firstKeyIndex].hasKey = true;
        coffinKeyChecks[secondKeyIndex].hasKey = true;
    }

    // Update is called once per frame
    void Update()
    {
        textM.text = "Znalezione klucze: " + keysFound.ToString() + "/2";
    }
}
