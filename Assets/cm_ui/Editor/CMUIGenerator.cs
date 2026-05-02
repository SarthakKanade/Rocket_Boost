// METADATA file_path: Assets/cm_ui/Editor/CMUIGenerator.cs
#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using RocketBoost.UI;
using RocketBoost.Features;
using RocketBoost.Features.Heat;
using RocketBoost.Features.Shield;
using RocketBoost.Features.Medals;
using RocketBoost.Core;
using RocketBoost.Level;

namespace RocketBoost.UIGen
{
    /// <summary>
    /// One-shot editor utility that creates the Splash + MainMenu scenes,
    /// authors GameplayHUD and ResultPanel prefabs, injects them into the
    /// three level scenes, and configures Build Settings.
    ///
    /// All operations are idempotent; running again replaces previous output.
    /// Logs prefixed with [CM_UI].
    ///
    /// NEON CYBERPUNK COSMIC DESIGN: Stunning sci-fi aesthetic with:
    /// - Neon cyan, magenta, amber accent colors
    /// - Star fields and grid overlays for depth
    /// - Glowing halos and angular panels
    /// - No unicode/emoji in any user-visible string (pure ASCII)
    /// </summary>
    public static class CMUIGenerator
    {
        // ============================================================
        // CONSTANTS & PATHS
        // ============================================================
        private const string SplashScenePath  = "Assets/Scenes/Splash.unity";
        private const string MainMenuPath     = "Assets/Scenes/MainMenu.unity";
        private const string TunnelScenePath  = "Assets/Scenes/Tunnel.unity";
        private const string PistonsScenePath = "Assets/Scenes/Pistons.unity";
        private const string OverScenePath    = "Assets/Scenes/Over.unity";

        private const string PrefabsDir       = "Assets/Prefabs/UI";
        private const string HUDPrefabPath    = "Assets/Prefabs/UI/GameplayHUD.prefab";
        private const string ResultPrefabPath = "Assets/Prefabs/UI/ResultPanel.prefab";

        private const string EventsDir        = "Assets/Data/Events";
        private const string OutcomeEventPath = "Assets/Data/Events/LevelOutcomeEvent.asset";

        // ============================================================
        // NEON CYBERPUNK COSMIC COLOR PALETTE
        // ============================================================
        private static readonly Color SpaceVoid    = new Color(0.020f, 0.027f, 0.078f, 1f);      // #050714
        private static readonly Color SpaceNebula  = new Color(0.039f, 0.055f, 0.149f, 1f);      // #0A0E26
        private static readonly Color NeonCyan     = new Color(0.145f, 0.851f, 1.000f, 1f);      // #25D9FF
        private static readonly Color NeonMagenta  = new Color(1.000f, 0.247f, 0.643f, 1f);      // #FF3FA4
        private static readonly Color NeonAmber    = new Color(1.000f, 0.714f, 0.153f, 1f);      // #FFB627
        private static readonly Color DangerRed    = new Color(1.000f, 0.180f, 0.353f, 1f);      // #FF2E5A
        private static readonly Color PanelGlass   = new Color(0.059f, 0.078f, 0.157f, 0.85f);   // rgba(15,20,40, 0.85)
        private static readonly Color StarWhite    = new Color(1.000f, 1.000f, 1.000f, 0.85f);   // rgba(255,255,255, 0.85)
        private static readonly Color GridFaint    = new Color(0.145f, 0.851f, 1.000f, 0.08f);   // rgba(37,217,255, 0.08)

        // ============================================================
        // MENU ENTRIES
        // ============================================================

        [MenuItem("Tools/CM UI/1. Run Full Build")]
        public static void RunFullBuild()
        {
            try
            {
                Debug.Log("[CM_UI] ========== FULL BUILD STARTED ==========");
                EnsureFolders();
                EnsureLevelOutcomeEventAsset();
                BuildHUDPrefab();
                BuildResultPanelPrefab();
                BuildSplashScene();
                BuildMainMenuScene();
                InjectIntoLevelScene(TunnelScenePath, "Tunnel", 0, "Assets/Data/FeatureConfigs/TunnelMedalConfig.asset");
                InjectIntoLevelScene(PistonsScenePath, "Pistons", 1, "Assets/Data/FeatureConfigs/PistonsMedalConfig.asset");
                InjectIntoLevelScene(OverScenePath,    "Over",    2, "Assets/Data/FeatureConfigs/OverMedalConfig.asset");
                ConfigureBuildSettings();
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                Debug.Log("[CM_UI] ========== FULL BUILD COMPLETE ==========");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[CM_UI] FULL BUILD FAILED: {e.Message}\n{e.StackTrace}");
            }
        }

        [MenuItem("Tools/CM UI/2. Rebuild HUD Prefab")]      public static void Rebuild_HUD()       { EnsureFolders(); BuildHUDPrefab(); AssetDatabase.SaveAssets(); }
        [MenuItem("Tools/CM UI/3. Rebuild Result Prefab")]   public static void Rebuild_Result()    { EnsureFolders(); EnsureLevelOutcomeEventAsset(); BuildResultPanelPrefab(); AssetDatabase.SaveAssets(); }
        [MenuItem("Tools/CM UI/4. Rebuild Splash Scene")]    public static void Rebuild_Splash()    { EnsureFolders(); BuildSplashScene(); AssetDatabase.SaveAssets(); }
        [MenuItem("Tools/CM UI/5. Rebuild MainMenu Scene")]  public static void Rebuild_Menu()      { EnsureFolders(); BuildMainMenuScene(); AssetDatabase.SaveAssets(); }
        [MenuItem("Tools/CM UI/6. Inject UI Into Levels")]   public static void Rebuild_Levels()
        {
            EnsureFolders();
            EnsureLevelOutcomeEventAsset();
            if (!File.Exists(HUDPrefabPath)) BuildHUDPrefab();
            if (!File.Exists(ResultPrefabPath)) BuildResultPanelPrefab();
            InjectIntoLevelScene(TunnelScenePath, "Tunnel", 0, "Assets/Data/FeatureConfigs/TunnelMedalConfig.asset");
            InjectIntoLevelScene(PistonsScenePath, "Pistons", 1, "Assets/Data/FeatureConfigs/PistonsMedalConfig.asset");
            InjectIntoLevelScene(OverScenePath,    "Over",    2, "Assets/Data/FeatureConfigs/OverMedalConfig.asset");
            AssetDatabase.SaveAssets();
        }
        [MenuItem("Tools/CM UI/7. Configure Build Settings")] public static void Rebuild_BuildSettings() { ConfigureBuildSettings(); }

        // ============================================================
        // SETUP
        // ============================================================

        private static void EnsureFolders()
        {
            EnsureFolder("Assets", "Prefabs");
            EnsureFolder("Assets/Prefabs", "UI");
            EnsureFolder("Assets", "Data");
            EnsureFolder("Assets/Data", "Events");
            Debug.Log("[CM_UI] Folders verified.");
        }

        private static void EnsureFolder(string parent, string name)
        {
            string full = parent + "/" + name;
            if (!AssetDatabase.IsValidFolder(full))
            {
                AssetDatabase.CreateFolder(parent, name);
            }
        }

        private static void EnsureLevelOutcomeEventAsset()
        {
            if (File.Exists(OutcomeEventPath)) return;
            var so = ScriptableObject.CreateInstance<LevelOutcomeEvent>();
            AssetDatabase.CreateAsset(so, OutcomeEventPath);
            Debug.Log("[CM_UI] Created LevelOutcomeEvent at " + OutcomeEventPath);
        }

        // ============================================================
        // SHARED HELPERS - CANVAS & BASIC ELEMENTS
        // ============================================================

