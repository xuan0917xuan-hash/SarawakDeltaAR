
using System.Collections;
using UnityEngine;

public class AutoHideIntro : MonoBehaviour
{
    [Header("Intro Settings")]
    public GameObject introPanel;
    public float displayDuration = 4f;

    void Start()
    {
        StartCoroutine(HideIntroPanel());
    }

    IEnumerator HideIntroPanel()
    {
        // Show intro for 4 seconds
        yield return new WaitForSecondsRealtime(displayDuration);

        // Hide the intro panel
        if (introPanel != null)
        {
            introPanel.SetActive(false);
        }
    }
}
