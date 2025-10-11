using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviourSingleton<UIController>
{
    public Button viewButton;
    public Image iconCloseView, iconOpenView;

    private void Awake()
    {
        viewButton.onClick.AddListener(OnView);
    }

    private void OnView()
    {
        App.Instance.ShowHideView();
    }

    public void ShowHideIconView(bool isShow)
    {
        iconCloseView.gameObject.SetActive(!isShow);
        iconOpenView.gameObject.SetActive(isShow);
    }
}