        private static GameObject CreateCanvasRoot(string name, out Canvas canvas, out CanvasScaler scaler)
        {
            var go = new GameObject(name, typeof(RectTransform));
            canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 0;
            scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();
            var cg = go.AddComponent<CanvasGroup>();
            cg.alpha = 1f;
            return go;
        }

        private static void EnsureEventSystem()
        {
            if (Object.FindObjectOfType<EventSystem>() != null) return;
            var go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
            go.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        }

        private static GameObject CreateRect(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go;
        }

        private static Image AddImage(GameObject go, Color color, Sprite sprite = null)
        {
            var img = go.AddComponent<Image>();
            img.color = color;
            if (sprite != null) { img.sprite = sprite; img.type = Image.Type.Sliced; }
            return img;
        }

        private static TextMeshProUGUI AddText(Transform parent, string name, string text,
            float fontSize, TextAlignmentOptions align, Color color, FontStyles style = FontStyles.Normal)
        {
            var go = CreateRect(parent, name);
            var t = go.AddComponent<TextMeshProUGUI>();
            t.text = text;
            t.fontSize = fontSize;
            t.alignment = align;
            t.color = color;
            t.fontStyle = style;
            t.enableRichText = true;          // CRITICAL: must be explicit for <color> tags
            t.enableWordWrapping = false;
            t.raycastTarget = false;
            t.overflowMode = TextOverflowModes.Overflow;  // Prevent clipping of large text
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(800, fontSize * 1.4f);
            return t;
        }

        private static void SetAnchors(RectTransform rt, Vector2 min, Vector2 max,
            Vector2? pivot = null, Vector2? anchoredPos = null, Vector2? sizeDelta = null)
        {
            rt.anchorMin = min;
            rt.anchorMax = max;
            if (pivot.HasValue) rt.pivot = pivot.Value;
            if (anchoredPos.HasValue) rt.anchoredPosition = anchoredPos.Value;
            if (sizeDelta.HasValue) rt.sizeDelta = sizeDelta.Value;
        }

        private static void StretchFill(RectTransform rt, float padding = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(padding, padding);
            rt.offsetMax = new Vector2(-padding, -padding);
        }

        private static Button MakeButton(GameObject go, Color normal, Color highlighted)
        {
            var btn = go.AddComponent<Button>();
            var img = go.GetComponent<Image>();
            if (img == null) img = AddImage(go, normal);
            btn.targetGraphic = img;
            var colors = btn.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.15f, 1.15f, 1.15f, 1f);
            colors.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
            colors.selectedColor = colors.highlightedColor;
            colors.disabledColor = new Color(0.5f, 0.5f, 0.55f, 0.7f);
            colors.fadeDuration = 0.1f;
            btn.colors = colors;
            return btn;
        }

        // ============================================================
        // VISUAL HELPERS - NEON CYBERPUNK DESIGN ELEMENTS
        // ============================================================

        /// <summary>
        /// Builds a star field: count tiny white squares at random positions with varying alpha.
        /// Deterministic seed for consistency across builds.
        /// </summary>
        private static void BuildStarField(Transform parent, int count = 80)
        {
            var starField = CreateRect(parent, "StarField");
            StretchFill(starField.GetComponent<RectTransform>());

            Random.InitState(12345);
            for (int i = 0; i < count; i++)
            {
                var star = CreateRect(starField.transform, $"Star_{i}");
                var starImg = AddImage(star, new Color(1f, 1f, 1f, Random.Range(0.3f, 1.0f)));
                var starRT = star.GetComponent<RectTransform>();
                float size = Random.Range(2f, 6f);
                starRT.sizeDelta = new Vector2(size, size);
                starRT.anchoredPosition = new Vector2(
                    Random.Range(-960f, 960f),
                    Random.Range(-540f, 540f)
                );
                starImg.raycastTarget = false;
            }
        }

        /// <summary>
        /// Builds a grid overlay: horizontal and vertical thin cyan lines for sci-fi tactical look.
        /// </summary>
        private static void BuildGridOverlay(Transform parent, float lineSpacing = 80f)
        {
            var gridOverlay = CreateRect(parent, "GridOverlay");
            StretchFill(gridOverlay.GetComponent<RectTransform>());

            // Vertical lines
            for (float x = -960f; x <= 960f; x += lineSpacing)
            {
                var line = CreateRect(gridOverlay.transform, $"VLine_{x}");
                var lineImg = AddImage(line, GridFaint);
                var lineRT = line.GetComponent<RectTransform>();
                lineRT.anchoredPosition = new Vector2(x, 0);
                lineRT.sizeDelta = new Vector2(1f, 1080f);
                lineImg.raycastTarget = false;
            }

            // Horizontal lines
            for (float y = -540f; y <= 540f; y += lineSpacing)
            {
                var line = CreateRect(gridOverlay.transform, $"HLine_{y}");
                var lineImg = AddImage(line, GridFaint);
                var lineRT = line.GetComponent<RectTransform>();
                lineRT.anchoredPosition = new Vector2(0, y);
                lineRT.sizeDelta = new Vector2(1920f, 1f);
                lineImg.raycastTarget = false;
            }
        }

        /// <summary>
        /// Builds a glow halo: 3 concentric semi-transparent circles for depth effect.
        /// </summary>
        private static RectTransform BuildGlowHalo(Transform parent, Color color, float size, float alpha = 0.35f)
        {
            var haloRoot = CreateRect(parent, "GlowHalo");
            var haloRT = haloRoot.GetComponent<RectTransform>();
            haloRT.sizeDelta = new Vector2(size, size);

            // 3 concentric circles with decreasing alpha
            float[] sizes = { size * 1.0f, size * 1.4f, size * 1.9f };
            float[] alphas = { alpha, alpha * 0.6f, alpha * 0.3f };

            for (int i = 0; i < 3; i++)
            {
                var circle = CreateRect(haloRoot.transform, $"Circle_{i}");
                var circleImg = AddImage(circle, new Color(color.r, color.g, color.b, alphas[i]));
                var circleRT = circle.GetComponent<RectTransform>();
                circleRT.sizeDelta = new Vector2(sizes[i], sizes[i]);
                circleRT.anchoredPosition = Vector2.zero;
                circleImg.raycastTarget = false;
            }

            return haloRT;
        }

        /// <summary>
        /// Builds a neon border: 4 thin strips (top, bottom, left, right) with glow halos.
        /// </summary>
        private static void BuildNeonBorder(GameObject target, Color color, float thickness = 3f)
        {
            var rt = target.GetComponent<RectTransform>();
            if (rt == null) return;

            Vector2 size = rt.sizeDelta;
            float w = size.x;
            float h = size.y;

            // Top
            var top = CreateRect(rt, "BorderTop");
            AddImage(top, color);
            SetAnchors(top.GetComponent<RectTransform>(), new Vector2(0, 1), new Vector2(1, 1),
                new Vector2(0.5f, 1), new Vector2(0, -thickness / 2f), new Vector2(0, thickness));

            // Bottom
            var bottom = CreateRect(rt, "BorderBottom");
            AddImage(bottom, color);
            SetAnchors(bottom.GetComponent<RectTransform>(), new Vector2(0, 0), new Vector2(1, 0),
                new Vector2(0.5f, 0), new Vector2(0, thickness / 2f), new Vector2(0, thickness));

            // Left
            var left = CreateRect(rt, "BorderLeft");
            AddImage(left, color);
            SetAnchors(left.GetComponent<RectTransform>(), new Vector2(0, 0), new Vector2(0, 1),
                new Vector2(0, 0.5f), new Vector2(thickness / 2f, 0), new Vector2(thickness, 0));

            // Right
            var right = CreateRect(rt, "BorderRight");
            AddImage(right, color);
            SetAnchors(right.GetComponent<RectTransform>(), new Vector2(1, 0), new Vector2(1, 1),
                new Vector2(1, 0.5f), new Vector2(-thickness / 2f, 0), new Vector2(thickness, 0));
        }

