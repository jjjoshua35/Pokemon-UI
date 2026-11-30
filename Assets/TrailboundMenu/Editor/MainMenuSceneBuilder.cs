using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem.UI;
#endif

namespace TrailboundMenu.EditorTools
{
    /// <summary>
    /// Builds the whole main menu scene with one click:
    /// Unity menu bar -> Tools -> Trailbound -> Build Main Menu Scene.
    /// Layout is authored for a 480x270 reference canvas (16:9, pixel-art scale).
    /// </summary>
    public static class MainMenuSceneBuilder
    {
        const string Root = "Assets/TrailboundMenu";
        const string SpritesDir = Root + "/Sprites/";
        const string FontPath = Root + "/Fonts/TrailboundPixel.ttf";
        const string ScenesDir = Root + "/Scenes";
        const string ScenePath = ScenesDir + "/MainMenu.unity";

        enum Corner { TopLeft, TopRight, BottomLeft, BottomRight }

        [MenuItem("Tools/Trailbound/Build Main Menu Scene")]
        public static void Build()
        {
            AssetDatabase.Refresh();
            ConfigureImports();

            Font font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
            if (font == null)
            {
                EditorUtility.DisplayDialog("Trailbound", "Could not find " + FontPath + ". Make sure the TrailboundMenu folder is inside Assets.", "OK");
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            UnityEngine.SceneManagement.Scene scene =
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // ---------------------------------------------------------- camera
            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            Camera cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Hex("#76E0D2");
            cam.orthographic = true;
            camGo.AddComponent<AudioListener>();

            // ---------------------------------------------------------- canvas
            GameObject canvasGo = new GameObject("MenuCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(480f, 270f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            RectTransform root = NewRect("Menu", canvasGo.transform);
            Stretch(root);

            // ---------------------------------------------------------- background
            Image bg = NewImage("Background", root, LoadSprite("bg.png"));
            RectTransform bgRt = bg.rectTransform;
            bgRt.anchorMin = new Vector2(0.5f, 0.5f);
            bgRt.anchorMax = new Vector2(0.5f, 0.5f);
            bgRt.pivot = new Vector2(0.5f, 0.5f);
            bgRt.anchoredPosition = Vector2.zero;
            bgRt.sizeDelta = new Vector2(480f, 270f);
            AspectRatioFitter fit = bg.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fit.aspectRatio = 480f / 270f;

            // ---------------------------------------------------------- platforms + creatures
            Image platR = NewImage("Platform_Right", root, LoadSprite("platform_right.png"));
            Place(platR.rectTransform, Corner.TopRight, 30f, 112f, 170f, 40f);
            Image enemy = NewImage("Creature_Right", root, LoadSprite("creature_enemy.png"));
            Place(enemy.rectTransform, Corner.TopRight, 83f, 62f, 64f, 64f);

            Image platL = NewImage("Platform_Left", root, LoadSprite("platform_left.png"));
            Place(platL.rectTransform, Corner.BottomLeft, 15f, 58f, 220f, 52f);
            Image player = NewImage("Creature_Left", root, LoadSprite("creature_player.png"));
            Place(player.rectTransform, Corner.BottomLeft, 85f, 80f, 80f, 80f);

            // ---------------------------------------------------------- player info panel (top-left)
            Color ink = Hex("#3A3A3A");
            Image panel = NewImage("InfoPanel", root, LoadSprite("info_panel.png"));
            Place(panel.rectTransform, Corner.TopLeft, -2f, 14f, 204f, 44f);

            RectTransform saveInfo = NewRect("SaveInfo", panel.transform);
            Stretch(saveInfo);

            Text nameText = NewText("PlayerName", saveInfo, font, "SUMMER", 16, ink, TextAnchor.UpperLeft);
            Place(nameText.rectTransform, Corner.TopLeft, 12f, 5f, 80f, 16f);
            AddShadow(nameText, Color.white, 2f, -2f);

            Text badges = NewText("Badges", saveInfo, font, "BADGES 3/8", 8, ink, TextAnchor.UpperLeft);
            Place(badges.rectTransform, Corner.TopLeft, 98f, 6f, 70f, 8f);
            AddShadow(badges, Color.white, 1f, -1f);

            Text time = NewText("PlayTime", saveInfo, font, "TIME 12:34", 8, ink, TextAnchor.UpperLeft);
            Place(time.rectTransform, Corner.TopLeft, 98f, 16f, 70f, 8f);
            AddShadow(time, Color.white, 1f, -1f);

            Image tag = NewImage("DexTag", saveInfo, LoadSprite("tag.png"), Image.Type.Sliced);
            Place(tag.rectTransform, Corner.TopLeft, 12f, 28f, 24f, 11f);
            Text dexLabel = NewText("DexLabel", saveInfo, font, "DEX", 8, Hex("#3A2A00"), TextAnchor.UpperLeft);
            Place(dexLabel.rectTransform, Corner.TopLeft, 15f, 30f, 20f, 8f);

            Image barBg = NewImage("DexBar", saveInfo, LoadSprite("bar_bg.png"), Image.Type.Sliced);
            Place(barBg.rectTransform, Corner.TopLeft, 40f, 29f, 84f, 9f);
            Image barFill = NewImage("DexBarFill", saveInfo, LoadSprite("pixel.png"));
            barFill.color = Hex("#3FBF3F");
            Place(barFill.rectTransform, Corner.TopLeft, 43f, 31f, 24f, 5f);

            Text dexCount = NewText("DexCount", saveInfo, font, "024/150", 8, ink, TextAnchor.UpperLeft);
            Place(dexCount.rectTransform, Corner.TopLeft, 130f, 30f, 50f, 8f);

            RectTransform noSave = NewRect("NoSave", panel.transform);
            Stretch(noSave);
            Text noSaveText = NewText("NoSaveText", noSave, font, "NO SAVE DATA", 16, Hex("#5A5A5A"), TextAnchor.UpperLeft);
            Place(noSaveText.rectTransform, Corner.TopLeft, 12f, 14f, 160f, 16f);
            AddShadow(noSaveText, Color.white, 2f, -2f);
            noSave.gameObject.SetActive(false);

            // ---------------------------------------------------------- title (top-right)
            Color navy = Hex("#1D2B53");
            Text title = NewText("Title", root, font, "TRAILBOUND", 24, Hex("#FFEC8C"), TextAnchor.UpperRight);
            Place(title.rectTransform, Corner.TopRight, 17f, 16f, 200f, 24f);
            AddOutline(title, navy, 1f, 1f);
            AddShadow(title, navy, 3f, -3f);

            Image pill = NewImage("TaglinePill", root, LoadSprite("pixel.png"));
            pill.color = navy;
            Place(pill.rectTransform, Corner.TopRight, 13f, 48f, 112f, 12f);
            Text tagline = NewText("Tagline", pill.transform, font, "A PIXEL ADVENTURE", 8, Hex("#FFFDF5"), TextAnchor.UpperLeft);
            Place(tagline.rectTransform, Corner.TopLeft, 5f, 2f, 104f, 8f);

            // ---------------------------------------------------------- bottom bar + dialog box
            Image bar = NewImage("BottomBar", root, LoadSprite("bottom_bar.png"));
            RectTransform barRt = bar.rectTransform;
            barRt.anchorMin = new Vector2(0f, 0f);
            barRt.anchorMax = new Vector2(1f, 0f);
            barRt.pivot = new Vector2(0.5f, 0f);
            barRt.anchoredPosition = Vector2.zero;
            barRt.sizeDelta = new Vector2(0f, 68f);

            Image dialog = NewImage("DialogBox", root, LoadSprite("dialog.png"), Image.Type.Sliced);
            Place(dialog.rectTransform, Corner.BottomLeft, 8f, 8f, 224f, 56f);
            Text hint = NewText("HintText", dialog.transform, font, "CONTINUE YOUR\nADVENTURE?", 16, ink, TextAnchor.UpperLeft);
            Place(hint.rectTransform, Corner.TopLeft, 12f, 10f, 204f, 32f);
            AddShadow(hint, Hex("#D0D0D0"), 2f, -2f);

            // ---------------------------------------------------------- buttons (2 x 2)
            RectTransform buttons = NewRect("Buttons", root);
            Stretch(buttons);

            Image selector = NewImage("Selector", buttons, LoadSprite("selector.png"), Image.Type.Sliced);
            selector.color = Hex("#E0484E");
            Place(selector.rectTransform, Corner.BottomRight, 120f, 34f, 120f, 34f);

            Button continueBtn = NewButton("Button_Continue", buttons, font, "CONTINUE", Hex("#F8A8B8"), 124f, 38f);
            Button newGameBtn = NewButton("Button_NewGame", buttons, font, "NEW GAME", Hex("#C07A1C"), 8f, 38f);
            Button optionsBtn = NewButton("Button_Options", buttons, font, "OPTIONS", Hex("#3FA34D"), 124f, 8f);
            Button quitBtn = NewButton("Button_Quit", buttons, font, "QUIT", Hex("#3A86D0"), 8f, 8f);

            // ---------------------------------------------------------- controller
            GameObject ctrlGo = new GameObject("MainMenuController");
            MainMenuController ctrl = ctrlGo.AddComponent<MainMenuController>();
            ctrl.continueButton = continueBtn;
            ctrl.newGameButton = newGameBtn;
            ctrl.optionsButton = optionsBtn;
            ctrl.quitButton = quitBtn;
            ctrl.selector = selector.rectTransform;
            ctrl.hintText = hint;
            ctrl.saveInfoRoot = saveInfo.gameObject;
            ctrl.noSaveRoot = noSave.gameObject;
            ctrl.bobbers = new RectTransform[] { enemy.rectTransform, player.rectTransform };
            ctrl.nameText = nameText;
            ctrl.badgesText = badges;
            ctrl.timeText = time;
            ctrl.dexCountText = dexCount;
            ctrl.dexBarFill = barFill.rectTransform;
            ctrl.hasSave = true;
            ctrl.gameSceneName = "Game";

            // ---------------------------------------------------------- event system
            GameObject esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            InputSystemUIInputModule module = esGo.AddComponent<InputSystemUIInputModule>();
            module.AssignDefaultActions();
#else
            esGo.AddComponent<StandaloneInputModule>();
#endif

            // ---------------------------------------------------------- save + register
            Directory.CreateDirectory(ScenesDir);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            AddToBuildSettings(ScenePath);
            AssetDatabase.Refresh();
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);

            EditorUtility.DisplayDialog("Trailbound",
                "Main menu scene created:\n" + ScenePath +
                "\n\nPress Play to try it. Set the Game view aspect to 16:9 (for example 1920x1080).", "OK");
        }

        [MenuItem("Tools/Trailbound/Fix Sprite And Font Import Settings")]
        public static void ConfigureImports()
        {
            ConfigureTexture("bg.png", Vector4.zero);
            ConfigureTexture("platform_right.png", Vector4.zero);
            ConfigureTexture("platform_left.png", Vector4.zero);
            ConfigureTexture("creature_enemy.png", Vector4.zero);
            ConfigureTexture("creature_player.png", Vector4.zero);
            ConfigureTexture("info_panel.png", Vector4.zero);
            ConfigureTexture("bottom_bar.png", Vector4.zero);
            ConfigureTexture("pixel.png", Vector4.zero);
            ConfigureTexture("button.png", new Vector4(8f, 8f, 8f, 8f));
            ConfigureTexture("selector.png", new Vector4(8f, 8f, 8f, 8f));
            ConfigureTexture("dialog.png", new Vector4(8f, 8f, 8f, 8f));
            ConfigureTexture("tag.png", new Vector4(3f, 3f, 3f, 3f));
            ConfigureTexture("bar_bg.png", new Vector4(3f, 3f, 3f, 3f));

            TrueTypeFontImporter fi = AssetImporter.GetAtPath(FontPath) as TrueTypeFontImporter;
            if (fi != null)
            {
                fi.fontRenderingMode = FontRenderingMode.HintedRaster; // crisp, no anti-aliasing
                fi.SaveAndReimport();
            }
        }

        // ================================================================ import helpers

        static void ConfigureTexture(string file, Vector4 border)
        {
            string path = SpritesDir + file;
            TextureImporter imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp == null)
            {
                Debug.LogWarning("[Trailbound] Texture not found: " + path);
                return;
            }
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.spritePixelsPerUnit = 100f;
            imp.filterMode = FilterMode.Point;
            imp.mipmapEnabled = false;
            imp.alphaIsTransparency = true;
            imp.npotScale = TextureImporterNPOTScale.None;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.wrapMode = TextureWrapMode.Clamp;
            imp.spriteBorder = border;
            imp.SaveAndReimport();
        }

