using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ReelSpinner : MonoBehaviour
{
    public float spinSpeed = 2000f;
    public float stopDuration = 1.0f;
    public RectTransform[] symbols; // The 3 or more UI Images moving
    public Image[] symbolImages;    // The Image components on those RectTransforms
    public float symbolHeight = 200f;
    public float topY = 200f;
    public float bottomY = -200f;

    private bool isSpinning = false;
    private int finalSymbolId = -1;
    public SymbolData symbolData;

    public void StartSpinning()
    {
        isSpinning = true;
    }

    public void StopSpinning(int targetSymbolId, float delay, System.Action onComplete)
    {
        StartCoroutine(StopCoroutine(targetSymbolId, delay, onComplete));
    }

    private void Update()
    {
        if (isSpinning)
        {
            MoveSymbols(spinSpeed * Time.deltaTime);
        }
    }

    private void MoveSymbols(float distance)
    {
        for (int i = 0; i < symbols.Length; i++)
        {
            symbols[i].anchoredPosition += Vector2.down * distance;

            // If the symbol goes below the bottom, move it to the top
            if (symbols[i].anchoredPosition.y <= bottomY)
            {
                float overflow = bottomY - symbols[i].anchoredPosition.y;
                symbols[i].anchoredPosition = new Vector2(symbols[i].anchoredPosition.x, topY - overflow);
                
                // Randomize symbol while spinning
                if (symbolData != null && symbolData.symbols.Length > 0 && isSpinning)
                {
                    int randomSymbol = Random.Range(0, symbolData.symbols.Length);
                    symbolImages[i].sprite = symbolData.symbols[randomSymbol].icon;
                }
            }
        }
    }

    private IEnumerator StopCoroutine(int targetSymbolId, float delay, System.Action onComplete)
    {
        yield return new WaitForSeconds(delay);
        
        // Wait until one of the symbols is near the top edge before stopping exactly
        // For a simpler approach, we just force the snap immediately after the delay
        // and set the middle symbol to the target symbol.
        
        isSpinning = false;

        // Snap to grid
        symbols[0].anchoredPosition = new Vector2(0, symbolHeight);
        symbols[1].anchoredPosition = new Vector2(0, 0); // Middle symbol
        symbols[2].anchoredPosition = new Vector2(0, -symbolHeight);

        // Assign the correct target symbol to the middle slot
        if (symbolData != null && symbolData.symbols.Length > 0)
        {
            // Find the sprite for the target ID
            Sprite targetSprite = null;
            foreach (var sym in symbolData.symbols)
            {
                if (sym.id == targetSymbolId)
                {
                    targetSprite = sym.icon;
                    break;
                }
            }

            symbolImages[1].sprite = targetSprite; // middle

            // Randomize the other two just for display
            symbolImages[0].sprite = symbolData.symbols[Random.Range(0, symbolData.symbols.Length)].icon;
            symbolImages[2].sprite = symbolData.symbols[Random.Range(0, symbolData.symbols.Length)].icon;
        }

        finalSymbolId = targetSymbolId;
        onComplete?.Invoke();
    }
}
