using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlotMachineManager : MonoBehaviour
{
    public ReelSpinner[] reels;
    public UIManager uiManager;
    public SymbolData symbolData;

    public int credits = 1000;
    public int currentBet = 10;
    
    private bool isSpinning = false;
    private int reelsStoppedCount = 0;
    private int[] finalResults;

    private void Start()
    {
        uiManager.UpdateCreditsText(credits);
        uiManager.UpdateBetText(currentBet);
    }

    public void OnSpinButtonClicked()
    {
        if (isSpinning || credits < currentBet) return;

        credits -= currentBet;
        uiManager.UpdateCreditsText(credits);
        
        isSpinning = true;
        reelsStoppedCount = 0;
        finalResults = new int[reels.Length];
        uiManager.SetSpinButtonInteractable(false);
        uiManager.HideResultPopup();

        // Start all reels
        foreach (var reel in reels)
        {
            reel.StartSpinning();
        }

        // Determine final results for each reel (RNG)
        for (int i = 0; i < reels.Length; i++)
        {
            int randomIndex = Random.Range(0, symbolData.symbols.Length);
            finalResults[i] = symbolData.symbols[randomIndex].id;
        }

        // Stop them with staggered delay
        for (int i = 0; i < reels.Length; i++)
        {
            float delay = 1.5f + (i * 0.5f); // Stagger stopping times
            reels[i].StopSpinning(finalResults[i], delay, OnReelStopped);
        }
    }

    private void OnReelStopped()
    {
        reelsStoppedCount++;

        if (reelsStoppedCount >= reels.Length)
        {
            CheckWin();
        }
    }

    private void CheckWin()
    {
        isSpinning = false;
        uiManager.SetSpinButtonInteractable(true);

        bool allMatch = true;
        int firstResult = finalResults[0];

        for (int i = 1; i < finalResults.Length; i++)
        {
            if (finalResults[i] != firstResult)
            {
                allMatch = false;
                break;
            }
        }

        if (allMatch)
        {
            // Find payout for the symbol
            int multiplier = 0;
            foreach (var sym in symbolData.symbols)
            {
                if (sym.id == firstResult)
                {
                    multiplier = sym.payoutMultiplier;
                    break;
                }
            }

            int winAmount = currentBet * multiplier;
            credits += winAmount;
            uiManager.UpdateCreditsText(credits);
            uiManager.ShowResultPopup($"YOU WIN!\n+{winAmount} Credits!");
        }
        else
        {
            uiManager.ShowResultPopup("Try Again!");
        }
    }

    public void IncreaseBet()
    {
        if (!isSpinning)
        {
            currentBet += 10;
            uiManager.UpdateBetText(currentBet);
        }
    }

    public void DecreaseBet()
    {
        if (!isSpinning && currentBet > 10)
        {
            currentBet -= 10;
            uiManager.UpdateBetText(currentBet);
        }
    }
}
