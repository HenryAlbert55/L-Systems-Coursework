using UnityEngine;
using UnityEngine.UIElements;

public class Dropdown : MonoBehaviour
{
    public LSystemGenorator LGen;
    public void DropdownPresets(int i)
    {
        switch(i)
        {
            case 0: break;
            case 1:
                LGen.rules.Clear();
                LGen.rules.Add('F', "F[+F]F[-F]F");
                LGen.setInputs("F", 0.009f, 0.005f, 25.7f, 5, 0f);
                LGen.reGen();
                break;

            case 2:
                LGen.rules.Clear();
                LGen.rules.Add('F', "F[+F]F[-F][F]");
                LGen.setInputs("F", 0.035f, 0.005f, 20.0f, 5, 0f);
                LGen.reGen();
                break;

            case 3:
                LGen.rules.Clear();
                LGen.rules.Add('F', "FF-[-F+F+F]+[+F-F-F]");
                LGen.setInputs("F", 0.039f, 0.005f, 22.5f, 4, 0f);
                LGen.reGen();
                break;

            case 4:
                LGen.rules.Clear();
                LGen.rules.Add('F', "FF");
                LGen.rules.Add('X', "F[+X]F[-X]+X");
                LGen.setInputs("X", 0.008f, 0.005f, 20.0f, 7, 0f);
                LGen.reGen();
                break;

            case 5:
                LGen.rules.Clear();
                LGen.rules.Add('F', "FF");
                LGen.rules.Add('X', "F[+X][-X]FX");
                LGen.setInputs("X", 0.008f, 0.005f, 25.7f, 7, 0f);
                LGen.reGen();
                break;

            case 6:
                LGen.rules.Clear();
                LGen.rules.Add('F', "FF");
                LGen.rules.Add('X', "F-[[X]+X]+F[+FX]-X");
                LGen.setInputs("X", 0.027f, 0.005f, 22.5f, 5, 0f);
                LGen.reGen();
                break;

            case 7:
                LGen.rules.Clear();
                LGen.rules.Add('Y', "YFX[+Y][-Y]");
                LGen.rules.Add('X', "X[-FFF][+FFF]FX");
                LGen.setInputs("Y", 0.019f, 0.005f, 25.7f, 6, 0f);
                LGen.reGen();
                break;

            case 8:
                LGen.rules.Clear();
                LGen.rules.Add('X', "X+YF+");
                LGen.rules.Add('Y', "-FX-Y");
                LGen.setInputs("FX", 0.03f, 0.005f, 90.0f, 10, 1f);
                LGen.reGen();
                break;
        }
    }
}
