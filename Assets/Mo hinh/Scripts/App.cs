using UnityEngine;

public class App : MonoBehaviourSingleton<App>
{
    private bool isShowView;
    public ItemCanvas[] itemCanvases;
    public OrbitalCameraController orbitalCameraController;

    void Reset()
    {
        itemCanvases = FindObjectsOfType<ItemCanvas>(true);
        orbitalCameraController = FindObjectOfType<OrbitalCameraController>(true);
    }

    private void Start()
    {
        SetShowView(isShowView);
    }

    public void ShowHideView()
    {
        isShowView = !isShowView;
        SetShowView(isShowView);
    }

    private void SetShowView(bool show)
    {
        isShowView = show;
        for (int i = 0; i < itemCanvases.Length; i++)
        {
            itemCanvases[i].gameObject.SetActive(isShowView);
        }
        UIController.Instance?.ShowHideIconView(isShowView);
    }

    public void SelectItem(GameObject obj)
    {
        if (orbitalCameraController == null) return;
        orbitalCameraController.target = obj.transform;
        orbitalCameraController.distance = 0.3f;
    }
}
