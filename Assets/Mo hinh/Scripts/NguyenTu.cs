using UnityEngine;

public class NguyenTu : MonoBehaviour
{
    public AudioSource audioSource;

    private void OnEnable()
    {
        audioSource.PlayScheduled(0);
    }
}
