using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    public TextMeshProUGUI scoreText;
    public GameObject portalObject; // البوابة أو نقطة العبور للمرحلة التالية
    public int targetScore = 5;

    private int score = 0;
    private bool portalUnlocked = false;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (portalObject != null)
        {
            portalObject.SetActive(false); // مخفية في البداية
        }
        UpdateScoreUI();
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI();

        if (!portalUnlocked && score >= targetScore)
        {
            portalUnlocked = true;
            if (portalObject != null)
            {
                portalObject.SetActive(true); // تظهر لما يوصل لـ 5
            }
        }
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Coin: " + score;
        }
    }
}