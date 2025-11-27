using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TextUpdater : MonoBehaviour
{
    public LSystemGenorator LGen;
    public TextMeshProUGUI angle;
    public TextMeshProUGUI length;
    public TextMeshProUGUI width;
    public TextMeshProUGUI iterations;
    public TextMeshProUGUI axiom;
    public TextMeshProUGUI rules;

    private string dicStr = "Rules:\n";
    void Update()
    {
        angle.text = Math.Round(LGen.angle, 1).ToString();
        length.text = Math.Round(LGen.length, 3).ToString();
        width.text = Math.Round(LGen.width, 3).ToString();
        iterations.text = LGen.iterations.ToString();
        axiom.text = "Axiom:  " + LGen.Axiom;

        dicStr = "Rules:\n";
        foreach (KeyValuePair<char, string> keyValues in LGen.rules)
        {
            dicStr += keyValues.Key + " -> " + keyValues.Value + "\n";
        }
        rules.text = dicStr;
    }
}
