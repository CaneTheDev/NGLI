using System;
using UnityEngine;

[Serializable]
public class CompanyData
{
    public int ID;
    public string Name;
    public string ShortName;
    public string Type; // Root, Division, Company
    public string Category; // Core, Service, Financial, Support
    public int ParentID;
    public string Description;
    public string ColorHex;
    
    public Color GetColor()
    {
        if (ColorUtility.TryParseHtmlString(ColorHex, out Color color))
            return color;
        return Color.white;
    }
    
    public int GetHierarchyLevel()
    {
        if (Type == "Root") return 0;
        if (Type == "Division") return 1;
        if (Type == "Company") return 2;
        return 0;
    }
}