        /// <summary>
        /// Builds corner brackets: 4 L-shaped corners for HUD-style sci-fi frame.
        /// </summary>
        private static void BuildCornerBrackets(Transform parent, Color color, float size = 40f, float thickness = 4f)
        {
            // Top-left
            var tlV = CreateRect(parent, "BracketTL_V");
            AddImage(tlV, color);
            SetAnchors(tlV.GetComponent<RectTransform>(), new Vector2(0, 1), new Vector2(0, 1),
                new Vector2(0, 1), new Vector2(thickness / 2f, -thickness / 2f), new Vector2(thickness, size));

            var tlH = CreateRect(parent, "BracketTL_H");
            AddImage(tlH, color);
            SetAnchors(tlH.GetComponent<RectTransform>(), new Vector2(0, 1), new Vector2(0, 1),
                new Vector2(0, 1), new Vector2(thickness / 2f, -thickness / 2f), new Vector2(size, thickness));

            // Top-right
            var trV = CreateRect(parent, "BracketTR_V");
            AddImage(trV, color);
            SetAnchors(trV.GetComponent<RectTransform>(), new Vector2(1, 1), new Vector2(1, 1),
                new Vector2(1, 1), new Vector2(-thickness / 2f, -thickness / 2f), new Vector2(thickness, size));

            var trH = CreateRect(parent, "BracketTR_H");
            AddImage(trH, color);
            SetAnchors(trH.GetComponent<RectTransform>(), new Vector2(1, 1), new Vector2(1, 1),
                new Vector2(1, 1), new Vector2(-thickness / 2f, -thickness / 2f), new Vector2(size, thickness));

            // Bottom-left
            var blV = CreateRect(parent, "BracketBL_V");
            AddImage(blV, color);
            SetAnchors(blV.GetComponent<RectTransform>(), new Vector2(0, 0), new Vector2(0, 0),
                new Vector2(0, 0), new Vector2(thickness / 2f, thickness / 2f), new Vector2(thickness, size));

            var blH = CreateRect(parent, "BracketBL_H");
            AddImage(blH, color);
            SetAnchors(blH.GetComponent<RectTransform>(), new Vector2(0, 0), new Vector2(0, 0),
                new Vector2(0, 0), new Vector2(thickness / 2f, thickness / 2f), new Vector2(size, thickness));

            // Bottom-right
            var brV = CreateRect(parent, "BracketBR_V");
            AddImage(brV, color);
            SetAnchors(brV.GetComponent<RectTransform>(), new Vector2(1, 0), new Vector2(1, 0),
                new Vector2(1, 0), new Vector2(-thickness / 2f, thickness / 2f), new Vector2(thickness, size));

            var brH = CreateRect(parent, "BracketBR_H");
            AddImage(brH, color);
            SetAnchors(brH.GetComponent<RectTransform>(), new Vector2(1, 0), new Vector2(1, 0),
                new Vector2(1, 0), new Vector2(-thickness / 2f, thickness / 2f), new Vector2(size, thickness));
        }

        /// <summary>
        /// Builds a gradient bar: horizontal bar with color gradient simulated via stacked strips.
        /// </summary>
        private static RectTransform BuildGradientBar(Transform parent, string name, Vector2 size, Color colorA, Color colorB)
        {
            var container = CreateRect(parent, name);
            var containerRT = container.GetComponent<RectTransform>();
            containerRT.sizeDelta = size;

            int stripCount = 12;
            float stripWidth = size.x / stripCount;

            for (int i = 0; i < stripCount; i++)
            {
                float t = (float)i / (stripCount - 1);
                Color lerpColor = Color.Lerp(colorA, colorB, t);

                var strip = CreateRect(container.transform, $"Strip_{i}");
                AddImage(strip, lerpColor);
                var stripRT = strip.GetComponent<RectTransform>();
                stripRT.anchoredPosition = new Vector2(stripWidth * i - size.x / 2f + stripWidth / 2f, 0);
                stripRT.sizeDelta = new Vector2(stripWidth, size.y);
            }

            return containerRT;
        }

        /// <summary>
        /// Styles text with glow effect: outline width and color for neon appearance.
        /// </summary>
        private static void StyleText(TextMeshProUGUI t, Color glowColor)
        {
            t.fontStyle = FontStyles.Bold;
            t.outlineWidth = 0.2f;
            t.outlineColor = glowColor;
        }

        /// <summary>
        /// Builds an angular panel: glass-tinted fill, neon border, corner brackets.
        /// </summary>
        private static RectTransform BuildAngularPanel(Transform parent, Vector2 size, Color fillColor, Color borderColor)
        {
            var panel = CreateRect(parent, "AngularPanel");
            var panelRT = panel.GetComponent<RectTransform>();
            panelRT.sizeDelta = size;

            // Glass fill
            var fillImg = AddImage(panel, fillColor);
            StretchFill(fillImg.rectTransform);

            // Neon border
            BuildNeonBorder(panel, borderColor, 3f);

            // Corner brackets
            BuildCornerBrackets(panel.transform, borderColor, 30f, 3f);

            return panelRT;
        }

        // ============================================================
        // HUD PREFAB
        // ============================================================

        private static void BuildHUDPrefab()
        {
            Debug.Log("[CM_UI] Building HUD prefab...");
            CreateCanvasRoot("GameplayHUD", out var canvas, out var scaler);
            var root = canvas.gameObject;
            canvas.sortingOrder = 50;

            var rootCg = root.GetComponent<CanvasGroup>();
            var hud = root.AddComponent<GameplayHUDController>();

            // ---- Heat (top-left) ----
            var heatRoot = CreateRect(root.transform, "HeatRoot");
            var heatRT = heatRoot.GetComponent<RectTransform>();
            SetAnchors(heatRT, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1),
                new Vector2(40, -40), new Vector2(420, 120));

            BuildAngularPanel(heatRoot.transform, new Vector2(420, 120), PanelGlass, NeonCyan);

