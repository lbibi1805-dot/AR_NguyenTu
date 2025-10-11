using System.Collections;
using UnityEngine;

public class Nguon : MonoBehaviour
{
    public Transform line;
    public Khehep khehep;
    public bool isPlaying;
    private float length;
    private float targetDistance;

    private void OnEnable()
    {
        Play();
    }

    private void FixedUpdate()
    {
        if (isPlaying)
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
                khehep.Play();
                Stop();
            }
        }
    }

    public void Play()
    {
        khehep.ResetStatus();
        length = 0;
        targetDistance = Vector3.Distance(transform.localPosition, khehep.transform.localPosition);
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
