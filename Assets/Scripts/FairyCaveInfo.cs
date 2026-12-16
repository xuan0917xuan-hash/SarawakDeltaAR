using UnityEngine;

public class FairyCaveInfo : MonoBehaviour
{
    public GameObject geologicalInfoPanel;

    public void InfoButtonClick()
    {
        if (geologicalInfoPanel != null)
        {
            bool isVisible = geologicalInfoPanel.activeSelf;
            geologicalInfoPanel.SetActive(!isVisible);
        }
    }
}