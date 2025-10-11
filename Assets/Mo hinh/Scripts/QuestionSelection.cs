using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#if UNITY_EDITOR
using UnityEditor;
[CustomEditor(typeof(QuestionSelection))]
public class QuestionSelectionEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        if(GUILayout.Button("Assign Compoennt"))
        {
            var t = (QuestionSelection)target;
            t.Reset();
        }
    }
}
#endif

public class QuestionSelection : Question
{
    public string tittle;
    public string[] contents;
    public int result;
    public TMP_Text textTittle;
    public ItemSelection[] items;

    public void Reset()
    {
        items = GetComponentsInChildren<ItemSelection>();
        textTittle = transform.Find("Tittle").GetComponent<TMP_Text>();
        prevButton = transform.Find("Prev Button").GetComponent<Button>();
        nextButton = transform.Find("Next Button").GetComponent<Button>();
    }

    protected override void Start()
    {
        base.Start();
        if (!string.IsNullOrEmpty(tittle))
        {
            textTittle.text = tittle;
        }
        for (int i = 0; i < items.Length; i++)
        {
            if (string.IsNullOrEmpty(contents[i])) continue;
            items[i].Set(contents[i]);
        }
        items[0].toggle.onValueChanged.AddListener((isOn) =>
        {
            if (isOn)
            {
                for (int i = 0; i < items.Length; i++)
                {
                    if(i != 0)
                    {
                        items[i].toggle.isOn = false;
                    }
                }
            }
        });
        items[1].toggle.onValueChanged.AddListener((isOn) =>
        {
            if (isOn)
            {
                for (int i = 0; i < items.Length; i++)
                {
                    if (i != 1)
                    {
                        items[i].toggle.isOn = false;
                    }
                }
            }
        });
        items[2].toggle.onValueChanged.AddListener((isOn) =>
        {
            if (isOn)
            {
                for (int i = 0; i < items.Length; i++)
                {
                    if (i != 2)
                    {
                        items[i].toggle.isOn = false;
                    }
                }
            }
        });
        items[3].toggle.onValueChanged.AddListener((isOn) =>
        {
            if (isOn)
            {
                for (int i = 0; i < items.Length; i++)
                {
                    if (i != 3)
                    {
                        items[i].toggle.isOn = false;
                    }
                }
            }
        });
    }

    public override void Next()
    {
        if (items[result - 1].toggle.isOn == false)
        {
            Debug.Log("Wrong");
            nextButton.transform.localScale = Vector3.one;
            nextButton.transform.DOShakeScale(1);
            return;
        }
        Hide();
        nextQuestion.Show();
    }
}
