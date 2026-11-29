using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Isthyl.Data;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

namespace Isthyl.UI
{
    /// <summary>
    /// Zero-setup prototype bootstrapper: drop on an empty GameObject and press Play.
    /// Generates Camera (if missing), EventSystem (Unity 6 InputSystem compatible),
    /// Canvas, Creation Screen, and Combat Screen purely with standard UnityEngine.UI.
    /// </summary>
    public class CombatPrototypeBootstrapper : MonoBehaviour
    {
        private Font _defaultFont;
        private Sprite _whiteSprite;

        private void Awake()
        {
            if (FindAnyObjectByType<CombatPrototypeUI>() != null)
            {
                Destroy(gameObject);
                return;
            }

            _defaultFont = ResolveRuntimeFont();
            _whiteSprite = CreateWhiteSprite();

            EnsureCamera();
            EnsureEventSystem();

            Canvas canvas = CreateRootCanvas();
            CombatUIViews views = BuildPrototypeUI(canvas.transform);

            var controller = gameObject.AddComponent<CombatPrototypeUI>();
            controller.Initialize(views);
        }

        private static Font ResolveRuntimeFont()
        {
            Font font = null;
            try
            {
                font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }
            catch
            {
                // Fallback below
            }

            if (font == null)
            {
                font = Font.CreateDynamicFontFromOSFont("Arial", 16);
            }
            return font;
        }

