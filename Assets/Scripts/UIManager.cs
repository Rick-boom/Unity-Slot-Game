using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Text creditsText;
    public Text betText;
    public Button spinButton;
    public GameObject resultPopup;
    public Text resultText;

    public void UpdateCreditsText(int credits)
    {
        if (creditsText != null)
            creditsText.text = "Credits: " + credits.ToString();
    }

    public void UpdateBetText(int bet)
    {
        if (betText != null)
            betText.text = "Bet: " + bet.ToString();
    }

    public void SetSpinButtonInteractable(bool isInteractable)
    {
        if (spinButton != null)
            spinButton.interactable = isInteractable;
    }

    public void ShowResultPopup(string message)
    {
        if (resultPopup != null)
        {
            resultPopup.SetActive(true);
            if (resultText != null)
                resultText.text = message;
        }
    }

    public void HideResultPopup()
    {
        if (resultPopup != null)
            resultPopup.SetActive(false);
    }
}
