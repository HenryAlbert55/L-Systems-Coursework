using UnityEngine;

public class Buttons : MonoBehaviour
{
    public LSystemGenorator LGen;

    public void IncreaseAngle()
    {
        LGen.angle = LGen.angle + 0.1f;
        LGen.reGen();
    }

    public void DecreaseAngle()
    {
        LGen.angle = LGen.angle - 0.1f;
        LGen.reGen();
    }

    public void IncreaseLength()
    {
        LGen.length = LGen.length + 0.001f;
        LGen.reGen();
    }

    public void DecreaseLength()
    {
        if (LGen.length > 0)
        {
            LGen.length = LGen.length - 0.001f;
        }
        LGen.reGen();
    }

    public void IncreaseWidth()
    {
        LGen.width = LGen.width + 0.001f;
        LGen.reGen();
    }

    public void DecreaseWidth()
    {
        if (LGen.width > 0)
        {
            LGen.width = LGen.width - 0.001f;
        }
        LGen.reGen();
    }

    public void IncreaseIterations()
    {
        LGen.iterations++;
        LGen.reGen();
    }

    public void DecreaseIterations()
    {
        if (LGen.iterations > 0)
        {
            LGen.iterations--;
        }
        LGen.reGen();
    }

    public void ClearRules()
    {
        LGen.rules.Clear();
        LGen.destroyLines();
    }

    public void RulesF(string input)
    {
        LGen.rules.Add('F', input);
    }

    public void RulesX(string input)
    {
        LGen.rules.Add('X', input);
    }

    public void RulesY(string input)
    {
        LGen.rules.Add('Y', input);
    }
    
    public void SetAxiom(string input)
    {
        LGen.Axiom = input;
    }

    public void Generate()
    {
        LGen.reGen();
    }
}
