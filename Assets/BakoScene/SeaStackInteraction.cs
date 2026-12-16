using UnityEngine;

public class SeaStackInteraction : MonoBehaviour
{
    public GameObject infoPanel;

    public void OpenPanel()
    {
        infoPanel.SetActive(true);
    }

    public void ClosePanel()
    {
        infoPanel.SetActive(false);
    }
}