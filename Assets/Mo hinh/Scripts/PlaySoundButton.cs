using UnityEngine;
using UnityEngine.UI;

public class PlaySoundButton : MonoBehaviour
{
    public Button btn;
    public AudioClip clip;
    public AudioSource audioSource;
    public Slider slider;
    public Image icon;
    public Sprite iconOn;
    public Sprite iconOff;
    public float value;
    public bool isOn;

    private void Awake()
    {
        audioSource.clip = clip;
        slider.maxValue = clip.length;
    }

    private void Start()
    {
        btn.onClick.AddListener(On);
    }

    private void Update()
    {
        if (isOn)
        {
            slider.value = audioSource.time;
            value = slider.value;
        }
        if (audioSource.isPlaying == false)
        {
            isOn = false;
            icon.sprite = iconOff;
        }
    }

    private void On()
    {
        if (!isOn)
        {
            audioSource.PlayScheduled(value);
            icon.sprite = iconOn;
        }
        else
        {
            audioSource.Stop();
            icon.sprite = iconOff;
        }
        isOn = !isOn;
    }
}
