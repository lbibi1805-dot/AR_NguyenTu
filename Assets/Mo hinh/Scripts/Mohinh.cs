using UnityEngine;
using UnityEngine.UI;

public class Mohinh : MonoBehaviour
{
    public Button playBtn;
    public Nguon nguon;
    public Khehep khehep;
    public Gold gold;
    public AudioSource audioSource;

    private void OnEnable()
    {
        audioSource.PlayScheduled(0);
    }

    private void Start()
    {
        playBtn.onClick.AddListener(Play);
    }

    public void Play()
    {
        nguon.Play();
    }
}
