using UnityEngine;
using TMPro;

/// <summary>
/// Script đơn giản để tạo hiệu ứng sinwave cho text
/// Chỉ cần attach vào GameObject có TextMeshPro
/// </summary>
public class SimpleTextWave : MonoBehaviour
{
    [Header("Wave Settings")]
    [Range(0f, 50f)]
    public float amplitude = 10f;
    
    [Range(0.1f, 10f)]
    public float frequency = 2f;
    
    [Range(0.1f, 20f)]
    public float speed = 5f;
    
    [Range(0f, 1f)]
    public float characterDelay = 0.1f;
    
    [Header("Effects")]
    public bool rainbowColors = true;
    public bool sizeAnimation = false;
    public bool autoStart = true;
    
    private TextMeshProUGUI textMesh;
    private string originalText;
    private bool isWaving = false;
    
    // Rainbow colors
    private Color[] rainbowColorArray = {
        Color.red,
        new Color(1f, 0.5f, 0f), // Orange
        Color.yellow,
        Color.green,
        Color.cyan,
        Color.blue,
        new Color(0.5f, 0f, 1f), // Purple
        Color.magenta
    };
    
    private void Start()
    {
        textMesh = GetComponent<TextMeshProUGUI>();
        if (textMesh != null)
        {
            originalText = textMesh.text;
            
            if (autoStart)
            {
                StartWave();
            }
        }
    }
    
    private void Update()
    {
        if (isWaving && textMesh != null)
        {
            UpdateWaveText();
        }
    }
    
    /// <summary>
    /// Bắt đầu hiệu ứng wave
    /// </summary>
    public void StartWave()
    {
        isWaving = true;
    }
    
    /// <summary>
    /// Dừng hiệu ứng wave
    /// </summary>
    public void StopWave()
    {
        isWaving = false;
        if (textMesh != null)
        {
            textMesh.text = originalText;
        }
    }
    
    /// <summary>
    /// Set text mới
    /// </summary>
    public void SetText(string newText)
    {
        originalText = newText;
        if (textMesh != null && !isWaving)
        {
            textMesh.text = newText;
        }
    }
    
    /// <summary>
    /// Update wave text mỗi frame
    /// </summary>
    private void UpdateWaveText()
    {
        if (string.IsNullOrEmpty(originalText)) return;
        
        string waveText = "";
        float time = Time.time;
        
        for (int i = 0; i < originalText.Length; i++)
        {
            char c = originalText[i];
            
            // Bỏ qua space và newline
            if (c == ' ' || c == '\n')
            {
                waveText += c;
                continue;
            }
            
            // Tính toán wave offset
            float waveOffset = Mathf.Sin((time * speed) + (i * characterDelay * frequency)) * amplitude;
            
            // Bắt đầu với character
            string charWithEffects = c.ToString();
            
            // Thêm vertical offset
            if (Mathf.Abs(waveOffset) > 0.1f)
            {
                charWithEffects = $"<voffset={waveOffset:F1}>{charWithEffects}</voffset>";
            }
            
            // Thêm rainbow color
            if (rainbowColors)
            {
                Color waveColor = GetRainbowColor(i, time);
                string colorHex = ColorUtility.ToHtmlStringRGBA(waveColor);
                charWithEffects = $"<color=#{colorHex}>{charWithEffects}</color>";
            }
            
            // Thêm size animation
            if (sizeAnimation)
            {
                float sizeMultiplier = 1f + (Mathf.Sin((time * speed * 0.5f) + (i * characterDelay)) * 0.3f);
                int sizePercent = Mathf.RoundToInt(sizeMultiplier * 100f);
                charWithEffects = $"<size={sizePercent}%>{charWithEffects}</size>";
            }
            
            waveText += charWithEffects;
        }
        
        textMesh.text = waveText;
    }
    
    /// <summary>
    /// Lấy màu rainbow cho character
    /// </summary>
    private Color GetRainbowColor(int charIndex, float time)
    {
        float colorPhase = (time * speed * 0.5f) + (charIndex * characterDelay * 2f);
        float normalizedPhase = (Mathf.Sin(colorPhase) + 1f) * 0.5f;
        
        float colorIndex = normalizedPhase * (rainbowColorArray.Length - 1);
        int index1 = Mathf.FloorToInt(colorIndex);
        int index2 = Mathf.CeilToInt(colorIndex);
        
        if (index1 == index2)
        {
            return rainbowColorArray[index1];
        }
        
        float lerpFactor = colorIndex - index1;
        return Color.Lerp(rainbowColorArray[index1], rainbowColorArray[index2], lerpFactor);
    }
    
    /// <summary>
    /// Quick setup methods
    /// </summary>
    public void SetupGentleWave()
    {
        amplitude = 5f;
        frequency = 1f;
        speed = 2f;
        characterDelay = 0.15f;
        rainbowColors = true;
        sizeAnimation = false;
    }
    
    public void SetupEnergeticWave()
    {
        amplitude = 15f;
        frequency = 3f;
        speed = 8f;
        characterDelay = 0.05f;
        rainbowColors = true;
        sizeAnimation = true;
    }
    
    public void SetupSlowWave()
    {
        amplitude = 20f;
        frequency = 0.5f;
        speed = 1f;
        characterDelay = 0.2f;
        rainbowColors = false;
        sizeAnimation = false;
    }
    
    private void OnDisable()
    {
        StopWave();
    }
}
