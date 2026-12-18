using UnityEngine;

public class SeaStackRockClick : MonoBehaviour
{
    public void OpenPanel()
    {
        SeaStackInteraction parent =
            GetComponentInParent<SeaStackInteraction>();

        if (parent != null)
        {
            parent.OpenPanel();
        }
    }
}