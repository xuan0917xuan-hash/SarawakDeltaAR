
using UnityEngine;

public class SandstoneCliffPanelController : MonoBehaviour
{
    public GameObject infoPanel;

    public void ClosePanel()
    {
        infoPanel.SetActive(false);
    }
}
