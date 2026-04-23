#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class SetupScene : EditorWindow
{
    [MenuItem("Tools/SlotGame/Setup Scene")]
    public static void CreateSlotMachineScene()
    {
        Debug.Log("Setting up Slot Machine Scene...");

        // Create SymbolData ScriptableObject
        SymbolData symbolData = ScriptableObject.CreateInstance<SymbolData>();
        
        // Load symbols
        Sprite sym1 = Resources.Load<Sprite>("Sprites/slot-symbol1");
        Sprite sym2 = Resources.Load<Sprite>("Sprites/slot-symbol2");
        Sprite sym3 = Resources.Load<Sprite>("Sprites/slot-symbol3");
        Sprite sym4 = Resources.Load<Sprite>("Sprites/slot-symbol4");
        
        if (sym1 == null || sym2 == null || sym3 == null || sym4 == null)
        {
            Debug.LogError("Could not find Sprites. Make sure you copied the images into Assets/Resources/Sprites/ and set their Texture Type to 'Sprite (2D and UI)'.");
            return;
        }

        symbolData.symbols = new SymbolData.Symbol[] {
            new SymbolData.Symbol { id = 0, icon = sym1, payoutMultiplier = 2 },
            new SymbolData.Symbol { id = 1, icon = sym2, payoutMultiplier = 3 },
            new SymbolData.Symbol { id = 2, icon = sym3, payoutMultiplier = 5 },
            new SymbolData.Symbol { id = 3, icon = sym4, payoutMultiplier = 10 }
        };

        AssetDatabase.CreateAsset(symbolData, "Assets/Resources/DefaultSymbolData.asset");
        AssetDatabase.SaveAssets();

        // 1. Create Canvas
        GameObject canvasObj = new GameObject("Canvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();

        // Event System
        if (Object.FindObjectOfType<EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
        }

        // Background
        GameObject bgObj = new GameObject("Background");
        bgObj.transform.SetParent(canvasObj.transform, false);
        Image bgImg = bgObj.AddComponent<Image>();
        bgImg.sprite = Resources.Load<Sprite>("Sprites/bg_gradient");
        bgImg.color = new Color(0.1f, 0.1f, 0.2f); // fallback dark color
        RectTransform bgRect = bgObj.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.sizeDelta = Vector2.zero;

        // Slot Machine Body
        GameObject machineObj = new GameObject("SlotMachineBody");
        machineObj.transform.SetParent(canvasObj.transform, false);
        Image machineImg = machineObj.AddComponent<Image>();
        machineImg.sprite = Resources.Load<Sprite>("Sprites/slot-machine1"); // Use a base sprite
        RectTransform machineRect = machineObj.GetComponent<RectTransform>();
        machineRect.sizeDelta = new Vector2(1000, 700);

        // Create Reels Container
        GameObject reelsContainer = new GameObject("ReelsContainer");
        reelsContainer.transform.SetParent(machineObj.transform, false);
        RectTransform containerRect = reelsContainer.AddComponent<RectTransform>();
        containerRect.sizeDelta = new Vector2(800, 400);
        
        // Add Mask
        Image maskImage = reelsContainer.AddComponent<Image>();
        maskImage.color = new Color(1, 1, 1, 0.1f);
        Mask mask = reelsContainer.AddComponent<Mask>();
        mask.showMaskGraphic = false;

        // Create 3 Reels
        ReelSpinner[] reels = new ReelSpinner[3];
        for (int i = 0; i < 3; i++)
        {
            GameObject reelObj = new GameObject("Reel_" + i);
            reelObj.transform.SetParent(reelsContainer.transform, false);
            RectTransform reelRect = reelObj.AddComponent<RectTransform>();
            reelRect.anchoredPosition = new Vector2(-250 + (i * 250), 0); // Spacing them out
            
            ReelSpinner spinner = reelObj.AddComponent<ReelSpinner>();
            spinner.symbolData = symbolData;
            spinner.spinSpeed = 2500f + (i * 200f);

            // Create 3 images per reel
            spinner.symbols = new RectTransform[3];
            spinner.symbolImages = new Image[3];
            for (int j = 0; j < 3; j++)
            {
                GameObject symObj = new GameObject("Sym_" + j);
                symObj.transform.SetParent(reelObj.transform, false);
                Image img = symObj.AddComponent<Image>();
                img.sprite = symbolData.symbols[Random.Range(0, 4)].icon;
                RectTransform symRect = symObj.GetComponent<RectTransform>();
                symRect.sizeDelta = new Vector2(200, 200);
                
                // Position top, middle, bottom
                float yPos = 200 - (j * 200);
                symRect.anchoredPosition = new Vector2(0, yPos);
                
                spinner.symbols[j] = symRect;
                spinner.symbolImages[j] = img;
            }
            reels[i] = spinner;
        }

        // GameManager & UI
        GameObject gameManagerObj = new GameObject("GameManager");
        SlotMachineManager slotManager = gameManagerObj.AddComponent<SlotMachineManager>();
        UIManager uiManager = gameManagerObj.AddComponent<UIManager>();
        slotManager.reels = reels;
        slotManager.uiManager = uiManager;
        slotManager.symbolData = symbolData;

        // UI Texts & Buttons
        GameObject creditsObj = new GameObject("CreditsText");
        creditsObj.transform.SetParent(canvasObj.transform, false);
        Text creditsText = creditsObj.AddComponent<Text>();
        creditsText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        creditsText.fontSize = 40;
        creditsText.color = Color.white;
        creditsText.alignment = TextAnchor.MiddleCenter;
        creditsObj.GetComponent<RectTransform>().anchoredPosition = new Vector2(-400, -450);
        creditsObj.GetComponent<RectTransform>().sizeDelta = new Vector2(400, 100);

        GameObject betObj = new GameObject("BetText");
        betObj.transform.SetParent(canvasObj.transform, false);
        Text betText = betObj.AddComponent<Text>();
        betText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        betText.fontSize = 40;
        betText.color = Color.yellow;
        betText.alignment = TextAnchor.MiddleCenter;
        betObj.GetComponent<RectTransform>().anchoredPosition = new Vector2(-100, -450);
        betObj.GetComponent<RectTransform>().sizeDelta = new Vector2(300, 100);

        GameObject spinBtnObj = new GameObject("SpinButton");
        spinBtnObj.transform.SetParent(canvasObj.transform, false);
        Image spinBtnImg = spinBtnObj.AddComponent<Image>();
        spinBtnImg.color = Color.green;
        Button spinButton = spinBtnObj.AddComponent<Button>();
        spinBtnObj.GetComponent<RectTransform>().anchoredPosition = new Vector2(350, -450);
        spinBtnObj.GetComponent<RectTransform>().sizeDelta = new Vector2(250, 100);
        
        GameObject spinTextObj = new GameObject("Text");
        spinTextObj.transform.SetParent(spinBtnObj.transform, false);
        Text spinText = spinTextObj.AddComponent<Text>();
        spinText.text = "SPIN";
        spinText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        spinText.fontSize = 40;
        spinText.color = Color.black;
        spinText.alignment = TextAnchor.MiddleCenter;
        spinTextObj.GetComponent<RectTransform>().sizeDelta = new Vector2(250, 100);

        // Bind Button Event properly for UnityEvent
        UnityEditor.Events.UnityEventTools.AddPersistentListener(spinButton.onClick, slotManager.OnSpinButtonClicked);

        // Result Popup
        GameObject popupObj = new GameObject("ResultPopup");
        popupObj.transform.SetParent(canvasObj.transform, false);
        Image popupImg = popupObj.AddComponent<Image>();
        popupImg.sprite = Resources.Load<Sprite>("Sprites/popup");
        popupImg.color = new Color(0, 0, 0, 0.8f);
        RectTransform popupRect = popupObj.GetComponent<RectTransform>();
        popupRect.sizeDelta = new Vector2(800, 400);

        GameObject resTextObj = new GameObject("ResultText");
        resTextObj.transform.SetParent(popupObj.transform, false);
        Text resText = resTextObj.AddComponent<Text>();
        resText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        resText.fontSize = 60;
        resText.color = Color.yellow;
        resText.alignment = TextAnchor.MiddleCenter;
        resTextObj.GetComponent<RectTransform>().sizeDelta = new Vector2(800, 400);
        
        popupObj.SetActive(false);

        // Assign UI Manager references
        uiManager.creditsText = creditsText;
        uiManager.betText = betText;
        uiManager.spinButton = spinButton;
        uiManager.resultPopup = popupObj;
        uiManager.resultText = resText;

        Debug.Log("Slot Machine Scene created successfully!");
    }
}
#endif
