using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemSelection : MonoBehaviour
{
    public TMP_Text content;
    public Toggle toggle;

    private void Reset()
    {
        content = transform.Find("Content").GetComponent<TMP_Text>();
        toggle = transform.Find("selection").Find("right Toggle").GetComponent<Toggle>();
    }

    public void Set(string text)
    {
        content.text = text;
    }
}
