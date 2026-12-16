
using UnityEngine;

public class CliffErosionSwitcher : MonoBehaviour
{
    public GameObject cliffBefore;
    public GameObject cliffAfter;

    public void ShowBefore()
    {
        cliffBefore.SetActive(true);
        cliffAfter.SetActive(false);
    }

    public void ShowAfter()
    {
        cliffBefore.SetActive(false);
        cliffAfter.SetActive(true);
    }
}
