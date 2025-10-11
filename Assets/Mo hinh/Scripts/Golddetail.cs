using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Golddetail : MonoBehaviour
{
    public List<ELine> lines;
    public Button playButton;

    private void Start()
    {
        playButton.onClick.AddListener(SetSize);
    }

    private void OnEnable()
    {
        SetSize();
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.R))
        {
            SetSize();
        }
    }

    public void SetSize()
    {
        for (int i = 0; i < lines.Count; i++)
        {
            lines[i].Play();
        }
    }
}
