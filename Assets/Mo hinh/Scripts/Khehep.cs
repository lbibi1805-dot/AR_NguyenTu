using System.Collections;
using UnityEngine;

public class Khehep : MonoBehaviour
{
    public Transform line;
    public Gold gold;
    public bool isPlaying;
    private float length;
    private float targetDistance;

    private void FixedUpdate()
    {
        if(isPlaying)
        {
            length += Time.deltaTime;
            line.localScale = new Vector3(
                line.localScale.x,
                line.localScale.y,
                length
            );
            if (length >= targetDistance)
            {
                length = targetDistance;
                line.localScale = new Vector3(
                    line.localScale.x,
                    line.localScale.y,
                    length
                );
                gold.Play();
                Stop();
            }
        }
    }

    public void ResetStatus()
    {
        gold.ResetStatus();
        isPlaying = false;
        length = 0;
        line.localScale = new Vector3(
            line.localScale.x,
            line.localScale.y,
            length
        );
        line.gameObject.SetActive(false);
    }

    public void Play()
    {
        length = 0;
        targetDistance = Vector3.Distance(transform.localPosition, gold.transform.localPosition);
        line.localScale = new Vector3(
            line.localScale.x,
            line.localScale.y,
            length
            );
        line.gameObject.SetActive(true);

        isPlaying = true;
    }

    public void Stop()
    {
        isPlaying = false;
    }
}
