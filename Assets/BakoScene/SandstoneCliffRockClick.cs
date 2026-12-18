using UnityEngine;

public class SandstoneCliffRockClick : MonoBehaviour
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