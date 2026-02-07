using UnityEngine;

public class BubbleInteraction : MonoBehaviour
{
    public CompanyData companyData;
    private Material originalMaterial;
    private Material highlightMaterial;
    private Renderer bubbleRenderer;
    
    void Start()
    {
        bubbleRenderer = GetComponent<Renderer>();
        originalMaterial = bubbleRenderer.material;
        
        // Create highlight material
        highlightMaterial = new Material(originalMaterial);
        highlightMaterial.color = Color.Lerp(originalMaterial.color, Color.white, 0.5f);
        highlightMaterial.SetFloat("_Metallic", 0.7f);
        highlightMaterial.SetFloat("_Glossiness", 0.9f);
    }
    
    void OnMouseEnter()
    {
        bubbleRenderer.material = highlightMaterial;
        transform.localScale *= 1.2f;
    }
    
    void OnMouseExit()
    {
        bubbleRenderer.material = originalMaterial;
        transform.localScale /= 1.2f;
    }
    
    void OnMouseDown()
    {
        UIManager uiManager = FindObjectOfType<UIManager>();
        if (uiManager != null)
        {
            uiManager.ShowCompanyInfo(companyData);
        }
    }
}