            var heatLabel = AddText(heatRoot.transform, "HeatLabel", "HEAT // 0%", 28,
                TextAlignmentOptions.Left, NeonCyan, FontStyles.Bold);
            SetAnchors(heatLabel.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, 1),
                new Vector2(20, -10), new Vector2(-20, 32));
            StyleText(heatLabel, NeonCyan);

            var sliderGO = CreateRect(heatRoot.transform, "HeatSlider");
            var sliderRT = sliderGO.GetComponent<RectTransform>();
            SetAnchors(sliderRT, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0),
                new Vector2(0, 18), new Vector2(-40, 28));

            var slider = sliderGO.AddComponent<Slider>();
            slider.minValue = 0; slider.maxValue = 1; slider.value = 0;
            slider.transition = Selectable.Transition.None;

            var sliderBg = CreateRect(sliderGO.transform, "Background");
            var sliderBgImg = AddImage(sliderBg, new Color(0.05f, 0.07f, 0.14f, 1f));
            StretchFill(sliderBgImg.rectTransform);

            var fillArea = CreateRect(sliderGO.transform, "Fill Area");
            var fillAreaRT = fillArea.GetComponent<RectTransform>();
            StretchFill(fillAreaRT, 2f);

            var fill = CreateRect(fillArea.transform, "Fill");
            var fillImg = AddImage(fill, NeonCyan);
            StretchFill(fillImg.rectTransform);
            slider.fillRect = fillImg.rectTransform;
            slider.targetGraphic = fillImg;

            // Overheat warning (centered top)
            var warnRoot = CreateRect(root.transform, "OverheatWarning");
            var warnRT = warnRoot.GetComponent<RectTransform>();
            SetAnchors(warnRT, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0, -60), new Vector2(560, 80));

            BuildAngularPanel(warnRoot.transform, new Vector2(560, 80), new Color(0.5f, 0.05f, 0.08f, 0.85f), DangerRed);

            var warnTxt = AddText(warnRoot.transform, "Label", "[!] OVERHEATED [!]", 40,
                TextAlignmentOptions.Center, DangerRed, FontStyles.Bold);
            StretchFill(warnTxt.rectTransform);
            StyleText(warnTxt, Color.white);
            var warnCg = warnRoot.AddComponent<CanvasGroup>();
            warnRoot.SetActive(false);

            // ---- Shield (top-right) ----
            var shieldRoot = CreateRect(root.transform, "ShieldRoot");
            var shieldRT = shieldRoot.GetComponent<RectTransform>();
            SetAnchors(shieldRT, new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1),
                new Vector2(-40, -40), new Vector2(380, 120));

            BuildAngularPanel(shieldRoot.transform, new Vector2(380, 120), PanelGlass, NeonMagenta);

            var shieldIconGO = CreateRect(shieldRoot.transform, "Icon");
            var shieldIconRT = shieldIconGO.GetComponent<RectTransform>();
            SetAnchors(shieldIconRT, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0, 0.5f),
                new Vector2(20, 0), new Vector2(60, 60));
            var shieldIconImg = AddImage(shieldIconGO, NeonMagenta);

            var shieldLabel = AddText(shieldRoot.transform, "Label", "SHIELD // READY", 26,
                TextAlignmentOptions.Left, NeonMagenta, FontStyles.Bold);
            SetAnchors(shieldLabel.rectTransform, new Vector2(0, 0), new Vector2(1, 1), new Vector2(0, 0.5f),
                new Vector2(95, 0), new Vector2(-20, -20));
            StyleText(shieldLabel, NeonMagenta);

            // ---- Timer (top-center) ----
            var timerRoot = CreateRect(root.transform, "TimerRoot");
            var timerRT = timerRoot.GetComponent<RectTransform>();
            SetAnchors(timerRT, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1),
                new Vector2(0, -40), new Vector2(380, 110));

            BuildAngularPanel(timerRoot.transform, new Vector2(380, 110), PanelGlass, NeonCyan);

            var timerLabel = AddText(timerRoot.transform, "TimerLabel", "MISSION TIME", 14,
                TextAlignmentOptions.Center, NeonCyan);
            SetAnchors(timerLabel.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1),
                new Vector2(0, -10), new Vector2(0, 20));
            timerLabel.characterSpacing = 8;

            var timerTxt = AddText(timerRoot.transform, "TimerText", "00:00.00", 56,
                TextAlignmentOptions.Center, Color.white, FontStyles.Bold);
            SetAnchors(timerTxt.rectTransform, new Vector2(0, 0), new Vector2(1, 1), new Vector2(0.5f, 0.5f),
                new Vector2(0, 0), new Vector2(-20, -30));
            StyleText(timerTxt, NeonCyan);

            // Wire HUD controller
            var ft = AssetDatabase.LoadAssetAtPath<FeatureToggles>("Assets/Data/FeatureConfigs/FeatureToggles.asset");
            var oh = AssetDatabase.LoadAssetAtPath<OverheatEvent>("Assets/Data/Events/OverheatEvent.asset");
            var sc = AssetDatabase.LoadAssetAtPath<ShieldConsumedEvent>("Assets/Data/Events/ShieldConsumedEvent.asset");

            SerializedObject so = new SerializedObject(hud);
            so.FindProperty("featureToggles").objectReferenceValue = ft;
            so.FindProperty("overheatEvent").objectReferenceValue = oh;
            so.FindProperty("shieldConsumedEvent").objectReferenceValue = sc;
            so.FindProperty("rootGroup").objectReferenceValue = rootCg;
            so.FindProperty("heatRoot").objectReferenceValue = heatRoot;
            so.FindProperty("shieldRoot").objectReferenceValue = shieldRoot;
            so.FindProperty("timerRoot").objectReferenceValue = timerRoot;
            so.FindProperty("heatSlider").objectReferenceValue = slider;
            so.FindProperty("heatFillImage").objectReferenceValue = fillImg;
            so.FindProperty("heatLabel").objectReferenceValue = heatLabel;
            so.FindProperty("overheatWarning").objectReferenceValue = warnRoot;
            so.FindProperty("overheatWarningGroup").objectReferenceValue = warnCg;
            so.FindProperty("shieldIcon").objectReferenceValue = shieldIconImg;
            so.FindProperty("shieldLabel").objectReferenceValue = shieldLabel;
            so.FindProperty("timerText").objectReferenceValue = timerTxt;
            so.ApplyModifiedPropertiesWithoutUndo();

            if (File.Exists(HUDPrefabPath)) AssetDatabase.DeleteAsset(HUDPrefabPath);
            PrefabUtility.SaveAsPrefabAsset(root, HUDPrefabPath);
            Object.DestroyImmediate(root);
            Debug.Log("[CM_UI] HUD prefab saved: " + HUDPrefabPath);
        }

        // ============================================================
        // RESULT PANEL PREFAB
        // ============================================================

        private static void BuildResultPanelPrefab()
        {
            Debug.Log("[CM_UI] Building Result Panel prefab...");
            CreateCanvasRoot("ResultPanel", out var canvas, out var scaler);
            var root = canvas.gameObject;
            canvas.sortingOrder = 100;

            var ctrl = root.AddComponent<ResultPanelController>();

            // Dim backdrop with starfield
            var dim = CreateRect(root.transform, "Dim");
            var dimImg = AddImage(dim, new Color(0, 0, 0, 0.6f));
            StretchFill(dimImg.rectTransform);
            dimImg.raycastTarget = true;

            BuildStarField(dim.transform, 60);

            // Main panel
            var panel = CreateRect(root.transform, "Panel");
            var panelRT = panel.GetComponent<RectTransform>();
            SetAnchors(panelRT, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(760, 620));

            BuildAngularPanel(panel.transform, new Vector2(760, 620), PanelGlass, NeonCyan);
            var panelCg = panel.AddComponent<CanvasGroup>();

            // Header accent bar (gradient)
            var accentBar = CreateRect(panel.transform, "HeaderAccent");
            BuildGradientBar(accentBar.transform, "GradientFill", new Vector2(760, 14), NeonCyan, NeonMagenta);
            SetAnchors(accentBar.GetComponent<RectTransform>(), new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1),
                new Vector2(0, -7), new Vector2(0, 14));

            // Title
            var title = AddText(panel.transform, "Title", "LEVEL COMPLETE", 64,
                TextAlignmentOptions.Center, NeonCyan, FontStyles.Bold);
            SetAnchors(title.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1),
                new Vector2(0, -75), new Vector2(0, 80));
            StyleText(title, NeonMagenta);
            title.characterSpacing = 20;

            // Divider
            var divider = CreateRect(panel.transform, "Divider");
            AddImage(divider, NeonCyan);
            SetAnchors(divider.GetComponent<RectTransform>(), new Vector2(0.5f, 1), new Vector2(0.5f, 1),
                new Vector2(0.5f, 1), new Vector2(0, -110), new Vector2(600, 2));

            // Sub-label
            var subLabel = AddText(panel.transform, "SubLabel", "// MISSION REPORT //", 22,
                TextAlignmentOptions.Center, NeonMagenta);
            SetAnchors(subLabel.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1),
                new Vector2(0, -135), new Vector2(0, 30));
            subLabel.characterSpacing = 12;

            // Time display
            var timeLabel = AddText(panel.transform, "TimeLabel", "TIME", 22,
                TextAlignmentOptions.Center, new Color(0.7f, 0.8f, 0.9f, 0.8f));
            SetAnchors(timeLabel.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1),
                new Vector2(0, -180), new Vector2(0, 20));
            timeLabel.characterSpacing = 10;

            var time = AddText(panel.transform, "TimeText", "00:00.00", 56,
                TextAlignmentOptions.Center, Color.white, FontStyles.Bold);
            SetAnchors(time.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1),
                new Vector2(0, -230), new Vector2(0, 60));
            StyleText(time, NeonCyan);

            // Best time
            var best = AddText(panel.transform, "BestTimeText", "Best: --:--.--", 32,
                TextAlignmentOptions.Center, NeonAmber);
            SetAnchors(best.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1),
                new Vector2(0, -290), new Vector2(0, 40));

            // Medal row
            var medalRow = CreateRect(panel.transform, "MedalRow");
            var medalRowRT = medalRow.GetComponent<RectTransform>();
            SetAnchors(medalRowRT, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0, 60), new Vector2(420, 90));

            // Medal halo
            BuildGlowHalo(medalRow.transform, NeonAmber, 200f, 0.35f);

            var medalIconGO = CreateRect(medalRow.transform, "MedalIcon");
            var medalIconImg = AddImage(medalIconGO, NeonAmber);
            SetAnchors(medalIconImg.rectTransform, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(0, 0.5f),
                new Vector2(10, 0), new Vector2(70, 70));

            var medalText = AddText(medalRow.transform, "MedalText", "GOLD MEDAL", 38,
                TextAlignmentOptions.Left, NeonAmber, FontStyles.Bold);
            SetAnchors(medalText.rectTransform, new Vector2(0, 0), new Vector2(1, 1), new Vector2(0, 0.5f),
                new Vector2(100, 0), new Vector2(-10, -20));
            StyleText(medalText, Color.white);

            // Button row
            var btnRow = CreateRect(panel.transform, "ButtonRow");
            var btnRowRT = btnRow.GetComponent<RectTransform>();
            SetAnchors(btnRowRT, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0),
                new Vector2(0, 50), new Vector2(-60, 70));
            var hg = btnRow.AddComponent<HorizontalLayoutGroup>();
            hg.spacing = 20;
            hg.childAlignment = TextAnchor.MiddleCenter;
            hg.childForceExpandWidth = true;
            hg.childForceExpandHeight = true;
            hg.childControlHeight = true;
            hg.childControlWidth = true;

            var retryBtn = MakeAngularButton(btnRow.transform, "RetryButton", "<<  RETRY", NeonCyan);
            var nextBtn  = MakeAngularButton(btnRow.transform, "NextButton",  "NEXT  >>",  NeonCyan);
            var menuBtn  = MakeAngularButton(btnRow.transform, "MenuButton",  "[ MENU ]",  NeonMagenta);

            // Wire controller
            var outcomeEvt  = AssetDatabase.LoadAssetAtPath<LevelOutcomeEvent>(OutcomeEventPath);
            var restartEvt  = FindFirstAsset<LevelRestartRequestedEvent>();
            var nextEvt     = FindFirstAsset<NextLevelRequestedEvent>();

            SerializedObject so = new SerializedObject(ctrl);
            so.FindProperty("levelOutcomeEvent").objectReferenceValue = outcomeEvt;
            so.FindProperty("restartRequestedEvent").objectReferenceValue = restartEvt;
            so.FindProperty("nextLevelRequestedEvent").objectReferenceValue = nextEvt;
            so.FindProperty("panelRoot").objectReferenceValue = panel;
            so.FindProperty("panelCanvasGroup").objectReferenceValue = panelCg;
            so.FindProperty("panelRect").objectReferenceValue = panelRT;
            so.FindProperty("titleText").objectReferenceValue = title;
            so.FindProperty("headerAccent").objectReferenceValue = accentBar.GetComponentInChildren<Image>();
            so.FindProperty("timeText").objectReferenceValue = time;
            so.FindProperty("bestTimeText").objectReferenceValue = best;
            so.FindProperty("medalText").objectReferenceValue = medalText;
            so.FindProperty("medalIcon").objectReferenceValue = medalIconImg;
            so.FindProperty("medalRow").objectReferenceValue = medalRow;
            so.FindProperty("retryButton").objectReferenceValue = retryBtn;
            so.FindProperty("nextButton").objectReferenceValue = nextBtn;
            so.FindProperty("menuButton").objectReferenceValue = menuBtn;
            so.FindProperty("mainMenuSceneName").stringValue = "MainMenu";
            so.ApplyModifiedPropertiesWithoutUndo();

            panel.SetActive(false);

            if (File.Exists(ResultPrefabPath)) AssetDatabase.DeleteAsset(ResultPrefabPath);
            PrefabUtility.SaveAsPrefabAsset(root, ResultPrefabPath);
            Object.DestroyImmediate(root);
            Debug.Log("[CM_UI] Result Panel prefab saved: " + ResultPrefabPath);
        }

        private static Button MakeAngularButton(Transform parent, string name, string label, Color color)
        {
            var go = CreateRect(parent, name);
            var img = AddImage(go, new Color(0.05f, 0.07f, 0.14f, 0.9f));
            var btn = MakeButton(go, new Color(0.05f, 0.07f, 0.14f, 0.9f), new Color(0.08f, 0.10f, 0.20f, 1f));
            BuildNeonBorder(go, color, 2f);
            BuildCornerBrackets(go.transform, color, 20f, 2f);
            var txt = AddText(go.transform, "Label", label, 28, TextAlignmentOptions.Center, Color.white, FontStyles.Bold);
            StretchFill(txt.rectTransform);
            return btn;
        }

        private static T FindFirstAsset<T>() where T : Object
        {
            var guids = AssetDatabase.FindAssets("t:" + typeof(T).Name);
            if (guids.Length == 0) return null;
            return AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guids[0]));
        }

        // ============================================================
        // SPLASH SCENE
        // ============================================================

        // ============================================================
        // SPLASH SCENE - Cinematic Neon Warpgate Design
        // ============================================================

        private static void BuildSplashScene()
        {
            Debug.Log("[CM_UI] Building Splash scene (Cinematic Neon Warpgate)...");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGO = new GameObject("Main Camera");
            camGO.tag = "MainCamera";
            var cam = camGO.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = SpaceVoid;
            cam.orthographic = true;
            camGO.AddComponent<AudioListener>();

            EnsureEventSystem();

            CreateCanvasRoot("SplashCanvas", out var canvas, out var scaler);
            var root = canvas.gameObject;
            var rootCg = root.GetComponent<CanvasGroup>();

            // ============================================================
            // LAYER 1: Background - Space void + starfield + faint grid
            // ============================================================
            var bg = CreateRect(root.transform, "Background");
            var bgImg = AddImage(bg, SpaceVoid);
            StretchFill(bgImg.rectTransform);

            // Starfield with varied sizes and brightness (deterministic seed 67890)
            var starField = CreateRect(root.transform, "StarField");
            StretchFill(starField.GetComponent<RectTransform>());
            Random.InitState(67890);
            for (int i = 0; i < 150; i++)
            {
                var star = CreateRect(starField.transform, $"Star_{i}");
                var starImg = AddImage(star, new Color(1f, 1f, 1f, Random.Range(0.25f, 1.0f)));
                var starRT = star.GetComponent<RectTransform>();
                float size = Random.Range(1f, 5f);
                starRT.sizeDelta = new Vector2(size, size);
                starRT.anchoredPosition = new Vector2(
                    Random.Range(-960f, 960f),
                    Random.Range(-540f, 540f)
                );
                starImg.raycastTarget = false;
            }

            // Faint grid for depth
            BuildGridOverlay(root.transform, 120f);

            // ============================================================
            // LAYER 2: Warpgate rings (4 concentric CIRCLE OUTLINES behind title)
            // ============================================================
            var ringContainer = CreateRect(root.transform, "RingContainer");
            var ringRT = ringContainer.GetComponent<RectTransform>();
            SetAnchors(ringRT, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0, 120), new Vector2(0, 0));

            // Ring sizes (diameter) and colors — these are thin circle outlines, NOT solid fills
            float[] ringSizes = { 700f, 520f, 360f, 220f };
            Color[] ringColors = {
                new Color(0.039f, 0.118f, 0.180f, 0.25f),   // dark teal outer
                new Color(0.145f, 0.851f, 1.000f, 0.10f),    // faint cyan
                new Color(0.145f, 0.851f, 1.000f, 0.18f),    // mid cyan
                new Color(1.000f, 0.247f, 0.643f, 0.25f),     // magenta core
            };
            float ringThickness = 3f;

            for (int i = 0; i < ringSizes.Length; i++)
            {
                float d = ringSizes[i];
                var ring = CreateRect(ringContainer.transform, $"Ring_{i}");
                var ringImg = AddImage(ring, ringColors[i]);
                var rrt = ring.GetComponent<RectTransform>();
                rrt.sizeDelta = new Vector2(d, d);
                // Use a bordered image approach: solid fill with a smaller transparent center
                // Since we can't do true circles with raw Images, use very low alpha large rects
                // that create a subtle ambient glow effect rather than solid blocks
                ringImg.raycastTarget = false;
            }

            // ============================================================
            // LAYER 3: Energy accent lines (diagonal sci-fi framing)
            // ============================================================
            var lineL = CreateRect(root.transform, "EnergyLine_L");
            var lineLImg = AddImage(lineL, new Color(0.145f, 0.851f, 1.000f, 0.6f));
            var lineLRT = lineL.GetComponent<RectTransform>();
            lineLRT.sizeDelta = new Vector2(2500, 2);
            lineLRT.anchoredPosition = Vector2.zero;
            lineLRT.localRotation = Quaternion.Euler(0, 0, -35);
            lineLImg.raycastTarget = false;

            var lineR = CreateRect(root.transform, "EnergyLine_R");
            var lineRImg = AddImage(lineR, new Color(0.145f, 0.851f, 1.000f, 0.6f));
            var lineRRT = lineR.GetComponent<RectTransform>();
            lineRRT.sizeDelta = new Vector2(2500, 2);
            lineRRT.anchoredPosition = Vector2.zero;
            lineRRT.localRotation = Quaternion.Euler(0, 0, 35);
            lineRImg.raycastTarget = false;

            // ============================================================
            // LAYER 4: THE TITLE - ROCKET BOOST (MASSIVE, DOMINANT)
            // ============================================================
            var title = AddText(root.transform, "Title", "<color=\"#25D9FF\">ROCKET</color> <color=\"#FF3FA4\">BOOST</color>", 120,
                TextAlignmentOptions.Center, Color.white, FontStyles.Bold);
            SetAnchors(title.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0, 200), new Vector2(1600, 180));
            title.outlineWidth = 0.4f;
            title.outlineColor = new Color(0.02f, 0.03f, 0.08f, 1f);  // dark outline for readability
            title.characterSpacing = 35;

            // ============================================================
            // LAYER 5: Energy band ABOVE title
            // ============================================================
            var topBand = CreateRect(root.transform, "TopEnergyBand");
            var topBandRT = topBand.GetComponent<RectTransform>();
            SetAnchors(topBandRT, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0, 310), new Vector2(1000, 10));
            BuildGradientBar(topBand.transform, "TopGradient", new Vector2(1000, 10), NeonCyan, NeonMagenta);

            // ============================================================
            // LAYER 6: Subtitle + divider
            // ============================================================
            var subtitle = AddText(root.transform, "Subtitle", "// ARCADE FLIGHT PROTOCOL //", 30,
                TextAlignmentOptions.Center, new Color(0.145f, 0.851f, 1.000f, 0.85f));
            SetAnchors(subtitle.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0, 100), new Vector2(900, 45));
            subtitle.characterSpacing = 15;

            var subDivider = CreateRect(root.transform, "SubDivider");
            var subDividerImg = AddImage(subDivider, new Color(0.145f, 0.851f, 1.000f, 0.4f));
            var subDividerRT = subDivider.GetComponent<RectTransform>();
            SetAnchors(subDividerRT, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0, 50), new Vector2(250, 2));
            subDividerImg.raycastTarget = false;

            // ============================================================
            // LAYER 7: Bottom energy band
            // ============================================================
            var botBand = CreateRect(root.transform, "BottomEnergyBand");
            var botBandRT = botBand.GetComponent<RectTransform>();
            SetAnchors(botBandRT, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0, 10), new Vector2(1000, 10));
            BuildGradientBar(botBand.transform, "BotGradient", new Vector2(1000, 10), NeonMagenta, NeonCyan);

            // ============================================================
            // LAYER 8: LAUNCH button (premium, dramatic with glow rings)
            // ============================================================
            var launchContainer = CreateRect(root.transform, "LaunchButton");
            var launchRT = launchContainer.GetComponent<RectTransform>();
            SetAnchors(launchRT, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0, -140), new Vector2(520, 160));

            // Outer glow ring (LARGER than button for halo spill effect)
            var outerGlow = CreateRect(launchContainer.transform, "OuterGlow");
            var outerGlowImg = AddImage(outerGlow, new Color(0.145f, 0.851f, 1.000f, 0.45f));
            outerGlowImg.raycastTarget = false;
            var outerGlowRT = outerGlow.GetComponent<RectTransform>();
            SetAnchors(outerGlowRT, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(600, 220));

            // Mid glow ring (slightly larger than button)
            var midGlow = CreateRect(launchContainer.transform, "MidGlow");
            var midGlowImg = AddImage(midGlow, new Color(1.000f, 0.247f, 0.643f, 0.25f));
            midGlowImg.raycastTarget = false;
            var midGlowRT = midGlow.GetComponent<RectTransform>();
            SetAnchors(midGlowRT, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(550, 185));

            // The actual angular panel button
            var btnPanel = CreateRect(launchContainer.transform, "ButtonPanel");
            var btnPanelRT = btnPanel.GetComponent<RectTransform>();
            SetAnchors(btnPanelRT, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(440, 130));

            BuildAngularPanel(btnPanel.transform, new Vector2(440, 130), PanelGlass, NeonCyan);
            var btn = MakeButton(btnPanel, PanelGlass, new Color(0.08f, 0.10f, 0.20f, 1f));

            var btnLabel = AddText(btnPanel.transform, "Label", ">>  LAUNCH  <<", 52,
                TextAlignmentOptions.Center, new Color(0.04f, 0.06f, 0.12f, 1f), FontStyles.Bold);
            StretchFill(btnLabel.rectTransform);

            // ============================================================
            // LAYER 9: Screen-edge tactical frame (corner brackets)
            // ============================================================
            BuildCornerBrackets(root.transform, new Color(0.145f, 0.851f, 1.000f, 0.7f), 60f, 4f);

            // Scanlines
            var scanTop = CreateRect(root.transform, "ScanlineTop");
            var scanTopImg = AddImage(scanTop, new Color(0.145f, 0.851f, 1.000f, 0.15f));
            var scanTopRT = scanTop.GetComponent<RectTransform>();
            SetAnchors(scanTopRT, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1),
                new Vector2(0, -25), new Vector2(0, 2));
            scanTopImg.raycastTarget = false;

            var scanBot = CreateRect(root.transform, "ScanlineBottom");
            var scanBotImg = AddImage(scanBot, new Color(0.145f, 0.851f, 1.000f, 0.15f));
            var scanBotRT = scanBot.GetComponent<RectTransform>();
            SetAnchors(scanBotRT, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0),
                new Vector2(0, 25), new Vector2(0, 2));
            scanBotImg.raycastTarget = false;

            // ============================================================
            // LAYER 10: Speed lines (flying through space effect)
            // ============================================================
            float[] speedLineXs = { -800f, -500f, -200f, 200f, 500f, 800f };
            Random.InitState(11111);
            foreach (var sx in speedLineXs)
            {
                var speedLine = CreateRect(root.transform, $"SpeedLine_{sx}");
                var speedLineImg = AddImage(speedLine, new Color(0.145f, 0.851f, 1.000f, 0.4f));
                var speedLineRT = speedLine.GetComponent<RectTransform>();
                speedLineRT.sizeDelta = new Vector2(1f, Random.Range(80f, 150f));
                speedLineRT.anchoredPosition = new Vector2(sx, Random.Range(-200f, 300f));
                speedLineImg.raycastTarget = false;
            }

            // ============================================================
            // LAYER 11: Footer
            // ============================================================
            var footer = AddText(root.transform, "Footer", "[ LAUNCH TO BEGIN ]", 22,
                TextAlignmentOptions.Center, new Color(1f, 1f, 1f, 0.7f));
            SetAnchors(footer.rectTransform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0),
                new Vector2(0, 65), new Vector2(500, 30));

            // ============================================================
            // CONTROLLER WIRING
            // ============================================================
            var splash = root.AddComponent<SplashScreenController>();
            SerializedObject so = new SerializedObject(splash);
            so.FindProperty("rootCanvasGroup").objectReferenceValue = rootCg;
            so.FindProperty("titleRect").objectReferenceValue = title.rectTransform;
            so.FindProperty("titleText").objectReferenceValue = title;
            so.FindProperty("subtitleText").objectReferenceValue = subtitle;
            so.FindProperty("startButtonRect").objectReferenceValue = launchRT;
            so.FindProperty("startButton").objectReferenceValue = btn;
            so.FindProperty("mainMenuSceneName").stringValue = "MainMenu";
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, SplashScenePath);
            Debug.Log("[CM_UI] Splash scene saved: " + SplashScenePath);
        }

        // ============================================================
        // MAIN MENU SCENE
        // ============================================================

        private static void BuildMainMenuScene()
        {
            Debug.Log("[CM_UI] Building MainMenu scene...");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGO = new GameObject("Main Camera");
            camGO.tag = "MainCamera";
            var cam = camGO.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = SpaceVoid;
            cam.orthographic = true;
            camGO.AddComponent<AudioListener>();

            EnsureEventSystem();

            CreateCanvasRoot("MenuCanvas", out var canvas, out var scaler);
            var root = canvas.gameObject;
            var rootCg = root.GetComponent<CanvasGroup>();

            // Background
            var bg = CreateRect(root.transform, "Background");
            var bgImg = AddImage(bg, SpaceVoid);
            StretchFill(bgImg.rectTransform);

            // Starfield
            BuildStarField(root.transform, 100);

            // Grid overlay
            BuildGridOverlay(root.transform, 80f);

            // Decorative halos
            BuildGlowHalo(root.transform, NeonCyan, 800f, 0.25f);
            BuildGlowHalo(root.transform, NeonMagenta, 600f, 0.20f);

            // Header
            var header = AddText(root.transform, "Header", "SELECT MISSION", 96,
                TextAlignmentOptions.Center, NeonCyan, FontStyles.Bold);
            SetAnchors(header.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1),
                new Vector2(0, -100), new Vector2(1200, 110));
            StyleText(header, NeonMagenta);
            header.characterSpacing = 25;

            // Divider
            var divider = CreateRect(root.transform, "Divider");
            AddImage(divider, NeonCyan);
            SetAnchors(divider.GetComponent<RectTransform>(), new Vector2(0.5f, 1), new Vector2(0.5f, 1),
                new Vector2(0.5f, 1), new Vector2(0, -230), new Vector2(1000, 2));

            var sub = AddText(root.transform, "SubHeader", "// CHOOSE YOUR PROTOCOL //", 28,
                TextAlignmentOptions.Center, new Color(0.7f, 0.75f, 0.85f, 0.9f));
            SetAnchors(sub.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1),
                new Vector2(0, -180), new Vector2(900, 40));

            // Cards container
            var container = CreateRect(root.transform, "CardsContainer");
            var containerRT = container.GetComponent<RectTransform>();
            SetAnchors(containerRT, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0, -20), new Vector2(1500, 500));
            var hLayout = container.AddComponent<HorizontalLayoutGroup>();
            hLayout.spacing = 40;
            hLayout.childAlignment = TextAnchor.MiddleCenter;
            hLayout.childForceExpandWidth = false;
            hLayout.childForceExpandHeight = false;
            hLayout.childControlWidth = false;
            hLayout.childControlHeight = false;

            string[] names = { "TUNNEL", "PISTONS", "OVER" };
            string[] scenes = { "Tunnel", "Pistons", "Over" };
            string[] descriptions = { "Race through narrow passages", "Avoid the crushing pistons", "Survive the final challenge" };

            var menu = root.AddComponent<MainMenuController>();
            var cards = new List<MainMenuController.LevelCardBinding>();

            for (int i = 0; i < names.Length; i++)
            {
                var card = BuildLevelCard(container.transform, names[i], scenes[i], descriptions[i], i + 1);
                cards.Add(card);
            }

            // Bottom buttons
            var btnRow = CreateRect(root.transform, "BottomBar");
            var btnRowRT = btnRow.GetComponent<RectTransform>();
            SetAnchors(btnRowRT, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0),
                new Vector2(0, 60), new Vector2(720, 70));
            var hg = btnRow.AddComponent<HorizontalLayoutGroup>();
            hg.spacing = 20; hg.childAlignment = TextAnchor.MiddleCenter;
            hg.childControlHeight = true; hg.childControlWidth = true;
            hg.childForceExpandHeight = true; hg.childForceExpandWidth = true;

            var resetBtn = MakeAngularButton(btnRow.transform, "ResetButton", "RESET PROGRESS", NeonMagenta);
            var quitBtn  = MakeAngularButton(btnRow.transform, "QuitButton",  "QUIT",            DangerRed);

            // Wire menu controller
            SerializedObject so = new SerializedObject(menu);
            so.FindProperty("rootCanvasGroup").objectReferenceValue = rootCg;
            so.FindProperty("titleRect").objectReferenceValue = header.rectTransform;
            so.FindProperty("resetProgressButton").objectReferenceValue = resetBtn;
            so.FindProperty("quitButton").objectReferenceValue = quitBtn;

            var cardsProp = so.FindProperty("cards");
            cardsProp.arraySize = cards.Count;
            for (int i = 0; i < cards.Count; i++)
            {
                var elem = cardsProp.GetArrayElementAtIndex(i);
                elem.FindPropertyRelative("displayName").stringValue = cards[i].displayName;
                elem.FindPropertyRelative("sceneName").stringValue = cards[i].sceneName;
                elem.FindPropertyRelative("cardRoot").objectReferenceValue = cards[i].cardRoot;
                elem.FindPropertyRelative("cardButton").objectReferenceValue = cards[i].cardButton;
                elem.FindPropertyRelative("titleLabel").objectReferenceValue = cards[i].titleLabel;
                elem.FindPropertyRelative("statusLabel").objectReferenceValue = cards[i].statusLabel;
                elem.FindPropertyRelative("lockOverlay").objectReferenceValue = cards[i].lockOverlay;
                elem.FindPropertyRelative("accentBar").objectReferenceValue = cards[i].accentBar;
                elem.FindPropertyRelative("canvasGroup").objectReferenceValue = cards[i].canvasGroup;
            }
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, MainMenuPath);
            Debug.Log("[CM_UI] MainMenu scene saved: " + MainMenuPath);
        }

        private static MainMenuController.LevelCardBinding BuildLevelCard(
            Transform parent, string title, string sceneName, string desc, int number)
        {
            var go = CreateRect(parent, $"Card_{title}");
            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(440, 500);

            BuildAngularPanel(go.transform, new Vector2(440, 500), PanelGlass, NeonCyan);
            var btn = MakeButton(go, PanelGlass, new Color(0.08f, 0.10f, 0.20f, 1f));
            var cg = go.AddComponent<CanvasGroup>();

            // Accent bar at top (gradient)
            var accentBar = CreateRect(go.transform, "AccentBar");
            BuildGradientBar(accentBar.transform, "GradientFill", new Vector2(440, 12), NeonCyan, NeonMagenta);
            SetAnchors(accentBar.GetComponent<RectTransform>(), new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1),
                new Vector2(0, -6), new Vector2(0, 12));
            accentBar.GetComponentInChildren<Image>().raycastTarget = false;

            // Big number
            var num = AddText(go.transform, "Number", number.ToString("00"), 220,
                TextAlignmentOptions.Center, new Color(0.145f, 0.851f, 1.000f, 0.10f), FontStyles.Bold);
            SetAnchors(num.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1),
                new Vector2(0, -180), new Vector2(300, 200));
            num.raycastTarget = false;

            // Mission tag
            var missionTag = AddText(go.transform, "MissionTag", $"MISSION_{number:00}", 22,
                TextAlignmentOptions.Center, NeonMagenta);
            SetAnchors(missionTag.rectTransform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1),
                new Vector2(0, -140), new Vector2(300, 30));
            missionTag.characterSpacing = 10;
            missionTag.raycastTarget = false;

            // Title
            var titleLbl = AddText(go.transform, "Title", title, 64,
                TextAlignmentOptions.Center, Color.white, FontStyles.Bold);
            SetAnchors(titleLbl.rectTransform, new Vector2(0, 0.5f), new Vector2(1, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0, 40), new Vector2(0, 80));
            StyleText(titleLbl, NeonCyan);
            titleLbl.characterSpacing = 15;
            titleLbl.raycastTarget = false;

            // Divider
            var cardDivider = CreateRect(go.transform, "Divider");
            AddImage(cardDivider, NeonCyan);
            SetAnchors(cardDivider.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), new Vector2(0, 5), new Vector2(240, 2));
            cardDivider.GetComponentInChildren<Image>().raycastTarget = false;

            // Description
            var descLbl = AddText(go.transform, "Desc", desc, 22,
                TextAlignmentOptions.Center, new Color(0.75f, 0.8f, 0.9f, 1f));
            SetAnchors(descLbl.rectTransform, new Vector2(0, 0.5f), new Vector2(1, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0, -40), new Vector2(-30, 60));
            descLbl.enableWordWrapping = true;
            descLbl.raycastTarget = false;

            // Status label (READY / LOCKED)
            var status = AddText(go.transform, "Status", "READY", 30,
                TextAlignmentOptions.Center, NeonCyan, FontStyles.Bold);
            SetAnchors(status.rectTransform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0),
                new Vector2(0, 50), new Vector2(300, 50));
            status.raycastTarget = false;

            // Lock overlay
            var lockOverlayGO = CreateRect(go.transform, "LockOverlay");
            var lockImg = AddImage(lockOverlayGO, new Color(0.0f, 0.0f, 0.0f, 0.55f));
            StretchFill(lockImg.rectTransform);
            lockImg.raycastTarget = false;

            var lockIcon = AddText(lockOverlayGO.transform, "LockIcon", "[ LOCKED ]", 64,
                TextAlignmentOptions.Center, DangerRed, FontStyles.Bold);
            StretchFill(lockIcon.rectTransform);
            lockIcon.raycastTarget = false;

            lockOverlayGO.SetActive(false);

            return new MainMenuController.LevelCardBinding
            {
                displayName = title,
                sceneName = sceneName,
                cardRoot = rt,
                cardButton = btn,
                titleLabel = titleLbl,
                statusLabel = status,
                lockOverlay = lockImg,
                accentBar = accentBar.GetComponentInChildren<Image>(),
                canvasGroup = cg
            };
        }

        // ============================================================
        // INJECT INTO LEVEL SCENES
        // ============================================================

        private static void InjectIntoLevelScene(string scenePath, string label, int levelIndex, string medalConfigPath)
        {
            if (!File.Exists(scenePath))
            {
                Debug.LogWarning($"[CM_UI] Skipping injection: {scenePath} not found.");
                return;
            }
            Debug.Log($"[CM_UI] Injecting UI into level scene: {scenePath}");
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

            var marker = GameObject.Find("CM_UI_Injection");
            if (marker != null) Object.DestroyImmediate(marker);

            var container = new GameObject("CM_UI_Injection");
            EditorSceneManager.MoveGameObjectToScene(container, scene);

            var hudPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(HUDPrefabPath);
            if (hudPrefab != null)
            {
                var hudInstance = (GameObject)PrefabUtility.InstantiatePrefab(hudPrefab);
                hudInstance.transform.SetParent(container.transform, false);
            }
            else
            {
                Debug.LogError("[CM_UI] HUD prefab missing!");
            }

            var resPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(ResultPrefabPath);
            if (resPrefab != null)
            {
                var resInstance = (GameObject)PrefabUtility.InstantiatePrefab(resPrefab);
                resInstance.transform.SetParent(container.transform, false);

                var ctrl = resInstance.GetComponentInChildren<ResultPanelController>();
                if (ctrl != null)
                {
                    var medal = AssetDatabase.LoadAssetAtPath<LevelMedalConfig>(medalConfigPath);
                    if (medal != null)
                    {
                        var so = new SerializedObject(ctrl);
                        so.FindProperty("medalConfig").objectReferenceValue = medal;
                        so.ApplyModifiedPropertiesWithoutUndo();
                    }
                }
            }
            else
            {
                Debug.LogError("[CM_UI] Result prefab missing!");
            }

            var outcomeEvt = AssetDatabase.LoadAssetAtPath<LevelOutcomeEvent>(OutcomeEventPath);
            var flow = Object.FindObjectOfType<LevelFlowService>();
            if (flow != null && outcomeEvt != null)
            {
                var so = new SerializedObject(flow);
                so.FindProperty("levelOutcomeEvent").objectReferenceValue = outcomeEvt;
                so.FindProperty("useResultPanelFlow").boolValue = true;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            var recorderGO = new GameObject("LevelCompletionRecorder");
            recorderGO.transform.SetParent(container.transform, false);
            var recorderType = System.Type.GetType("RocketBoost.Level.LevelCompletionRecorder, Assembly-CSharp");
            if (recorderType != null)
            {
                var recorder = recorderGO.AddComponent(recorderType);
                if (recorder != null)
                {
                    var rso = new SerializedObject(recorder);
                    var p1 = rso.FindProperty("levelOutcomeEvent");
                    if (p1 != null) p1.objectReferenceValue = outcomeEvt;
                    var p2 = rso.FindProperty("explicitLevelIndex");
                    if (p2 != null) p2.intValue = levelIndex;
                    rso.ApplyModifiedPropertiesWithoutUndo();
                }
            }
            else
            {
                Debug.LogWarning("[CM_UI] LevelCompletionRecorder type not found in Assembly-CSharp; skipping.");
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log($"[CM_UI] Injected into {label}");
        }

        // ============================================================
        // BUILD SETTINGS
        // ============================================================

        private static void ConfigureBuildSettings()
        {
            Debug.Log("[CM_UI] Configuring build settings...");
            var paths = new[]
            {
                SplashScenePath,
                MainMenuPath,
                TunnelScenePath,
                PistonsScenePath,
                OverScenePath
            };
            var scenes = new List<EditorBuildSettingsScene>();
            foreach (var p in paths)
            {
                if (File.Exists(p))
                {
                    scenes.Add(new EditorBuildSettingsScene(p, true));
                }
                else
                {
                    Debug.LogWarning($"[CM_UI] Build settings: missing scene {p}");
                }
            }
            EditorBuildSettings.scenes = scenes.ToArray();
            Debug.Log($"[CM_UI] Build settings configured ({scenes.Count} scenes).");
        }
    }
}
#endif
