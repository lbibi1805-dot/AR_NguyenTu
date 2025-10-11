using UnityEngine;
using UnityEngine.UI;

public class ItemRW : MonoBehaviour
{
    public Toggle rToggle;
    public Toggle wToggle;
    public bool result;

    private void Reset()
    {
        rToggle = transform.Find("right").GetComponentInChildren<Toggle>();
        wToggle = transform.Find("wrong").GetComponentInChildren<Toggle>();
    }

    private void Start()
    {
        rToggle.onValueChanged.AddListener((isOn) =>
        {
            if(isOn)
            {
                wToggle.isOn = false;
            }
        });
        wToggle.onValueChanged.AddListener((isOn) =>
        {
            if (isOn)
            {
                rToggle.isOn = false;
            }
        });
    }

    public bool IsRight()
    {
        if(result == true && rToggle.isOn == true)
        {
            return true;
        }
        if (result == false && wToggle.isOn == true)
        {
            return true;
        }
        return false;
    }
}
