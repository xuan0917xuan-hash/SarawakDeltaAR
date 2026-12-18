using UnityEngine;
using UnityEngine.SceneManagement;

public class BackToGeoparkMap : MonoBehaviour
{
    public void ReturnToMap()
    {
        SceneManager.LoadScene("GeoparkNavigation");
    }
}