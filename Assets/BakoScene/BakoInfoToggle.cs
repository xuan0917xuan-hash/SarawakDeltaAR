using UnityEngine;

public class BakoInfoToggle : MonoBehaviour
{
    public GameObject aboutPanel;

    public void ToggleInfo()
    {
        aboutPanel.SetActive(!aboutPanel.activeSelf);
    }
}