        static Sprite LoadSprite(string file)
        {
            Sprite s = AssetDatabase.LoadAssetAtPath<Sprite>(SpritesDir + file);
            if (s == null) throw new System.Exception("[Trailbound] Missing sprite: " + SpritesDir + file);
            return s;
        }

        static void AddToBuildSettings(string scenePath)
        {
            List<EditorBuildSettingsScene> list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].path == scenePath) return;
            }
            list.Insert(0, new EditorBuildSettingsScene(scenePath, true));
            EditorBuildSettings.scenes = list.ToArray();
        }

        // ================================================================ UI helpers

        static Color Hex(string hex)
        {
            Color c = Color.white;
            ColorUtility.TryParseHtmlString(hex, out c);
            return c;
        }

        static RectTransform NewRect(string name, Transform parent)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go.GetComponent<RectTransform>();
        }

        static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        static void Place(RectTransform rt, Corner corner, float x, float y, float w, float h)
        {
            Vector2 a;
            Vector2 pos;
            switch (corner)
            {
                case Corner.TopLeft: a = new Vector2(0f, 1f); pos = new Vector2(x, -y); break;
                case Corner.TopRight: a = new Vector2(1f, 1f); pos = new Vector2(-x, -y); break;
                case Corner.BottomLeft: a = new Vector2(0f, 0f); pos = new Vector2(x, y); break;
                default: a = new Vector2(1f, 0f); pos = new Vector2(-x, y); break;
            }
            rt.anchorMin = a;
            rt.anchorMax = a;
            rt.pivot = a;
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(w, h);
        }

        static Image NewImage(string name, Transform parent, Sprite sprite)
        {
            return NewImage(name, parent, sprite, Image.Type.Simple);
        }

        static Image NewImage(string name, Transform parent, Sprite sprite, Image.Type type)
        {
            RectTransform rt = NewRect(name, parent);
            Image img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.type = type;
            img.raycastTarget = false;
            return img;
        }

        static Text NewText(string name, Transform parent, Font font, string value, int size, Color color, TextAnchor align)
        {
            RectTransform rt = NewRect(name, parent);
            Text t = rt.gameObject.AddComponent<Text>();
            t.font = font;
            t.fontSize = size;
            t.fontStyle = FontStyle.Normal;
            t.text = value;
            t.color = color;
            t.alignment = align;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.supportRichText = false;
            t.raycastTarget = false;
            return t;
        }

        static void AddShadow(Text t, Color color, float dx, float dy)
        {
            Shadow s = t.gameObject.AddComponent<Shadow>();
            s.effectColor = color;
            s.effectDistance = new Vector2(dx, dy);
        }

        static void AddOutline(Text t, Color color, float dx, float dy)
        {
            Outline o = t.gameObject.AddComponent<Outline>();
            o.effectColor = color;
            o.effectDistance = new Vector2(dx, dy);
        }

        static Button NewButton(string name, Transform parent, Font font, string label, Color tint, float fromRight, float fromBottom)
        {
            Image img = NewImage(name, parent, LoadSprite("button.png"), Image.Type.Sliced);
            img.raycastTarget = true;
            img.color = tint;
            Place(img.rectTransform, Corner.BottomRight, fromRight, fromBottom, 112f, 26f);

            Button btn = img.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            ColorBlock cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = Color.white;
            cb.selectedColor = Color.white;
            cb.pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f);
            cb.disabledColor = new Color(0.55f, 0.55f, 0.55f, 1f);
            cb.colorMultiplier = 1f;
            cb.fadeDuration = 0f;
            btn.colors = cb;

            img.gameObject.AddComponent<MenuButtonHover>();

            Text t = NewText("Label", img.transform, font, label, 16, Color.white, TextAnchor.UpperCenter);
            Place(t.rectTransform, Corner.TopLeft, 0f, 5f, 112f, 16f);
            AddShadow(t, Hex("#404040"), 2f, -2f);
            return btn;
        }
    }
}
