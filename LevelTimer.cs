using UnityEngine;
using UnityEngine.UI;

public class LevelTimer : MonoBehaviour
{
    public float levelTime = 60f; // seconds
    public Text timerText;
    public GameManager gameManager;

    private float remaining;
    private bool running = true;

    void Start()
    {
        remaining = levelTime;
        UpdateText();
    }

    void Update()
    {
        if (!running) return;
        if (remaining <= 0f)
        {
            running = false;
            if (timerText) timerText.text = "انتهى الوقت";
            return;
        }
        remaining -= Time.deltaTime;
        UpdateText();
    }

    void UpdateText()
    {
        if (timerText)
        {
            int sec = Mathf.CeilToInt(remaining);
            timerText.text = "الوقت: " + sec + "s";
        }
    }
}
