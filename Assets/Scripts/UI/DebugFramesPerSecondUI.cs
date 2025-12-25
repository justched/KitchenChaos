using TMPro;
using UnityEngine;

public class DebugFramesPerSecondUI : MonoBehaviour
{
    [SerializeField] private bool showDebug;

    [SerializeField] private TextMeshProUGUI fpsText;

    private int lastFrameIndex;
    private float[] frameDeltaTimeArray;

    private void Awake()
    {
        Application.targetFrameRate = 9999; 
        QualitySettings.vSyncCount = 0;

        if (showDebug)
        {
            fpsText.gameObject.SetActive(true);
            frameDeltaTimeArray = new float[50];
        }
        else
        {
            fpsText.gameObject.SetActive(false);
        }
        
    }

    private void Update()
    {
        if (showDebug)
        {
            frameDeltaTimeArray[lastFrameIndex] = Time.deltaTime;
            lastFrameIndex = (lastFrameIndex + 1) % frameDeltaTimeArray.Length;

            fpsText.text = Mathf.RoundToInt(CalculateFPS()).ToString();
        }
        
    }

    private float CalculateFPS()
    {
        float total = 0f;
        foreach (float deltaTime in frameDeltaTimeArray)
        {
            total += deltaTime;
        }
        return frameDeltaTimeArray.Length / total;
    }
}
