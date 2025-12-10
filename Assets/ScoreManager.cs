using UnityEngine;
using TMPro;   

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    [Header("UI Text (TMP)")]
    public TextMeshProUGUI playerScoreText;
    public TextMeshProUGUI skeletonScoreText;

    private int playerScore = 0;
    private int skeletonScore = 0;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        UpdateUI();
    }

    public void AddPlayerScore(int amount)
    {
        playerScore += amount;
        UpdateUI();
    }

    public void AddSkeletonScore(int amount)
    {
        skeletonScore += amount;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (playerScoreText)
            playerScoreText.text = "Player Score: " + playerScore;

        if (skeletonScoreText)
            skeletonScoreText.text = "Skeleton Score: " + skeletonScore;
    }
}
