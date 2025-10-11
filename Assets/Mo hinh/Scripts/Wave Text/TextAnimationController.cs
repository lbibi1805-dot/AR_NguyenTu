using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TextAnimationController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TextSinwaveAnimator textAnimator;
    [SerializeField] private TMP_InputField textInput;
    [SerializeField] private Button startButton;
    [SerializeField] private Button stopButton;
    [SerializeField] private Button rainbowButton;
    [SerializeField] private Button typewriterButton;
    
    [Header("Preset Animations")]
    [SerializeField] private Button gentleWaveButton;
    [SerializeField] private Button energeticWaveButton;
    [SerializeField] private Button slowWaveButton;
    
    [Header("Parameter Controls")]
    [SerializeField] private Slider amplitudeSlider;
    [SerializeField] private Slider frequencySlider;
    [SerializeField] private Slider speedSlider;
    [SerializeField] private TextMeshProUGUI amplitudeLabel;
    [SerializeField] private TextMeshProUGUI frequencyLabel;
    [SerializeField] private TextMeshProUGUI speedLabel;
    
    private void Start()
    {
        SetupButtons();
        SetupSliders();
        
        // Set default text nếu chưa có
        if (textAnimator != null && textInput != null && string.IsNullOrEmpty(textInput.text))
        {
            textInput.text = "Hello Sinwave Animation!";
            textAnimator.SetText(textInput.text);
        }
    }
    
    private void SetupButtons()
    {
        if (startButton != null)
            startButton.onClick.AddListener(StartAnimation);
            
        if (stopButton != null)
            stopButton.onClick.AddListener(StopAnimation);
            
        if (rainbowButton != null)
            rainbowButton.onClick.AddListener(StartRainbowAnimation);
            
        if (typewriterButton != null)
            typewriterButton.onClick.AddListener(StartTypewriterAnimation);
            
        if (gentleWaveButton != null)
            gentleWaveButton.onClick.AddListener(StartGentleWave);
            
        if (energeticWaveButton != null)
            energeticWaveButton.onClick.AddListener(StartEnergeticWave);
            
        if (slowWaveButton != null)
            slowWaveButton.onClick.AddListener(StartSlowWave);
    }
    
    private void SetupSliders()
    {
        if (amplitudeSlider != null)
        {
            amplitudeSlider.onValueChanged.AddListener(OnAmplitudeChanged);
            amplitudeSlider.value = 10f;
        }
        
        if (frequencySlider != null)
        {
            frequencySlider.onValueChanged.AddListener(OnFrequencyChanged);
            frequencySlider.value = 2f;
        }
        
        if (speedSlider != null)
        {
            speedSlider.onValueChanged.AddListener(OnSpeedChanged);
            speedSlider.value = 5f;
        }
    }
    
    /// <summary>
    /// Bắt đầu animation với text hiện tại
    /// </summary>
    public void StartAnimation()
    {
        if (textAnimator == null) return;
        
        if (textInput != null && !string.IsNullOrEmpty(textInput.text))
        {
            textAnimator.SetText(textInput.text);
        }
        
        textAnimator.StartSinwaveAnimation();
    }
    
    /// <summary>
    /// Dừng animation
    /// </summary>
    public void StopAnimation()
    {
        if (textAnimator != null)
        {
            textAnimator.StopSinwaveAnimation();
        }
    }
    
    /// <summary>
    /// Bắt đầu rainbow animation
    /// </summary>
    public void StartRainbowAnimation()
    {
        if (textAnimator == null) return;
        
        if (textInput != null && !string.IsNullOrEmpty(textInput.text))
        {
            textAnimator.SetText(textInput.text);
        }
        
        textAnimator.StartRainbowSinwave();
    }
    
    /// <summary>
    /// Bắt đầu typewriter animation
    /// </summary>
    public void StartTypewriterAnimation()
    {
        if (textAnimator == null || textInput == null) return;
        
        string text = !string.IsNullOrEmpty(textInput.text) ? textInput.text : "Typewriter Effect!";
        StartCoroutine(textAnimator.TypewriterSinwave(text, 0.1f));
    }
    
    /// <summary>
    /// Preset: Gentle wave
    /// </summary>
    public void StartGentleWave()
    {
        if (textAnimator != null)
        {
            textAnimator.StartCustomSinwave(5f, 1f, 2f);
            UpdateSliderValues(5f, 1f, 2f);
        }
    }
    
    /// <summary>
    /// Preset: Energetic wave
    /// </summary>
    public void StartEnergeticWave()
    {
        if (textAnimator != null)
        {
            textAnimator.StartCustomSinwave(15f, 3f, 8f);
            UpdateSliderValues(15f, 3f, 8f);
        }
    }
    
    /// <summary>
    /// Preset: Slow wave
    /// </summary>
    public void StartSlowWave()
    {
        if (textAnimator != null)
        {
            textAnimator.StartCustomSinwave(20f, 0.5f, 1f);
            UpdateSliderValues(20f, 0.5f, 1f);
        }
    }
    
    /// <summary>
    /// Update slider values
    /// </summary>
    private void UpdateSliderValues(float amplitude, float frequency, float speed)
    {
        if (amplitudeSlider != null)
            amplitudeSlider.value = amplitude;
            
        if (frequencySlider != null)
            frequencySlider.value = frequency;
            
        if (speedSlider != null)
            speedSlider.value = speed;
    }
    
    /// <summary>
    /// Amplitude slider changed
    /// </summary>
    private void OnAmplitudeChanged(float value)
    {
        if (amplitudeLabel != null)
            amplitudeLabel.text = $"Amplitude: {value:F1}";
            
        UpdateAnimationParameters();
    }
    
    /// <summary>
    /// Frequency slider changed
    /// </summary>
    private void OnFrequencyChanged(float value)
    {
        if (frequencyLabel != null)
            frequencyLabel.text = $"Frequency: {value:F1}";
            
        UpdateAnimationParameters();
    }
    
    /// <summary>
    /// Speed slider changed
    /// </summary>
    private void OnSpeedChanged(float value)
    {
        if (speedLabel != null)
            speedLabel.text = $"Speed: {value:F1}";
            
        UpdateAnimationParameters();
    }
    
    /// <summary>
    /// Update animation với parameters từ sliders
    /// </summary>
    private void UpdateAnimationParameters()
    {
        if (textAnimator == null) return;
        
        float amplitude = amplitudeSlider != null ? amplitudeSlider.value : 10f;
        float frequency = frequencySlider != null ? frequencySlider.value : 2f;
        float speed = speedSlider != null ? speedSlider.value : 5f;
        
        textAnimator.StartCustomSinwave(amplitude, frequency, speed);
    }
    
    /// <summary>
    /// Update text từ input field
    /// </summary>
    public void OnTextInputChanged()
    {
        if (textAnimator != null && textInput != null)
        {
            textAnimator.SetText(textInput.text);
        }
    }
    
    private void OnDestroy()
    {
        // Cleanup button events
        if (startButton != null)
            startButton.onClick.RemoveListener(StartAnimation);
            
        if (stopButton != null)
            stopButton.onClick.RemoveListener(StopAnimation);
            
        if (rainbowButton != null)
            rainbowButton.onClick.RemoveListener(StartRainbowAnimation);
            
        if (typewriterButton != null)
            typewriterButton.onClick.RemoveListener(StartTypewriterAnimation);
            
        if (gentleWaveButton != null)
            gentleWaveButton.onClick.RemoveListener(StartGentleWave);
            
        if (energeticWaveButton != null)
            energeticWaveButton.onClick.RemoveListener(StartEnergeticWave);
            
        if (slowWaveButton != null)
            slowWaveButton.onClick.RemoveListener(StartSlowWave);
            
        // Cleanup slider events
        if (amplitudeSlider != null)
            amplitudeSlider.onValueChanged.RemoveListener(OnAmplitudeChanged);
            
        if (frequencySlider != null)
            frequencySlider.onValueChanged.RemoveListener(OnFrequencyChanged);
            
        if (speedSlider != null)
            speedSlider.onValueChanged.RemoveListener(OnSpeedChanged);
    }
}
