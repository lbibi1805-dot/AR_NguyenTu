using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class ELine : MonoBehaviour
{
    public ELine line;
    public float MAX_LENGTH;
    private float length;
    public bool isPlaying;

    private void FixedUpdate()
    {
        if(isPlaying)
        {
            length += Time.fixedDeltaTime;
            transform.localScale = new Vector3(
                transform.localScale.x,
                transform.localScale.y,
                length
            );
            if (length >= MAX_LENGTH)
            {
                if (line != null)
                {
                    line.Play();
                }
                isPlaying = false;
            }
        }
    }

    public void Play()
    {
        ResetSize();
        line?.Stop();
        isPlaying = true;
    }

    public void Stop()
    {
        isPlaying = false;
    }

    public void ResetSize()
    {
        length = 0;
        transform.localScale = new Vector3(
            transform.localScale.x,
            transform.localScale.y,
            length
        );
        line?.ResetSize();
    }
}
