using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject infoPanel;
    public TextMeshProUGUI companyNameText;
    public TextMeshProUGUI companyTypeText;
    public TextMeshProUGUI descriptionText;
    public Button closeButton;
    
    void Start()
    {
        if (infoPanel != null)
            infoPanel.SetActive(false);
        
        if (closeButton != null)
            closeButton.onClick.AddListener(HideCompanyInfo);
    }
    
    public void ShowCompanyInfo(CompanyData company)
    {
        if (infoPanel == null) return;
        
        infoPanel.SetActive(true);
        
        if (companyNameText != null)
            companyNameText.text = company.Name;
        
        if (companyTypeText != null)
            companyTypeText.text = $"{company.Type} | {company.Category}";
        
        if (descriptionText != null)
            descriptionText.text = company.Description;
    }
    
    public void HideCompanyInfo()
    {
        if (infoPanel != null)
            infoPanel.SetActive(false);
    }
    
    void Update()
    {
        // Close panel with ESC key
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            HideCompanyInfo();
        }
    }
}
