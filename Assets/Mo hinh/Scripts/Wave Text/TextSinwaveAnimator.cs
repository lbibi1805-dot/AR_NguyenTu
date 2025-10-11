using System.Collections;
using TMPro;
using UnityEngine;

public class TextSinwaveAnimator : MonoBehaviour
{
    [Header("Animation Settings")]
    [SerializeField] private TextMeshProUGUI textMeshPro;
    [SerializeField] private float amplitude = 10f;
    [SerializeField] private float frequency = 2f;
    [SerializeField] private float speed = 5f;
    [SerializeField] private float characterDelay = 0.1f;
    
    [Header("Color Animation")]
    [SerializeField] private bool enableColorAnimation = true;
    [SerializeField] private Color[] waveColors = { Color.red, Color.yellow, Color.green, Color.cyan, Color.blue, Color.magenta };
    [SerializeField] private float colorSpeed = 3f;
    
    [Header("Size Animation")]
    [SerializeField] private bool enableSizeAnimation = false;
    [SerializeField] private float sizeAmplitude = 0.3f;
    [SerializeField] private float sizeFrequency = 1.5f;

    private string originalText;
    private bool isAnimating = false;
    
    private void Start()
    {
        if (textMeshPro == null)
            textMeshPro = GetComponent<TextMeshProUGUI>();
            
        if (textMeshPro != null)
        {
            originalText = textMeshPro.text;
            StartSinwaveAnimation();
        }
    }

    private void OnEnable()
    {
        if (!string.IsNullOrEmpty(originalText))
        {
            StartSinwaveAnimation();
        }
    }

    /// <summary>
    /// Bắt đầu animation sinwave
    /// </summary>
    public void StartSinwaveAnimation()
    {
        if (!isAnimating && textMeshPro != null)
        {
            StartCoroutine(SinwaveAnimationCoroutine());
        }
    }
    
    /// <summary>
    /// Dừng animation
    /// </summary>
    public void StopSinwaveAnimation()
    {
        isAnimating = false;
        if (textMeshPro != null)
        {
            textMeshPro.text = originalText;
        }
    }
    
    /// <summary>
    /// Set text mới và restart animation
    /// </summary>
    public void SetText(string newText)
    {
        originalText = newText;
        if (textMeshPro != null)
        {
            textMeshPro.text = newText;
            if (isAnimating)
            {
                StopSinwaveAnimation();
                StartSinwaveAnimation();
            }
        }
    }
    
    /// <summary>
    /// Coroutine chính cho animation
    /// </summary>
    private IEnumerator SinwaveAnimationCoroutine()
    {
        isAnimating = true;
        
        while (isAnimating && textMeshPro != null)
        {
            string animatedText = GenerateSinwaveText(originalText, Time.time);
            textMeshPro.text = animatedText;
            
            yield return null; // Wait for next frame
        }
    }
    
    /// <summary>
    /// Tạo text với animation sinwave sử dụng rich text
    /// </summary>
    private string GenerateSinwaveText(string text, float time)
    {
        if (string.IsNullOrEmpty(text)) return text;
        
        string result = "";
        
        for (int i = 0; i < text.Length; i++)
        {
            char character = text[i];
            
            // Bỏ qua space và newline
            if (character == ' ' || character == '\n')
            {
                result += character;
                continue;
            }
            
            // Tính toán offset dựa trên sinwave
            float waveOffset = Mathf.Sin((time * speed) + (i * characterDelay * frequency)) * amplitude;
            
            // Tạo rich text tags
            string richTextChar = ApplyRichTextEffects(character, i, time, waveOffset);
            
            result += richTextChar;
        }
        
        return result;
    }
    
    /// <summary>
    /// Áp dụng các hiệu ứng rich text
    /// </summary>
    private string ApplyRichTextEffects(char character, int index, float time, float verticalOffset)
    {
        string result = character.ToString();
        
        // Vertical offset sử dụng voffset tag
        if (Mathf.Abs(verticalOffset) > 0.1f)
        {
            result = $"<voffset={verticalOffset:F1}>{result}</voffset>";
        }
        
        // Color animation
        if (enableColorAnimation && waveColors.Length > 0)
        {
            Color currentColor = GetWaveColor(index, time);
            string colorHex = ColorUtility.ToHtmlStringRGBA(currentColor);
            result = $"<color=#{colorHex}>{result}</color>";
        }
        
        // Size animation
        if (enableSizeAnimation)
        {
            float sizeMultiplier = 1f + (Mathf.Sin((time * colorSpeed) + (index * characterDelay * sizeFrequency)) * sizeAmplitude);
            int sizePercent = Mathf.RoundToInt(sizeMultiplier * 100f);
            result = $"<size={sizePercent}%>{result}</size>";
        }
        
        return result;
    }
    
    /// <summary>
    /// Lấy màu cho wave animation
    /// </summary>
    private Color GetWaveColor(int characterIndex, float time)
    {
        if (waveColors.Length == 0) return Color.white;
        
        float colorPhase = (time * colorSpeed) + (characterIndex * characterDelay);
        float normalizedPhase = (Mathf.Sin(colorPhase) + 1f) * 0.5f; // Normalize to 0-1
        
        float colorIndex = normalizedPhase * (waveColors.Length - 1);
        int index1 = Mathf.FloorToInt(colorIndex);
        int index2 = Mathf.CeilToInt(colorIndex);
        
        if (index1 == index2)
        {
            return waveColors[index1];
        }
        
        float lerpFactor = colorIndex - index1;
        return Color.Lerp(waveColors[index1], waveColors[index2], lerpFactor);
    }
    
    /// <summary>
    /// Animation với custom parameters
    /// </summary>
    public void StartCustomSinwave(float customAmplitude, float customFrequency, float customSpeed)
    {
        amplitude = customAmplitude;
        frequency = customFrequency;
        speed = customSpeed;
        
        StopSinwaveAnimation();
        StartSinwaveAnimation();
    }
    
    /// <summary>
    /// Animation với rainbow colors
    /// </summary>
    public void StartRainbowSinwave()
    {
        waveColors = new Color[] 
        {
            Color.red,
            new Color(1f, 0.5f, 0f), // Orange
            Color.yellow,
            Color.green,
            Color.cyan,
            Color.blue,
            new Color(0.5f, 0f, 1f), // Purple
            Color.magenta
        };
        
        enableColorAnimation = true;
        StartSinwaveAnimation();
    }
    
    /// <summary>
    /// Animation với hiệu ứng typing
    /// </summary>
    public IEnumerator TypewriterSinwave(string text, float typingSpeed = 0.05f)
    {
        originalText = "";
        
        for (int i = 0; i <= text.Length; i++)
        {
            originalText = text.Substring(0, i);
            yield return new WaitForSeconds(typingSpeed);
        }
    }
    
    private void OnDisable()
    {
        StopSinwaveAnimation();
    }
    
    private void OnDestroy()
    {
        StopSinwaveAnimation();
    }
}