        private static Sprite CreateWhiteSprite()
        {
            var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            tex.SetPixels(new[] { Color.white, Color.white, Color.white, Color.white });
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, 2, 2), new Vector2(0.5f, 0.5f));
        }

        private static void EnsureCamera()
        {
            if (Camera.main != null) return;

            var camGo = new GameObject("Prototype Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.08f, 0.09f, 0.13f, 1f);
            camGo.AddComponent<AudioListener>();
        }

        private static void EnsureEventSystem()
        {
            if (FindAnyObjectByType<EventSystem>() != null) return;

            var esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();

#if ENABLE_INPUT_SYSTEM
            esGo.AddComponent<InputSystemUIInputModule>();
#else
            esGo.AddComponent<StandaloneInputModule>();
#endif
        }

        private Canvas CreateRootCanvas()
        {
            var canvasGo = new GameObject("IsthylPrototypeCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;

            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            return canvas;
        }

        private CombatUIViews BuildPrototypeUI(Transform canvasRoot)
        {
            var views = new CombatUIViews
            {
                DefaultFont = _defaultFont,
                WhiteSprite = _whiteSprite
            };

            // Fullscreen dark backdrop
            CreatePanel(canvasRoot, "Backdrop", Vector2.zero, Vector2.one, new Color(0.07f, 0.08f, 0.12f, 1f));

            views.CreationPanel = BuildCreationScreen(canvasRoot, views);
            views.CombatPanel = BuildCombatScreen(canvasRoot, views);
            views.CombatPanel.SetActive(false);

            return views;
        }

        private GameObject BuildCreationScreen(Transform parent, CombatUIViews views)
        {
            GameObject root = CreatePanel(parent, "CreationScreen", Vector2.zero, Vector2.one, new Color(0.08f, 0.09f, 0.13f, 1f));

            // Title bar
            GameObject header = CreatePanel(root.transform, "Header", new Vector2(0.02f, 0.90f), new Vector2(0.98f, 0.98f), new Color(0.12f, 0.14f, 0.20f, 1f));
            CreateText(header.transform, "Title", "ISTHYL — CREACIÓN DE REENCARNADO (PROTOTIPO DE COMBATE)", 22, TextAnchor.MiddleCenter, new Color(0.95f, 0.85f, 0.55f), FontStyle.Bold);

            // Left Column (scrollable options)
            GameObject leftContainer = CreatePanel(root.transform, "OptionsScrollArea", new Vector2(0.02f, 0.03f), new Vector2(0.60f, 0.88f), new Color(0.11f, 0.13f, 0.18f, 1f));
            var scroll = CreateScrollContainer(leftContainer.transform, out Transform optionsContent, 8f);

            // Name input row
            GameObject nameRow = CreateVerticalGroupBlock(optionsContent, "NameBlock", 58);
            CreateFixedText(nameRow.transform, "NameLabel", "Nombre del Reencarnado:", 14, new Color(0.85f, 0.88f, 0.95f), 20, FontStyle.Bold);
            views.NameInput = CreateInputField(nameRow.transform, "Kaelen");

            // Class row
            GameObject classBlock = CreateVerticalGroupBlock(optionsContent, "ClassBlock", 66);
            CreateFixedText(classBlock.transform, "ClassLabel", "1. Clase (Camino de Poder):", 14, new Color(0.95f, 0.85f, 0.55f), 22, FontStyle.Bold);
            Transform classRow = CreateHorizontalRow(classBlock.transform, 36);
            views.ClassButtons[ClassType.Warrior] = CreateButton(classRow, "Guerrero (Camino del Aura)", 13);
            views.ClassButtons[ClassType.Mage] = CreateButton(classRow, "Mago (Camino del Arcano)", 13);

            // Affinities (Mage only)
            views.AffinitiesSection = CreateVerticalGroupBlock(optionsContent, "AffinitiesBlock", 104);
            views.AffinitiesTitle = CreateFixedText(views.AffinitiesSection.transform, "AffTitle", "2. Afinidades Elementales (hasta 4):", 14, new Color(0.55f, 0.85f, 0.98f), 22, FontStyle.Bold);
            Transform affRow1 = CreateHorizontalRow(views.AffinitiesSection.transform, 34);
            Transform affRow2 = CreateHorizontalRow(views.AffinitiesSection.transform, 34);
            ElementType[] allElements = (ElementType[])Enum.GetValues(typeof(ElementType));
            for (int i = 0; i < allElements.Length; i++)
            {
                Transform targetRow = i < 4 ? affRow1 : affRow2;
                ElementType el = allElements[i];
                views.AffinityButtons[el] = CreateButton(targetRow, IsthylCatalog.GetElementName(el), 12);
            }

            // Origin
            GameObject originBlock = CreateVerticalGroupBlock(optionsContent, "OriginBlock", 92);
            CreateFixedText(originBlock.transform, "OriginLabel", "3. Origen de Reencarnación:", 14, new Color(0.95f, 0.85f, 0.55f), 22, FontStyle.Bold);
            Transform originRow = CreateHorizontalRow(originBlock.transform, 36);
            views.OriginButtons[OriginType.Noble] = CreateButton(originRow, "Noble", 13);
            views.OriginButtons[OriginType.Merchant] = CreateButton(originRow, "Mercader", 13);
            views.OriginButtons[OriginType.Peasant] = CreateButton(originRow, "Campesino", 13);
            views.OriginSummaryText = CreateFixedText(originBlock.transform, "OriginSummary", "", 12, new Color(0.75f, 0.90f, 0.80f), 24, FontStyle.Normal);

            // Reincarnation Ability
            GameObject abilityBlock = CreateVerticalGroupBlock(optionsContent, "AbilityBlock", 104);
            CreateFixedText(abilityBlock.transform, "AbilityLabel", "4. Habilidad de Reencarnado:", 14, new Color(0.95f, 0.85f, 0.55f), 22, FontStyle.Bold);
            Transform abRow1 = CreateHorizontalRow(abilityBlock.transform, 35);
            Transform abRow2 = CreateHorizontalRow(abilityBlock.transform, 35);
            views.AbilityButtons[ReincarnationAbilityType.TimeControl] = CreateButton(abRow1, "Control del Tiempo", 12);
            views.AbilityButtons[ReincarnationAbilityType.BeastDominion] = CreateButton(abRow1, "Dominio y Control de Bestias", 12);
            views.AbilityButtons[ReincarnationAbilityType.BestialDivineBody] = CreateButton(abRow2, "Cuerpo Divino Bestial", 12);
            views.AbilityButtons[ReincarnationAbilityType.AbsoluteArsenalMastery] = CreateButton(abRow2, "Maestría del Arsenal Absoluto", 12);

            // Sub-selection: Lineage
            views.LineageSection = CreateVerticalGroupBlock(optionsContent, "LineageBlock", 66);
            CreateFixedText(views.LineageSection.transform, "LineageLabel", "Sub-elección Linaje Bestial:", 13, new Color(0.95f, 0.72f, 0.45f), 20, FontStyle.Bold);
            Transform linRow = CreateHorizontalRow(views.LineageSection.transform, 34);
            views.LineageButtons[BeastLineageType.Kitsune] = CreateButton(linRow, "Kitsune (Mágica)", 12);
            views.LineageButtons[BeastLineageType.Basilisk] = CreateButton(linRow, "Basilisco (Tanque)", 12);
            views.LineageButtons[BeastLineageType.Worg] = CreateButton(linRow, "Huargo (Ágil)", 12);

            // Sub-selection: Arsenal Path
            views.ArsenalPathSection = CreateVerticalGroupBlock(optionsContent, "ArsenalBlock", 66);
            CreateFixedText(views.ArsenalPathSection.transform, "ArsenalLabel", "Sub-elección Vía del Arsenal:", 13, new Color(0.95f, 0.72f, 0.45f), 20, FontStyle.Bold);
            Transform arsRow = CreateHorizontalRow(views.ArsenalPathSection.transform, 34);
            views.ArsenalPathButtons[ArsenalPathType.Offensive] = CreateButton(arsRow, "Vía Ofensiva", 12);
            views.ArsenalPathButtons[ArsenalPathType.Defensive] = CreateButton(arsRow, "Vía Defensiva", 12);
            views.ArsenalPathButtons[ArsenalPathType.Versatile] = CreateButton(arsRow, "Vía Versátil", 12);

            // Level test slider (0 = Natural 1/2, or 1..50 to test all rank tiers)
            GameObject levelBlock = CreateVerticalGroupBlock(optionsContent, "LevelBlock", 60);
            views.TestLevelLabel = CreateFixedText(levelBlock.transform, "LevelLabel", "Nivel de inicio: Natural", 13, new Color(0.85f, 0.88f, 0.95f), 22, FontStyle.Bold);
            views.TestLevelSlider = CreateSlider(levelBlock.transform);

            // Enemy choice
            GameObject enemyBlock = CreateVerticalGroupBlock(optionsContent, "EnemyBlock", 100);
            CreateFixedText(enemyBlock.transform, "EnemyLabel", "5. Enemigo de Prueba Inicial (nivel equivalente):", 14, new Color(0.95f, 0.85f, 0.55f), 22, FontStyle.Bold);
            Transform enRow1 = CreateHorizontalRow(enemyBlock.transform, 34);
            Transform enRow2 = CreateHorizontalRow(enemyBlock.transform, 34);
            var enemies = IsthylCatalog.CreateTestEnemies();
            for (int i = 0; i < enemies.Count; i++)
            {
                Transform row = i < 2 ? enRow1 : enRow2;
                views.EnemyChoiceButtons[i] = CreateButton(row, enemies[i].Name, 12);
            }

            // Force scroll to top
            Canvas.ForceUpdateCanvases();
            scroll.verticalNormalizedPosition = 1f;

            // Right Column (Preview + Start Button)
            GameObject rightContainer = CreatePanel(root.transform, "PreviewPanel", new Vector2(0.62f, 0.03f), new Vector2(0.98f, 0.88f), new Color(0.11f, 0.13f, 0.18f, 1f));
            CreatePanelHeader(rightContainer.transform, "Resumen del Personaje", new Color(0.16f, 0.20f, 0.28f, 1f));

            GameObject previewTextGo = new GameObject("PreviewText", typeof(RectTransform), typeof(Text));
            previewTextGo.transform.SetParent(rightContainer.transform, false);
            var previewRect = previewTextGo.GetComponent<RectTransform>();
            previewRect.anchorMin = new Vector2(0.04f, 0.16f);
            previewRect.anchorMax = new Vector2(0.96f, 0.89f);
            previewRect.offsetMin = Vector2.zero;
            previewRect.offsetMax = Vector2.zero;
            views.CreationPreviewText = previewTextGo.GetComponent<Text>();
            views.CreationPreviewText.font = _defaultFont;
            views.CreationPreviewText.fontSize = 14;
            views.CreationPreviewText.supportRichText = true;
            views.CreationPreviewText.color = new Color(0.90f, 0.92f, 0.96f);
            views.CreationPreviewText.alignment = TextAnchor.UpperLeft;

            views.StartCombatButton = CreateStandaloneButton(rightContainer.transform, "StartCombatBtn", "¡Iniciar Combate!",
                new Vector2(0.06f, 0.03f), new Vector2(0.94f, 0.13f), new Color(0.18f, 0.56f, 0.34f, 1f), 18);

            return root;
        }

        private GameObject BuildCombatScreen(Transform parent, CombatUIViews views)
        {
            GameObject root = CreatePanel(parent, "CombatScreen", Vector2.zero, Vector2.one, new Color(0.07f, 0.08f, 0.12f, 1f));

            // Top bar (0.88 .. 0.98)
            GameObject topBar = CreatePanel(root.transform, "TopBar", new Vector2(0.015f, 0.88f), new Vector2(0.985f, 0.98f), new Color(0.12f, 0.14f, 0.20f, 1f));
            views.RoundHeaderText = CreatePositionedText(topBar.transform, "RoundHeader", "", new Vector2(0.01f, 0.50f), new Vector2(0.46f, 0.96f), 15, TextAnchor.MiddleLeft, new Color(0.95f, 0.86f, 0.55f), FontStyle.Bold);
            views.TurnOrderText = CreatePositionedText(topBar.transform, "TurnOrder", "", new Vector2(0.01f, 0.04f), new Vector2(0.46f, 0.50f), 12, TextAnchor.MiddleLeft, new Color(0.75f, 0.85f, 0.95f), FontStyle.Normal);

            // Enemy switcher in top bar
            GameObject switchArea = CreatePanel(topBar.transform, "EnemySwitchArea", new Vector2(0.47f, 0.10f), new Vector2(0.84f, 0.90f), new Color(0, 0, 0, 0));
            var switchLayout = switchArea.AddComponent<HorizontalLayoutGroup>();
            switchLayout.spacing = 4f;
            switchLayout.childControlWidth = true;
            switchLayout.childControlHeight = true;
            switchLayout.childForceExpandWidth = true;
            switchLayout.childForceExpandHeight = true;

            var enemies = IsthylCatalog.CreateTestEnemies();
            for (int i = 0; i < enemies.Count; i++)
            {
                string shortLabel = enemies[i].Category == EnemyCategory.BossBeast
                    ? "Jefe"
                    : (enemies[i].Category == EnemyCategory.Beast ? "Bestia" : (enemies[i].CombatStyle == ClassType.Mage ? "Mago" : "Humanoide"));
                views.CombatEnemySwitchButtons.Add(CreateButton(switchArea.transform, $"vs {shortLabel}", 12));
            }

            views.ReturnToCreationButton = CreateStandaloneButton(topBar.transform, "NewCharBtn", "Nuevo Personaje",
                new Vector2(0.85f, 0.12f), new Vector2(0.99f, 0.88f), new Color(0.32f, 0.24f, 0.24f, 1f), 13);

            // Middle Cards (0.50 .. 0.86)
            // Player Card (Left)
            GameObject playerCard = CreatePanel(root.transform, "PlayerCard", new Vector2(0.015f, 0.50f), new Vector2(0.495f, 0.865f), new Color(0.11f, 0.14f, 0.19f, 1f));
            views.PlayerNameText = CreatePositionedText(playerCard.transform, "PName", "", new Vector2(0.03f, 0.84f), new Vector2(0.97f, 0.97f), 17, TextAnchor.MiddleLeft, Color.white, FontStyle.Bold);
            views.PlayerMetaText = CreatePositionedText(playerCard.transform, "PMeta", "", new Vector2(0.03f, 0.72f), new Vector2(0.97f, 0.84f), 12, TextAnchor.MiddleLeft, new Color(0.75f, 0.82f, 0.92f), FontStyle.Normal);
            views.PlayerSoulChargesText = CreatePositionedText(playerCard.transform, "PSoul", "", new Vector2(0.03f, 0.61f), new Vector2(0.97f, 0.72f), 13, TextAnchor.MiddleLeft, new Color(0.45f, 0.95f, 0.55f), FontStyle.Bold);

            CreateProgressBar(playerCard.transform, "PHpBar", new Vector2(0.03f, 0.48f), new Vector2(0.97f, 0.60f), new Color(0.22f, 0.68f, 0.34f, 1f), out views.PlayerHpFill, out _, out views.PlayerHpText);
            CreateProgressBar(playerCard.transform, "PResBar", new Vector2(0.03f, 0.35f), new Vector2(0.97f, 0.46f), new Color(0.22f, 0.52f, 0.85f, 1f), out views.PlayerResFill, out _, out views.PlayerResText);

            views.PlayerStatsText = CreatePositionedText(playerCard.transform, "PStats", "", new Vector2(0.03f, 0.18f), new Vector2(0.97f, 0.34f), 12, TextAnchor.UpperLeft, new Color(0.88f, 0.90f, 0.95f), FontStyle.Normal);
            views.PlayerStatusesText = CreatePositionedText(playerCard.transform, "PStatus", "", new Vector2(0.03f, 0.09f), new Vector2(0.97f, 0.18f), 12, TextAnchor.MiddleLeft, new Color(0.98f, 0.76f, 0.38f), FontStyle.Bold);
            views.PlayerBeastsText = CreatePositionedText(playerCard.transform, "PBeasts", "", new Vector2(0.03f, 0.01f), new Vector2(0.97f, 0.09f), 11, TextAnchor.MiddleLeft, new Color(0.70f, 0.88f, 0.95f), FontStyle.Normal);

            // Enemy Card (Right)
            GameObject enemyCard = CreatePanel(root.transform, "EnemyCard", new Vector2(0.505f, 0.50f), new Vector2(0.985f, 0.865f), new Color(0.14f, 0.11f, 0.15f, 1f));
            views.EnemyNameText = CreatePositionedText(enemyCard.transform, "EName", "", new Vector2(0.03f, 0.84f), new Vector2(0.97f, 0.97f), 17, TextAnchor.MiddleLeft, new Color(1f, 0.86f, 0.82f), FontStyle.Bold);
            views.EnemyMetaText = CreatePositionedText(enemyCard.transform, "EMeta", "", new Vector2(0.03f, 0.72f), new Vector2(0.97f, 0.84f), 12, TextAnchor.MiddleLeft, new Color(0.88f, 0.76f, 0.82f), FontStyle.Normal);

            CreateProgressBar(enemyCard.transform, "EHpBar", new Vector2(0.03f, 0.54f), new Vector2(0.97f, 0.68f), new Color(0.78f, 0.22f, 0.22f, 1f), out views.EnemyHpFill, out views.EnemyHpFillImage, out views.EnemyHpText);
            views.EnemyCaptureBadgeText = CreatePositionedText(enemyCard.transform, "ECaptureBadge", "", new Vector2(0.03f, 0.40f), new Vector2(0.97f, 0.53f), 13, TextAnchor.MiddleLeft, new Color(0.95f, 0.75f, 0.20f), FontStyle.Bold);
            views.EnemyStatsText = CreatePositionedText(enemyCard.transform, "EStats", "", new Vector2(0.03f, 0.18f), new Vector2(0.97f, 0.38f), 12, TextAnchor.UpperLeft, new Color(0.92f, 0.88f, 0.92f), FontStyle.Normal);
            views.EnemyStatusesText = CreatePositionedText(enemyCard.transform, "EStatus", "", new Vector2(0.03f, 0.04f), new Vector2(0.97f, 0.17f), 12, TextAnchor.MiddleLeft, new Color(0.98f, 0.76f, 0.38f), FontStyle.Bold);

            // Lower Left: Scrollable Combat Log (0.02 .. 0.48)
            GameObject logPanel = CreatePanel(root.transform, "CombatLogPanel", new Vector2(0.015f, 0.02f), new Vector2(0.495f, 0.485f), new Color(0.09f, 0.10f, 0.14f, 1f));
            CreatePanelHeader(logPanel.transform, "Bitácora de Combate", new Color(0.14f, 0.16f, 0.22f, 1f));

            GameObject logScrollArea = CreatePanel(logPanel.transform, "LogScrollArea", new Vector2(0.02f, 0.02f), new Vector2(0.98f, 0.88f), new Color(0.06f, 0.07f, 0.10f, 1f));
            views.LogScrollRect = CreateScrollContainer(logScrollArea.transform, out Transform logContent, 4f);

            GameObject logTextGo = new GameObject("LogText", typeof(RectTransform), typeof(Text), typeof(ContentSizeFitter));
            logTextGo.transform.SetParent(logContent, false);
            views.LogText = logTextGo.GetComponent<Text>();
            views.LogText.font = _defaultFont;
            views.LogText.fontSize = 12;
            views.LogText.supportRichText = true;
            views.LogText.color = new Color(0.88f, 0.90f, 0.94f);
            views.LogText.alignment = TextAnchor.UpperLeft;
            views.LogText.horizontalOverflow = HorizontalWrapMode.Wrap;
            views.LogText.verticalOverflow = VerticalWrapMode.Overflow;
            logTextGo.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            // Lower Right: 5 Main Actions + Submenu (0.505 .. 0.985)
            GameObject rightPanel = CreatePanel(root.transform, "ActionsAndSubmenu", new Vector2(0.505f, 0.02f), new Vector2(0.985f, 0.485f), new Color(0.10f, 0.12f, 0.17f, 1f));

            // 5 main action buttons bar at top of rightPanel
            GameObject actionBar = CreatePanel(rightPanel.transform, "MainActions", new Vector2(0.02f, 0.79f), new Vector2(0.98f, 0.97f), new Color(0, 0, 0, 0));
            var actionLayout = actionBar.AddComponent<HorizontalLayoutGroup>();
            actionLayout.spacing = 6f;
            actionLayout.childControlWidth = true;
            actionLayout.childControlHeight = true;
            actionLayout.childForceExpandWidth = true;
            actionLayout.childForceExpandHeight = true;

            views.AttackButton = CreateButton(actionBar.transform, "Atacar", 13, out _);
            views.SkillsButton = CreateButton(actionBar.transform, "Habilidades", 13, out _);
            views.SpellsButton = CreateButton(actionBar.transform, "Hechizos", 13, out views.SpellsButtonText);
            views.BackpackButton = CreateButton(actionBar.transform, "Mochila", 13, out _);
            views.FleeButton = CreateButton(actionBar.transform, "Huir", 13, out views.FleeButtonText);

            // Submenu Title + Scroll List
            views.SubmenuTitleText = CreatePositionedText(rightPanel.transform, "SubmenuTitle", "Habilidades",
                new Vector2(0.02f, 0.69f), new Vector2(0.98f, 0.78f), 13, TextAnchor.MiddleLeft, new Color(0.95f, 0.85f, 0.55f), FontStyle.Bold);

            GameObject subScrollArea = CreatePanel(rightPanel.transform, "SubmenuArea", new Vector2(0.02f, 0.02f), new Vector2(0.98f, 0.68f), new Color(0.07f, 0.08f, 0.11f, 1f));
            views.SubmenuScrollRect = CreateScrollContainer(subScrollArea.transform, out views.SubmenuContent, 6f);

            return root;
        }

        // =========================================================================
        // Reusable UI Builder Helpers
        // =========================================================================

        private GameObject CreatePanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            var img = go.GetComponent<Image>();
            img.sprite = _whiteSprite;
            img.color = color;
            return go;
        }

        private void CreatePanelHeader(Transform parent, string title, Color bg)
        {
            GameObject header = CreatePanel(parent, "Header", new Vector2(0f, 0.89f), new Vector2(1f, 1f), bg);
            CreateText(header.transform, "HeaderLabel", title, 14, TextAnchor.MiddleCenter, new Color(0.95f, 0.86f, 0.55f), FontStyle.Bold);
        }

        private Text CreateText(Transform parent, string name, string content, int size, TextAnchor anchor, Color color, FontStyle style)
        {
            return CreatePositionedText(parent, name, content, Vector2.zero, Vector2.one, size, anchor, color, style);
        }

        private Text CreatePositionedText(Transform parent, string name, string content, Vector2 min, Vector2 max, int size, TextAnchor anchor, Color color, FontStyle style)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var txt = go.GetComponent<Text>();
            txt.font = _defaultFont;
            txt.text = content;
            txt.fontSize = size;
            txt.alignment = anchor;
            txt.color = color;
            txt.fontStyle = style;
            txt.supportRichText = true;
            txt.raycastTarget = false;
            return txt;
        }

        private Text CreateFixedText(Transform parent, string name, string content, int size, Color color, float height, FontStyle style)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            var layout = go.GetComponent<LayoutElement>();
            layout.minHeight = height;
            layout.preferredHeight = height;

            var txt = go.GetComponent<Text>();
            txt.font = _defaultFont;
            txt.text = content;
            txt.fontSize = size;
            txt.color = color;
            txt.fontStyle = style;
            txt.alignment = TextAnchor.MiddleLeft;
            txt.raycastTarget = false;
            return txt;
        }

        private GameObject CreateVerticalGroupBlock(Transform parent, string name, float minHeight)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            var vlg = go.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 4f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var layout = go.GetComponent<LayoutElement>();
            layout.minHeight = minHeight;
            return go;
        }

        private Transform CreateHorizontalRow(Transform parent, float height)
        {
            var go = new GameObject("Row", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            var hlg = go.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 6f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;

            var layout = go.GetComponent<LayoutElement>();
            layout.minHeight = height;
            layout.preferredHeight = height;
            return go.transform;
        }

        private Button CreateButton(Transform parent, string label, int fontSize)
        {
            return CreateButton(parent, label, fontSize, out _);
        }

        private Button CreateButton(Transform parent, string label, int fontSize, out Text textComponent)
        {
            var go = new GameObject("Btn_" + label, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.sprite = _whiteSprite;
            img.color = new Color(0.18f, 0.21f, 0.27f, 1f);

            var btn = go.GetComponent<Button>();
            btn.targetGraphic = img;

            textComponent = CreateText(go.transform, "Label", label, fontSize, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            return btn;
        }

        private Button CreateStandaloneButton(Transform parent, string name, string label, Vector2 min, Vector2 max, Color bgColor, int fontSize)
        {
            var go = CreatePanel(parent, name, min, max, bgColor);
            var btn = go.AddComponent<Button>();
            btn.targetGraphic = go.GetComponent<Image>();
            CreateText(go.transform, "Label", label, fontSize, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
            return btn;
        }

        private InputField CreateInputField(Transform parent, string initialText)
        {
            var go = new GameObject("NameInput", typeof(RectTransform), typeof(Image), typeof(InputField), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            var layout = go.GetComponent<LayoutElement>();
            layout.minHeight = 32;
            layout.preferredHeight = 32;

            var img = go.GetComponent<Image>();
            img.sprite = _whiteSprite;
            img.color = new Color(0.16f, 0.19f, 0.25f, 1f);

            Text textComp = CreatePositionedText(go.transform, "Text", initialText, new Vector2(0.02f, 0f), new Vector2(0.98f, 1f), 14, TextAnchor.MiddleLeft, Color.white, FontStyle.Normal);
            textComp.supportRichText = false;

            var input = go.GetComponent<InputField>();
            input.targetGraphic = img;
            input.textComponent = textComp;
            input.text = initialText;
            return input;
        }

        private Slider CreateSlider(Transform parent)
        {
            var go = new GameObject("LevelSlider", typeof(RectTransform), typeof(Slider), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            var layout = go.GetComponent<LayoutElement>();
            layout.minHeight = 28;
            layout.preferredHeight = 28;

            GameObject bg = CreatePanel(go.transform, "Background", new Vector2(0f, 0.25f), new Vector2(1f, 0.75f), new Color(0.18f, 0.20f, 0.26f, 1f));
            bg.GetComponent<Image>().raycastTarget = false;
            GameObject fillArea = CreatePanel(go.transform, "FillArea", new Vector2(0f, 0.25f), new Vector2(1f, 0.75f), new Color(0, 0, 0, 0));
            fillArea.GetComponent<Image>().raycastTarget = false;
            GameObject fill = CreatePanel(fillArea.transform, "Fill", Vector2.zero, Vector2.one, new Color(0.24f, 0.56f, 0.82f, 1f));
            fill.GetComponent<Image>().raycastTarget = false;

            GameObject handleArea = CreatePanel(go.transform, "HandleArea", Vector2.zero, Vector2.one, new Color(0, 0, 0, 0));
            handleArea.GetComponent<Image>().raycastTarget = false;
            GameObject handle = new GameObject("Handle", typeof(RectTransform), typeof(Image));
            handle.transform.SetParent(handleArea.transform, false);
            var handleRect = handle.GetComponent<RectTransform>();
            handleRect.sizeDelta = new Vector2(18f, 26f);
            var handleImg = handle.GetComponent<Image>();
            handleImg.sprite = _whiteSprite;
            handleImg.color = new Color(0.95f, 0.85f, 0.55f, 1f);

            var slider = go.GetComponent<Slider>();
            slider.fillRect = fill.GetComponent<RectTransform>();
            slider.handleRect = handleRect;
            slider.targetGraphic = handleImg;
            slider.direction = Slider.Direction.LeftToRight;
            return slider;
        }

        private void CreateProgressBar(Transform parent, string name, Vector2 min, Vector2 max, Color fillColor,
            out RectTransform fillRect, out Image fillImage, out Text labelText)
        {
            GameObject bg = CreatePanel(parent, name, min, max, new Color(0.06f, 0.07f, 0.09f, 1f));
            GameObject fill = CreatePanel(bg.transform, "Fill", Vector2.zero, Vector2.one, fillColor);
            fillRect = fill.GetComponent<RectTransform>();
            fillImage = fill.GetComponent<Image>();
            labelText = CreateText(bg.transform, "BarText", "", 13, TextAnchor.MiddleCenter, Color.white, FontStyle.Bold);
        }

        private ScrollRect CreateScrollContainer(Transform parent, out Transform content, float spacing)
        {
            var scrollGo = new GameObject("ScrollView", typeof(RectTransform), typeof(ScrollRect));
            scrollGo.transform.SetParent(parent, false);
            var scrollRectTransform = scrollGo.GetComponent<RectTransform>();
            scrollRectTransform.anchorMin = Vector2.zero;
            scrollRectTransform.anchorMax = Vector2.one;
            scrollRectTransform.offsetMin = new Vector2(6f, 6f);
            scrollRectTransform.offsetMax = new Vector2(-6f, -6f);

            var viewport = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D), typeof(Image));
            viewport.transform.SetParent(scrollGo.transform, false);
            var vpRect = viewport.GetComponent<RectTransform>();
            vpRect.anchorMin = Vector2.zero;
            vpRect.anchorMax = Vector2.one;
            vpRect.offsetMin = Vector2.zero;
            vpRect.offsetMax = Vector2.zero;
            var vpImg = viewport.GetComponent<Image>();
            vpImg.sprite = _whiteSprite;
            vpImg.color = new Color(0, 0, 0, 0.01f); // Transparent raycast catcher for scroll wheel drag

            var contentGo = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            contentGo.transform.SetParent(viewport.transform, false);
            var contentRect = contentGo.GetComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0f, 1f);
            contentRect.anchorMax = new Vector2(1f, 1f);
            contentRect.pivot = new Vector2(0.5f, 1f);
            contentRect.offsetMin = Vector2.zero;
            contentRect.offsetMax = Vector2.zero;

            var vlg = contentGo.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = spacing;
            vlg.padding = new RectOffset(4, 4, 4, 4);
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var fitter = contentGo.GetComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var scroll = scrollGo.GetComponent<ScrollRect>();
            scroll.viewport = vpRect;
            scroll.content = contentRect;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 25f;

            content = contentGo.transform;
            return scroll;
        }
    }
}
