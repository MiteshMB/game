using UnityEngine;
using TMPro; // Crucial vector link to process TextMeshPro components

public class UIManager : MonoBehaviour
{
    [Header("HUD Canvas Vector Displays")]
    public TextMeshProUGUI scoreLabelDisplay;
    public TextMeshProUGUI multiplierLabelDisplay;

    private void Update()
    {
        // Guard pattern: Ensure singleton bridge fields exist before attempting mapping string modifications
        if (GameManager.instance != null)
        {
            // Bind live data fields directly to textual labels every individual frame
            scoreLabelDisplay.text = "SCORE: " + GameManager.instance.score.ToString("D5");
            multiplierLabelDisplay.text = "MULTIPLIER: x" + GameManager.instance.scoreMultiplier.ToString();
        }
    }
}
