using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SoulsLike.Editor
{
    public static class BonfireMenuUIBuilder
    {
        const string CanvasName = "GameCanvas";
        const string EventSystemName = "EventSystem";
        const string UIManagerName = "UIManager";
        const string BonfirePanelName = "BonfireMenuPanel";
        const string InteractPromptName = "InteractPrompt";

        [MenuItem("SoulsLike/Builder/Setup Bonfire Menu UI")]
        public static void SetupBonfireMenuUI()
        {
            var canvas = FindOrCreateCanvas();
            FindOrCreateEventSystem();

            var uiManagerObject = FindOrCreateUIManagerObject(canvas.transform);
            var uiManager = uiManagerObject.GetComponent<UIManager>() ?? Undo.AddComponent<UIManager>(uiManagerObject);

            var interactPrompt = FindOrCreateInteractPrompt(canvas.transform);
            var bonfireMenu = FindOrCreateBonfireMenu(canvas.transform);

            BindUIManager(uiManager, interactPrompt, bonfireMenu);
            Selection.activeGameObject = bonfireMenu.gameObject;
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log("Bonfire Menu UI setup complete.");
        }

        static Canvas FindOrCreateCanvas()
        {
            var canvas = Object.FindObjectOfType<Canvas>();
            if (canvas)
                return canvas;

            var go = new GameObject(CanvasName, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Undo.RegisterCreatedObjectUndo(go, "Create Game Canvas");
            canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            return canvas;
        }

        static void FindOrCreateEventSystem()
        {
            if (Object.FindObjectOfType<EventSystem>())
                return;

            var go = new GameObject(EventSystemName, typeof(EventSystem), typeof(StandaloneInputModule));
            Undo.RegisterCreatedObjectUndo(go, "Create EventSystem");
        }

        static GameObject FindOrCreateUIManagerObject(Transform parent)
        {
            var existing = GameObject.Find(UIManagerName);
            if (existing)
                return existing;

            var go = new GameObject(UIManagerName, typeof(RectTransform), typeof(UIManager));
            Undo.RegisterCreatedObjectUndo(go, "Create UIManager");
            go.transform.SetParent(parent, false);
            return go;
        }

        static TextMeshProUGUI FindOrCreateInteractPrompt(Transform parent)
        {
            var existing = parent.Find(InteractPromptName);
            if (existing)
                return existing.GetComponent<TextMeshProUGUI>();

            var text = CreateText(InteractPromptName, parent, new Vector2(0.5f, 0.15f), new Vector2(0.5f, 0.15f), new Vector2(0f, 0f), 36f, TextAlignmentOptions.Center);
            text.text = "Rest [E]";
            text.gameObject.SetActive(false);
            return text;
        }

        static BonfireMenuUI FindOrCreateBonfireMenu(Transform parent)
        {
            var existing = parent.Find(BonfirePanelName);
            if (existing)
                return existing.GetComponent<BonfireMenuUI>();

            var panel = new GameObject(BonfirePanelName, typeof(RectTransform), typeof(Image), typeof(BonfireMenuUI));
            Undo.RegisterCreatedObjectUndo(panel, "Create Bonfire Menu Panel");
            panel.transform.SetParent(parent, false);

            var panelRect = panel.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.pivot = new Vector2(0.5f, 0.5f);
            panelRect.sizeDelta = new Vector2(720f, 1300f);
            panelRect.anchoredPosition = Vector2.zero;

            var panelImage = panel.GetComponent<Image>();
            panelImage.color = new Color(0.08f, 0.08f, 0.08f, 0.92f);

            var title = CreateText("TitleText", panel.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -35f), 42f, TextAlignmentOptions.Center);
            title.text = "Bonfire";

            var runes = CreateText("RunesText", panel.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -95f), 30f, TextAlignmentOptions.Center);
            var level = CreateText("LevelText", panel.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -135f), 30f, TextAlignmentOptions.Center);
            var cost = CreateText("LevelCostText", panel.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -175f), 30f, TextAlignmentOptions.Center);
            var points = CreateText("PointsText", panel.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -215f), 30f, TextAlignmentOptions.Center);
            var vigor = CreateText("VigorText", panel.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -315f), 28f, TextAlignmentOptions.Center);
            var endurance = CreateText("EnduranceText", panel.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -365f), 28f, TextAlignmentOptions.Center);
            var strength = CreateText("StrengthText", panel.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -415f), 28f, TextAlignmentOptions.Center);
            var dexterity = CreateText("DexterityText", panel.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -465f), 28f, TextAlignmentOptions.Center);

            runes.text = "Runes: 0";
            level.text = "Level: 1";
            cost.text = "Level Up Cost: 0";
            points.text = "Unspent Points: 0";
            vigor.text = "Vigor: 10";
            endurance.text = "Endurance: 10";
            strength.text = "Strength: 10";
            dexterity.text = "Dexterity: 10";

            var levelUpButton = CreateButton("LevelUpButton", "Level Up", panel.transform, new Vector2(0f, -255f), new Vector2(260f, 50f));
            var vigorButton = CreateButton("VigorButton", "+ Vigor", panel.transform, new Vector2(0f, -535f), new Vector2(220f, 44f));
            var enduranceButton = CreateButton("EnduranceButton", "+ Endurance", panel.transform, new Vector2(0f, -585f), new Vector2(220f, 44f));
            var strengthButton = CreateButton("StrengthButton", "+ Strength", panel.transform, new Vector2(0f, -635f), new Vector2(220f, 44f));
            var dexterityButton = CreateButton("DexterityButton", "+ Dexterity", panel.transform, new Vector2(0f, -685f), new Vector2(220f, 44f));
            var equippedWeapon = CreateText("EquippedWeaponText", panel.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -765f), 26f, TextAlignmentOptions.Center);
            var rightHandSelection = CreateText("RightHandSelectionText", panel.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -815f), 24f, TextAlignmentOptions.Center);
            var previousRightHandButton = CreateButton("PreviousRightHandButton", "<", panel.transform, new Vector2(-180f, -865f), new Vector2(70f, 42f));
            var nextRightHandButton = CreateButton("NextRightHandButton", ">", panel.transform, new Vector2(180f, -865f), new Vector2(70f, 42f));
            var equipRightHandButton = CreateButton("EquipRightHandButton", "Equip Right Hand", panel.transform, new Vector2(0f, -865f), new Vector2(220f, 42f));
            var quickConsumable = CreateText("QuickConsumableText", panel.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -925f), 26f, TextAlignmentOptions.Center);
            var quickConsumableSelection = CreateText("QuickConsumableSelectionText", panel.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -975f), 24f, TextAlignmentOptions.Center);
            var previousQuickConsumableButton = CreateButton("PreviousQuickConsumableButton", "<", panel.transform, new Vector2(-180f, -1025f), new Vector2(70f, 42f));
            var nextQuickConsumableButton = CreateButton("NextQuickConsumableButton", ">", panel.transform, new Vector2(180f, -1025f), new Vector2(70f, 42f));
            var assignQuickConsumableButton = CreateButton("AssignQuickConsumableButton", "Set Quick Item", panel.transform, new Vector2(0f, -1025f), new Vector2(220f, 42f));
            var upgradeInfo = CreateText("UpgradeInfoText", panel.transform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -1100f), 22f, TextAlignmentOptions.Center);
            upgradeInfo.rectTransform.sizeDelta = new Vector2(640f, 80f);
            var upgradeWeaponButton = CreateButton("UpgradeWeaponButton", "Upgrade Weapon", panel.transform, new Vector2(0f, -1185f), new Vector2(260f, 48f));
            var closeButton = CreateButton("CloseButton", "Close", panel.transform, new Vector2(0f, -1245f), new Vector2(220f, 44f));

            var menu = panel.GetComponent<BonfireMenuUI>();
            BindBonfireMenu(menu, panel, title, runes, level, cost, points, vigor, endurance, strength, dexterity,
                equippedWeapon, rightHandSelection, quickConsumable, quickConsumableSelection, upgradeInfo,
                levelUpButton, vigorButton, enduranceButton, strengthButton, dexterityButton,
                previousRightHandButton, nextRightHandButton, equipRightHandButton,
                previousQuickConsumableButton, nextQuickConsumableButton, assignQuickConsumableButton,
                upgradeWeaponButton, closeButton);

            var root = panel.GetComponent<RectTransform>();
            root.sizeDelta = new Vector2(720f, 1320f);
            return menu;
        }

        static TextMeshProUGUI CreateText(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition, float fontSize, TextAlignmentOptions alignment)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            Undo.RegisterCreatedObjectUndo(go, "Create TMP Text");
            go.transform.SetParent(parent, false);

            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(480f, 40f);
            rect.anchoredPosition = anchoredPosition;

            var text = go.GetComponent<TextMeshProUGUI>();
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = Color.white;
            text.text = name;
            return text;
        }

        static Button CreateButton(string name, string label, Transform parent, Vector2 anchoredPosition, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            Undo.RegisterCreatedObjectUndo(go, "Create Button");
            go.transform.SetParent(parent, false);

            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size;
            rect.anchoredPosition = anchoredPosition;

            var image = go.GetComponent<Image>();
            image.color = new Color(0.22f, 0.22f, 0.22f, 1f);

            var button = go.GetComponent<Button>();
            var labelText = CreateText(name + "Label", go.transform, Vector2.zero, Vector2.one, Vector2.zero, 24f, TextAlignmentOptions.Center);
            labelText.text = label;
            labelText.rectTransform.offsetMin = Vector2.zero;
            labelText.rectTransform.offsetMax = Vector2.zero;
            return button;
        }

        static void BindUIManager(UIManager uiManager, TextMeshProUGUI interactPrompt, BonfireMenuUI bonfireMenu)
        {
            var serializedObject = new SerializedObject(uiManager);
            serializedObject.FindProperty("interactPrompt").objectReferenceValue = interactPrompt;
            serializedObject.FindProperty("bonfireMenu").objectReferenceValue = bonfireMenu;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(uiManager);
        }

        static void BindBonfireMenu(
            BonfireMenuUI menu,
            GameObject root,
            TextMeshProUGUI title,
            TextMeshProUGUI runes,
            TextMeshProUGUI level,
            TextMeshProUGUI cost,
            TextMeshProUGUI points,
            TextMeshProUGUI vigor,
            TextMeshProUGUI endurance,
            TextMeshProUGUI strength,
            TextMeshProUGUI dexterity,
            TextMeshProUGUI equippedWeapon,
            TextMeshProUGUI rightHandSelection,
            TextMeshProUGUI quickConsumable,
            TextMeshProUGUI quickConsumableSelection,
            TextMeshProUGUI upgradeInfo,
            Button levelUpButton,
            Button vigorButton,
            Button enduranceButton,
            Button strengthButton,
            Button dexterityButton,
            Button previousRightHandButton,
            Button nextRightHandButton,
            Button equipRightHandButton,
            Button previousQuickConsumableButton,
            Button nextQuickConsumableButton,
            Button assignQuickConsumableButton,
            Button upgradeWeaponButton,
            Button closeButton)
        {
            var serializedObject = new SerializedObject(menu);
            serializedObject.FindProperty("root").objectReferenceValue = root;
            serializedObject.FindProperty("titleText").objectReferenceValue = title;
            serializedObject.FindProperty("runesText").objectReferenceValue = runes;
            serializedObject.FindProperty("levelText").objectReferenceValue = level;
            serializedObject.FindProperty("levelCostText").objectReferenceValue = cost;
            serializedObject.FindProperty("pointsText").objectReferenceValue = points;
            serializedObject.FindProperty("vigorText").objectReferenceValue = vigor;
            serializedObject.FindProperty("enduranceText").objectReferenceValue = endurance;
            serializedObject.FindProperty("strengthText").objectReferenceValue = strength;
            serializedObject.FindProperty("dexterityText").objectReferenceValue = dexterity;
            serializedObject.FindProperty("equippedWeaponText").objectReferenceValue = equippedWeapon;
            serializedObject.FindProperty("rightHandSelectionText").objectReferenceValue = rightHandSelection;
            serializedObject.FindProperty("quickConsumableText").objectReferenceValue = quickConsumable;
            serializedObject.FindProperty("quickConsumableSelectionText").objectReferenceValue = quickConsumableSelection;
            serializedObject.FindProperty("upgradeInfoText").objectReferenceValue = upgradeInfo;
            serializedObject.FindProperty("levelUpButton").objectReferenceValue = levelUpButton;
            serializedObject.FindProperty("vigorButton").objectReferenceValue = vigorButton;
            serializedObject.FindProperty("enduranceButton").objectReferenceValue = enduranceButton;
            serializedObject.FindProperty("strengthButton").objectReferenceValue = strengthButton;
            serializedObject.FindProperty("dexterityButton").objectReferenceValue = dexterityButton;
            serializedObject.FindProperty("previousRightHandButton").objectReferenceValue = previousRightHandButton;
            serializedObject.FindProperty("nextRightHandButton").objectReferenceValue = nextRightHandButton;
            serializedObject.FindProperty("equipRightHandButton").objectReferenceValue = equipRightHandButton;
            serializedObject.FindProperty("previousQuickConsumableButton").objectReferenceValue = previousQuickConsumableButton;
            serializedObject.FindProperty("nextQuickConsumableButton").objectReferenceValue = nextQuickConsumableButton;
            serializedObject.FindProperty("assignQuickConsumableButton").objectReferenceValue = assignQuickConsumableButton;
            serializedObject.FindProperty("upgradeWeaponButton").objectReferenceValue = upgradeWeaponButton;
            serializedObject.FindProperty("closeButton").objectReferenceValue = closeButton;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(menu);
        }
    }
}
