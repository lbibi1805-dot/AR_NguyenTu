using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gold : MonoBehaviour
{
    public Transform linePrefab;
    public List<Transform> lines = new List<Transform>();
    public Transform container;
    public bool isPlaying;
    private float length;
    private float maxLength = 2f;
    int lineNums = 10;

    private void FixedUpdate()
    {
        if(isPlaying)
        {
            length += Time.deltaTime;

            for (int i = 0; i < lineNums; i++)
            {
                lines[i].localScale = new Vector3(
                    lines[i].localScale.x,
                    lines[i].localScale.y,
                    length
                );
            }

            if (length >= maxLength)
            {
                length = maxLength;
                for (int i = 0; i < lineNums; i++)
                {
                    lines[i].localScale = new Vector3(
                        lines[i].localScale.x,
                        lines[i].localScale.y,
                        length
                    );
                }
                Stop();
            }
        }
    }

    public void ResetStatus()
    {
        isPlaying = false;
        length = 0;
        foreach (var line in lines)
        {
            line.localScale = new Vector3(
                line.localScale.x,
                line.localScale.y,
                length
            );
            line.gameObject.SetActive(false);
        }
    }

    public void Play()
    {
        length = 0;
        if (lines.Count < lineNums)
        {
            for (int i = lines.Count; i < lineNums; i++)
            {
                var line = Instantiate(linePrefab, container);
                line.localScale = new Vector3(
                    line.localScale.x,
                    line.localScale.y,
                    length
                );
                lines.Add(line);
            }
        }
        for (int i = 0; i < lines.Count; i++)
        {
            if (i == 0)
            {
                lines[i].localEulerAngles = new Vector3(0, 0, 0);
            }
            else if (i > 0 && i < lines.Count - 7)
            {
                lines[i].localEulerAngles = new Vector3(Random.Range(10f, 60f), 0, 0);
            }
            else if (i > lines.Count - 7 && i < lines.Count - 3)
            {
                lines[i].localEulerAngles = new Vector3(Random.Range(300f, 350f), 0, 0);
            }
            else
            {
                lines[i].localEulerAngles = new Vector3(Random.Range(120f, 240f), 0, 0);
            }
            lines[i].gameObject.SetActive(true);
        }

        isPlaying = true;
    }

    public void Stop()
    {
        isPlaying = false;
    }
}
