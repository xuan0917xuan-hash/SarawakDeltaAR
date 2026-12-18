
using UnityEngine;

public class InfoButtonController : MonoBehaviour
{
    public GameObject infoPanel;
    public GameObject infographicPanel;

    public void ToggleInfo()
    {
        bool show = !infoPanel.activeSelf;

        infoPanel.SetActive(show);

        if (show)
        {
            infographicPanel.SetActive(false);
        }
    }

    public void ToggleInfographic()
    {
        bool show = !infographicPanel.activeSelf;

        infographicPanel.SetActive(show);

        if (show)
        {
            infoPanel.SetActive(false);
        }
    }

    public void CloseInfo()
    {
        infoPanel.SetActive(false);
    }

    public void CloseInfographic()
    {
        infographicPanel.SetActive(false);
    }
}
