using UnityEngine;

public class FairyCaveLearnMore : MonoBehaviour
{
    public GameObject geologicalInfoPanel;
    public GameObject detailedInfoPanel;

    void Start()
    {
        if (detailedInfoPanel != null)
        {
            detailedInfoPanel.SetActive(false);
        }
    }

    public void OpenDetailedInfo()
    {
        if (geologicalInfoPanel != null)
            geologicalInfoPanel.SetActive(false);

        if (detailedInfoPanel != null)
            detailedInfoPanel.SetActive(true);
    }

    public void CloseDetailedInfo()
    {
        if (detailedInfoPanel != null)
            detailedInfoPanel.SetActive(false);

        if (geologicalInfoPanel != null)
            geologicalInfoPanel.SetActive(true);
    }
}