using UnityEngine;

public class Info : MonoBehaviour
{
    public bool isShow;

    public void ShowHide()
    {
        isShow = !isShow;
        gameObject.SetActive(isShow);
    }
}
