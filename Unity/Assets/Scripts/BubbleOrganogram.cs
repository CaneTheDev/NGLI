using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class BubbleOrganogram : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject bubblePrefab;
    public GameObject linePrefab;
    
    [Header("Layout Settings")]
    public float rootRadius = 0f; // NGLI at center
    public float divisionRadius = 15f; // Divisions orbit
    public float companyRadius = 30f; // Companies orbit further
    public float bubbleSize = 1f;
    public float divisionBubbleSize = 1.5f;
    public float rootBubbleSize = 3f;
    
    [Header("Animation")]
    public float orbitSpeed = 5f;
    public bool enableRotation = true;
    
    private DatabaseManager dbManager;
    private List<CompanyData> allCompanies;
    private Dictionary<int, GameObject> bubbleObjects = new Dictionary<int, GameObject>();
    private List<LineRenderer> connectionLines = new List<LineRenderer>();
    
    void Start()
    {
        dbManager = GetComponent<DatabaseManager>();
        if (dbManager == null)
        {
            dbManager = gameObject.AddComponent<DatabaseManager>();
        }
        
        LoadAndVisualize();
    }
    
    void LoadAndVisualize()
    {
        allCompanies = dbManager.LoadAllCompanies();
        
        if (allCompanies.Count == 0)
        {
            Debug.LogError("No companies loaded!");
            return;
        }
        
        CreateBubbles();
        CreateConnections();
    }
    
    void CreateBubbles()
    {
        // Group by hierarchy level
        var root = allCompanies.FirstOrDefault(c => c.Type == "Root");
        var divisions = allCompanies.Where(c => c.Type == "Division").ToList();
        var companies = allCompanies.Where(c => c.Type == "Company").ToList();
        
        // Create root (NGLI)
        if (root != null)
        {
            CreateBubble(root, Vector3.zero, rootBubbleSize);
        }
        
        // Create divisions in circle around root
        for (int i = 0; i < divisions.Count; i++)
        {
            float angle = (360f / divisions.Count) * i * Mathf.Deg2Rad;
            Vector3 position = new Vector3(
                Mathf.Cos(angle) * divisionRadius,
                0,
                Mathf.Sin(angle) * divisionRadius
            );
            CreateBubble(divisions[i], position, divisionBubbleSize);
        }
        
        // Create companies orbiting their parent divisions
        foreach (var division in divisions)
        {
            var childCompanies = companies.Where(c => c.ParentID == division.ID).ToList();
            
            if (childCompanies.Count == 0) continue;
            
            Vector3 divisionPos = bubbleObjects[division.ID].transform.position;
            
            for (int i = 0; i < childCompanies.Count; i++)
            {
                float angle = (360f / childCompanies.Count) * i * Mathf.Deg2Rad;
                Vector3 offset = new Vector3(
                    Mathf.Cos(angle) * (companyRadius - divisionRadius),
                    0,
                    Mathf.Sin(angle) * (companyRadius - divisionRadius)
                );
                
                CreateBubble(childCompanies[i], divisionPos + offset, bubbleSize);
            }
        }
    }
    
    void CreateBubble(CompanyData company, Vector3 position, float size)
    {
        GameObject bubble = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        bubble.name = company.ShortName;
        bubble.transform.position = position;
        bubble.transform.localScale = Vector3.one * size;
        
        // Set color
        Renderer renderer = bubble.GetComponent<Renderer>();
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = company.GetColor();
        mat.SetFloat("_Metallic", 0.3f);
        mat.SetFloat("_Glossiness", 0.6f);
        renderer.material = mat;
        
        // Add interaction component
        BubbleInteraction interaction = bubble.AddComponent<BubbleInteraction>();
        interaction.companyData = company;
        
        bubbleObjects[company.ID] = bubble;
    }
    
    void CreateConnections()
    {
        foreach (var company in allCompanies)
        {
            if (company.ParentID == 0 || !bubbleObjects.ContainsKey(company.ParentID))
                continue;
            
            GameObject childBubble = bubbleObjects[company.ID];
            GameObject parentBubble = bubbleObjects[company.ParentID];
            
            GameObject lineObj = new GameObject($"Line_{company.ShortName}");
            LineRenderer line = lineObj.AddComponent<LineRenderer>();
            
            line.startWidth = 0.1f;
            line.endWidth = 0.1f;
            line.material = new Material(Shader.Find("Sprites/Default"));
            line.startColor = new Color(1, 1, 1, 0.3f);
            line.endColor = new Color(1, 1, 1, 0.3f);
            
            line.positionCount = 2;
            line.SetPosition(0, parentBubble.transform.position);
            line.SetPosition(1, childBubble.transform.position);
            
            connectionLines.Add(line);
        }
    }
    
    void Update()
    {
        if (!enableRotation) return;
        
        // Slow rotation of entire system
        transform.Rotate(Vector3.up, orbitSpeed * Time.deltaTime);
    }
}
