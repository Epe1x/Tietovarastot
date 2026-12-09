using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// Luo valikosta Tools > Luo Leaderboard-skene uuden skenen Assets/Scenes/API.unity:
// Canvas, LeaderboardText, "Hae leaderboard" -painike ja LeaderboardManager kytkentöineen.
public static class LeaderboardSceneBuilder
{
    private const string ScenePath = "Assets/Scenes/API.unity";

    [MenuItem("Tools/Luo Leaderboard-skene")]
    private static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // Canvas
        var canvasGO = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGO.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        // EventSystem (Input System)
        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

        // LeaderboardText
        var textGO = new GameObject("LeaderboardText", typeof(RectTransform), typeof(TextMeshProUGUI));
        textGO.transform.SetParent(canvasGO.transform, false);
        var textRT = textGO.GetComponent<RectTransform>();
        textRT.anchorMin = textRT.anchorMax = new Vector2(0.5f, 1f);
        textRT.pivot = new Vector2(0.5f, 1f);
        textRT.anchoredPosition = new Vector2(0, -80);
        textRT.sizeDelta = new Vector2(800, 500);
        var text = textGO.GetComponent<TextMeshProUGUI>();
        text.text = "TOP 5";
        text.fontSize = 48;
        text.alignment = TextAlignmentOptions.Top;

        // Button "Hae leaderboard"
        var buttonGO = TMP_DefaultControls.CreateButton(new TMP_DefaultControls.Resources());
        buttonGO.name = "Hae leaderboard";
        buttonGO.transform.SetParent(canvasGO.transform, false);
        var btnRT = buttonGO.GetComponent<RectTransform>();
        btnRT.anchorMin = btnRT.anchorMax = new Vector2(0.5f, 0f);
        btnRT.pivot = new Vector2(0.5f, 0f);
        btnRT.anchoredPosition = new Vector2(0, 120);
        btnRT.sizeDelta = new Vector2(400, 100);
        var btnText = buttonGO.GetComponentInChildren<TextMeshProUGUI>();
        btnText.text = "Hae leaderboard";
        btnText.fontSize = 36;
        btnText.color = Color.black;

        // LeaderboardManager tyhjään GameObjectiin
        var managerGO = new GameObject("LeaderboardManager");
        var manager = managerGO.AddComponent<LeaderboardManager>();
        manager.leaderboardText = text;

        // Buttonin OnClick -> GetLeaderboard()
        UnityEventTools.AddPersistentListener(buttonGO.GetComponent<Button>().onClick, manager.GetLeaderboard);

        EditorSceneManager.SaveScene(scene, ScenePath);
        Debug.Log("Leaderboard-skene luotu: " + ScenePath);
    }
}
