using UnityEngine;
using UnityEngine.SceneManagement;

public class GeoparkNavigationManager : MonoBehaviour
{
    [Header("Main Panels")]
    public GameObject geoparkMapPanel;
    public GameObject geositeSelectionPanel;

    [Header("Geosite Selection Screens")]
    public GameObject[] selectionScreens;

    private int currentGeosite = 0;

    void Start()
    {
        ShowMap();
    }

    public void ShowMap()
    {
        geoparkMapPanel.SetActive(true);
        geositeSelectionPanel.SetActive(false);
    }

    public void OpenGeosite(int index)
    {
        if (index < 0 || index >= selectionScreens.Length)
            return;

        currentGeosite = index;

        geoparkMapPanel.SetActive(false);
        geositeSelectionPanel.SetActive(true);

        UpdateSelectionScreen();
    }

    void UpdateSelectionScreen()
    {
        for (int i = 0; i < selectionScreens.Length; i++)
        {
            selectionScreens[i].SetActive(i == currentGeosite);
        }
    }

    public void NextGeosite()
    {
        currentGeosite++;

        if (currentGeosite >= selectionScreens.Length)
            currentGeosite = 0;

        UpdateSelectionScreen();
    }

    public void PreviousGeosite()
    {
        currentGeosite--;

        if (currentGeosite < 0)
            currentGeosite = selectionScreens.Length - 1;

        UpdateSelectionScreen();
    }

    public void ConfirmGeosite()
    {
        switch (currentGeosite)
        {
            case 0:
                SceneManager.LoadScene("GeologicalScene1");
                break;

            case 1:
                SceneManager.LoadScene("GeologicalScene2");
                break;

            case 2:
                SceneManager.LoadScene("FifthGeositeScene");
                break;

            case 3:
                SceneManager.LoadScene("BiologicalScene");
                break;

            case 4:
                SceneManager.LoadScene("CulturalScene");
                break;
        }
    }
}