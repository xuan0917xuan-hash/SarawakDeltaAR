
using UnityEngine;
using TMPro;

public class BakoARUIController : MonoBehaviour
{
    public GameObject scannerPanel;
    public GameObject scannerBackground;
    public GameObject explorationUI;
    public GameObject seaStackInfoPanel;
    public GameObject sandstoneCliffInfoPanel;

    public GameObject aboutBakoPanel;
    public GameObject learnMorePanel;
    public GameObject expandAboutButton;

    public TMP_Text missionDescription;

    void Start()
    {
        aboutBakoPanel.SetActive(true);
        learnMorePanel.SetActive(false);
        expandAboutButton.SetActive(false);

        ShowScanning();
    }

    public void ShowExploration()
    {
        scannerPanel.SetActive(false);
        scannerBackground.SetActive(false);
        explorationUI.SetActive(true);

        missionDescription.text =
            "Tap the cliffs and sea stack to discover Bako's geology.";
    }

    public void ShowScanning()
    {
        scannerPanel.SetActive(true);
        scannerBackground.SetActive(true);
        explorationUI.SetActive(false);

        seaStackInfoPanel.SetActive(false);
        sandstoneCliffInfoPanel.SetActive(false);

        missionDescription.text =
            "Scan the image target to reveal the 3D model.";
    }

    public void ToggleAbout()
    {
        bool show = !aboutBakoPanel.activeSelf;

        aboutBakoPanel.SetActive(show);
        expandAboutButton.SetActive(!show);
    }
}
