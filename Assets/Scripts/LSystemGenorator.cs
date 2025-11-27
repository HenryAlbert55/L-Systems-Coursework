using System.Collections;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Net;
using Unity.Mathematics;
using UnityEditor.XR;
using UnityEngine;

public class TransInfo
{
    public Vector3 Pos;
    public Quaternion Rot;
}
public class LSystemGenorator : MonoBehaviour
{
    //Line to instatiate
    public LineRenderer LinePrefab;

    //Internal variables for calculations
    private string CurStr;
    private Stack<TransInfo> TransStack = new Stack<TransInfo>();
    private int count = 0;
    private float height = 0f;

    //Dictionary of rules
    public Dictionary<char, string> rules = new Dictionary<char, string>();

    //Inputs the user can change
    public string Axiom = "F";
    public float length = 0.009f;
    public float width = 0.005f;
    public float angle = 20.0f;
    public int iterations = 7;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        //A
        if(Input.GetKeyDown(KeyCode.Alpha1))
        {
            rules.Clear();
            rules.Add('F', "F[+F]F[-F]F");
            setInputs("F", 0.009f, 0.005f, 25.7f, 5, 0f);
            reGen();
        }

        //B
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            rules.Clear();
            rules.Add('F', "F[+F]F[-F][F]");
            setInputs("F", 0.035f, 0.005f, 20.0f, 5, 0f);
            reGen();
        }

        //C
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            rules.Clear();
            rules.Add('F', "FF-[-F+F+F]+[+F-F-F]");
            setInputs("F", 0.039f, 0.005f, 22.5f, 4, 0f);
            reGen();
        }

        //D
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            rules.Clear();
            rules.Add('F', "FF");
            rules.Add('X', "F[+X]F[-X]+X");
            setInputs("X", 0.008f, 0.005f, 20.0f, 7, 0f);
            reGen();
        }

        //E
        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            rules.Clear();
            rules.Add('F', "FF");
            rules.Add('X', "F[+X][-X]FX");
            setInputs("X", 0.008f, 0.005f, 25.7f, 7, 0f);
            reGen();
        }

        //F
        if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            rules.Clear();
            rules.Add('F', "FF");
            rules.Add('X', "F-[[X]+X]+F[+FX]-X");
            setInputs("X", 0.027f, 0.005f, 22.5f, 5, 0f);
            reGen();
        }

        //G
        if (Input.GetKeyDown(KeyCode.Alpha7))
        {
            rules.Clear();
            rules.Add('Y', "YFX[+Y][-Y]");
            rules.Add('X', "X[-FFF][+FFF]FX");
            setInputs("Y", 0.019f, 0.005f, 25.7f, 6, 0f);
            reGen();
        }

        //H
        if (Input.GetKeyDown(KeyCode.Alpha8))
        {
            rules.Clear();
            rules.Add('X', "X+YF+");
            rules.Add('Y', "-FX-Y");
            setInputs("FX", 0.03f, 0.005f, 90.0f, 10, 1f);
            reGen();
        }

        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            iterations++;
            reGen();
        }

        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            if (iterations > 0)
            {
                iterations--;
            }
            reGen();
        }

        if (Input.GetKey(KeyCode.LeftArrow))
        {
            angle = angle - 0.1f;
            reGen();
        }

        if (Input.GetKey(KeyCode.RightArrow))
        {
            angle = angle + 0.1f;
            reGen();
        }

        if (Input.GetKey(KeyCode.W))
        {
            length = length + 0.001f;
            reGen();
        }

        if (Input.GetKey(KeyCode.S))
        {
            if (length > 0)
            {
                length = length - 0.001f;
            }
            reGen();
        }

        if (Input.GetKey(KeyCode.D))
        {
            width = width + 0.001f;
            reGen();
        }

        if (Input.GetKey(KeyCode.A))
        {
            if (width > 0)
            {
                width = width - 0.001f;
            }
            reGen();
        }
    }

    //sets the inputs for the system
    public void setInputs(string A, float l, float w, float a, int i, float h)
    {
        Axiom = A;
        length = l;
        width = w;
        angle = a;
        iterations = i;
        height = h;
    }

    //regenerates the systems when altared
    public void reGen()
    {
        CurStr = Axiom;
        count = 0;
        destroyLines();
        GenLSys();
    }

    //destroyes the old line instances to ready for regeneration
    public void destroyLines()
    {
        foreach (GameObject l in GameObject.FindGameObjectsWithTag("Line"))
        {
            Destroy(l);
        }
        transform.position = new Vector3(0, height, 1.95f);
        transform.rotation = quaternion.identity;
    }

    //calls rewriting and drawing
    public void GenLSys()
    {
        char[] StrChars = CurStr.ToCharArray(); ;
        while (count < iterations)
        {
            StrChars = Generate();
        }
        DrawLSys(StrChars);
    }

    //rewriting system for applying rules
    char[] Generate()
    {
        string NewStr = "";
        char[] StrChars = CurStr.ToCharArray();

        for(int i = 0; i < StrChars.Length; i++)
        {
            char CurChar = StrChars[i];

            if (rules.ContainsKey(CurChar))
            {
                NewStr += rules[CurChar];
            }
            else
            {
                NewStr += CurChar.ToString();
            }
        }
        CurStr = NewStr;
        StrChars = CurStr.ToCharArray();
        count++;
        return StrChars;        
    }

    //renders the system based on the rewritten string
    void DrawLSys(char[] StrChars)
    {
        LinePrefab.startWidth = width;
        for (int i = 0; i < StrChars.Length; i++)
        {
            char CurChar = StrChars[i];

            if (CurChar == 'F')
            {
                Vector3 InitPos = transform.position;
                transform.Translate(Vector3.up * length);

                LineRenderer line = Instantiate(LinePrefab);
                line.tag = "Line";
                line.positionCount = 2;
                line.SetPosition(0, InitPos);
                line.SetPosition(1, transform.position);
            }
            else if (CurChar == '+')
            {
                transform.Rotate(Vector3.forward * angle);
            }
            else if (CurChar == '-')
            {
                transform.Rotate(Vector3.back * angle);
            }
            else if (CurChar == '[')
            {
                TransInfo ti = new TransInfo();
                ti.Pos = transform.position;
                ti.Rot = transform.rotation;
                TransStack.Push(ti);
            }
            else if (CurChar == ']')
            {
                TransInfo ti = TransStack.Pop();
                transform.position = ti.Pos;
                transform.rotation = ti.Rot;
            }
        }
    }
}
