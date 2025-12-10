using UnityEngine;
using TMPro;

public class ScoreDisplay : MonoBehaviour
{
    public HitTarget skeleton;           // the script on your skeleton
    public TextMeshProUGUI textDisplay;  // the UI text

    void Update()
    {
        textDisplay.text = "Score: " + skeleton.score;
    }
}
