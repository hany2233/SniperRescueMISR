using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public int totalHostages = 0;
    public int rescuedCount = 0;
    public Text hostageText;
    public Text infoText;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        totalHostages = GameObject.FindObjectsOfType<Hostage>().Length;
        UpdateUI();
    }

    public void HostageRescued()
    {
        rescuedCount++;
        UpdateUI();
        if (rescuedCount >= totalHostages)
        {
            Win();
        }
    }

    public void TargetKilled()
    {
        // placeholder for points or other behaviour
    }

    void UpdateUI()
    {
        if (hostageText) hostageText.text = "رهائن متبقية: " + (totalHostages - rescuedCount);
    }

    void Win()
    {
        if (infoText) infoText.text = "تم الإنقاذ!";
    }
}
