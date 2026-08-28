#if UNITY_EDITOR
using System.IO;
using MusicFountain.Audio;
using MusicFountain.Config;
using MusicFountain.Fountain;
using MusicFountain.Gameplay;
using MusicFountain.Input;
using MusicFountain.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MusicFountain.Editor
{
    public static class MusicFountainSceneBuilder
    {
        private const string Root = "Assets/MusicFountain";
        private const string ScenePath = Root + "/Scenes/MusicFountainMVP.unity";

        [MenuItem("Tools/Music Fountain/Create or Refresh MVP Scene")]
        public static void Build()
        {
            EnsureFolders();
            EnsureTextMeshProResources();
            EnsureUrp();
            JudgementConfig judgement = LoadOrCreate<JudgementConfig>(Root + "/ScriptableObjects/DefaultJudgement.asset");
            FountainVisualConfig visuals = LoadOrCreate<FountainVisualConfig>(Root + "/ScriptableObjects/DefaultFountainVisual.asset");
            SongDefinition song = LoadOrCreate<SongDefinition>(Root + "/ScriptableObjects/SampleSongDefinition.asset");
            FountainLayout layout = LoadOrCreate<FountainLayout>(Root + "/ScriptableObjects/ThreeFountainLayout.asset");
            LevelDefinition level = LoadOrCreate<LevelDefinition>(Root + "/ScriptableObjects/SampleLevelDefinition.asset");
            ConfigureAssets(song, layout, level, judgement, visuals);
            CreateScene(level);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"Music Fountain MVP scene created at {ScenePath}. Assign an AudioClip to SampleSongDefinition before Play.");
        }

        private static void ConfigureAssets(SongDefinition song, FountainLayout layout, LevelDefinition level, JudgementConfig judgement, FountainVisualConfig visuals)
        {
            Set(song, "bpm", 90d);
            Set(song, "songOffsetSeconds", 0d);
            Set(song, "songName", "Call & Response Test");
            Set(song, "artist", "Placeholder");

            SerializedObject layoutSo = new(layout);
            SerializedProperty entries = layoutSo.FindProperty("fountains");
            entries.arraySize = 3;
            string[] ids = { "low", "mid", "high" };
            string[] labels = { "LOW", "MID", "HIGH" };
            for (int i = 0; i < 3; i++)
            {
                SerializedProperty entry = entries.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("targetId").stringValue = ids[i];
                entry.FindPropertyRelative("displayName").stringValue = labels[i];
                entry.FindPropertyRelative("position").vector3Value = new Vector3((i - 1) * 3.2f, 0f, 0f);
            }
            layoutSo.ApplyModifiedPropertiesWithoutUndo();

            Set(level, "song", song);
            Set(level, "chartJson", AssetDatabase.LoadAssetAtPath<TextAsset>(Root + "/Charts/sample_call_response.json"));
            Set(level, "fountainLayout", layout);
            Set(level, "judgement", judgement);
            Set(level, "visuals", visuals);
        }

        private static void CreateScene(LevelDefinition level)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientLight = new Color(0.08f, 0.12f, 0.2f);
            RenderSettings.ambientMode = AmbientMode.Flat;

            Camera camera = CreateCamera();
            CreateLight();
            CreateWaterSurface();

            FountainTarget[] targets = new FountainTarget[3];
            targets[0] = CreateFountain("LOW Fountain", "low", new Vector3(-3.2f, 0f, 0f), new Color(0.1f, 0.45f, 0.95f));
            targets[1] = CreateFountain("MID Fountain", "mid", Vector3.zero, new Color(0.15f, 0.75f, 1f));
            targets[2] = CreateFountain("HIGH Fountain", "high", new Vector3(3.2f, 0f, 0f), new Color(0.35f, 0.9f, 1f));

            GameObject systems = new("Game Systems");
            AudioSource audioSource = systems.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            SongPlaybackController playback = systems.AddComponent<SongPlaybackController>();
            PhraseController phrases = systems.AddComponent<PhraseController>();
            JudgeSystem judge = systems.AddComponent<JudgeSystem>();
            ScoreSystem score = systems.AddComponent<ScoreSystem>();
            PointerFountainInput pointer = systems.AddComponent<PointerFountainInput>();
            Set(pointer, "raycastCamera", camera);
            Set(pointer, "playback", playback);

            UiReferences ui = CreateUi();
            Set(ui.Debug, "playback", playback);
            Set(ui.Debug, "phrases", phrases);
            Set(ui.Debug, "judge", judge);

            GameSessionController session = systems.AddComponent<GameSessionController>();
            Set(session, "level", level);
            Set(session, "playback", playback);
            Set(session, "phrases", phrases);
            Set(session, "judge", judge);
            Set(session, "score", score);
            Set(session, "pointerInput", pointer);
            Set(session, "fountains", targets);
            Set(session, "startPanel", ui.Start);
            Set(session, "gameplayHud", ui.Hud);
            Set(session, "phaseIndicator", ui.Phase);
            Set(session, "resultPanel", ui.Result);
            Set(session, "debugHud", ui.Debug);

            GameObject eventSystem = new("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            eventSystem.transform.SetParent(null);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        }

        private static Camera CreateCamera()
        {
            GameObject go = new("Main Camera");
            go.tag = "MainCamera";
            Camera camera = go.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.015f, 0.025f, 0.065f);
            camera.fieldOfView = 50f;
            go.transform.SetPositionAndRotation(new Vector3(0f, 6.3f, -11f), Quaternion.Euler(18f, 0f, 0f));
            go.AddComponent<AudioListener>();
            return camera;
        }

        private static void CreateLight()
        {
            GameObject go = new("Moon Light");
            Light light = go.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(0.55f, 0.7f, 1f);
            light.intensity = 1.1f;
            go.transform.rotation = Quaternion.Euler(45f, -25f, 0f);
        }

        private static void CreateWaterSurface()
        {
            GameObject water = GameObject.CreatePrimitive(PrimitiveType.Plane);
            water.name = "Water Surface (decorative)";
            water.transform.localScale = new Vector3(1.4f, 1f, 0.55f);
            water.GetComponent<Renderer>().sharedMaterial = CreateMaterial("WaterSurface", new Color(0.025f, 0.13f, 0.24f), true);
            Object.DestroyImmediate(water.GetComponent<Collider>());
        }

        private static FountainTarget CreateFountain(string name, string id, Vector3 position, Color color)
        {
            GameObject root = new(name);
            root.transform.position = position;
            BoxCollider collider = root.AddComponent<BoxCollider>();
            collider.center = new Vector3(0f, 1.25f, 0f);
            collider.size = new Vector3(2.5f, 3.5f, 2.2f);

            GameObject basin = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            basin.name = "Basin";
            basin.transform.SetParent(root.transform, false);
            basin.transform.localPosition = new Vector3(0f, 0.08f, 0f);
            basin.transform.localScale = new Vector3(1.2f, 0.08f, 1.2f);
            basin.GetComponent<Renderer>().sharedMaterial = CreateMaterial("Basin", new Color(0.07f, 0.12f, 0.18f));
            Object.DestroyImmediate(basin.GetComponent<Collider>());

            GameObject ripple = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            ripple.name = "Ripple";
            ripple.transform.SetParent(root.transform, false);
            ripple.transform.localPosition = new Vector3(0f, 0.18f, 0f);
            ripple.transform.localScale = new Vector3(0.7f, 0.015f, 0.7f);
            ripple.GetComponent<Renderer>().sharedMaterial = CreateMaterial("Ripple", new Color(color.r, color.g, color.b, 0.5f), true);
            Object.DestroyImmediate(ripple.GetComponent<Collider>());

            GameObject column = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            column.name = "Water Column";
            column.transform.SetParent(root.transform, false);
            column.transform.localScale = new Vector3(0.34f, 0.18f, 0.34f);
            Renderer renderer = column.GetComponent<Renderer>();
            renderer.sharedMaterial = CreateMaterial("WaterColumn", color, true);
            Object.DestroyImmediate(column.GetComponent<Collider>());

            GameObject splashGo = new("Splash");
            splashGo.transform.SetParent(root.transform, false);
            splashGo.transform.localPosition = new Vector3(0f, 2.3f, 0f);
            ParticleSystem splash = splashGo.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = splash.main;
            main.playOnAwake = false;
            main.startLifetime = 0.45f;
            main.startSpeed = 1.7f;
            main.startSize = 0.1f;
            main.startColor = color;
            ParticleSystem.EmissionModule emission = splash.emission;
            emission.enabled = false;
            ParticleSystem.ShapeModule shape = splash.shape;
            shape.shapeType = ParticleSystemShapeType.Hemisphere;
            shape.radius = 0.18f;

            FountainVisual visual = root.AddComponent<FountainVisual>();
            Set(visual, "waterColumn", column.transform);
            Set(visual, "waterRenderer", renderer);
            Set(visual, "splash", splash);
            Set(visual, "ripple", ripple.transform);
            FountainTarget target = root.AddComponent<FountainTarget>();
            Set(target, "targetId", id);
            Set(target, "visual", visual);
            return target;
        }

        private static UiReferences CreateUi()
        {
            GameObject canvasGo = new("UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            TMP_Text score = CreateText(canvasGo.transform, "Score", "SCORE  000000", 30, TextAlignmentOptions.TopLeft, new Vector2(30, -25), new Vector2(500, 60), new Vector2(0, 1));
            TMP_Text combo = CreateText(canvasGo.transform, "Combo", "", 30, TextAlignmentOptions.TopRight, new Vector2(-30, -25), new Vector2(500, 60), new Vector2(1, 1));
            TMP_Text phaseText = CreateText(canvasGo.transform, "Phase", "", 64, TextAlignmentOptions.Center, Vector2.zero, new Vector2(800, 120), new Vector2(0.5f, 0.62f));

            GameObject offsetRoot = CreatePanel(canvasGo.transform, "Input Offset", new Color(0, 0, 0, 0.25f), new Vector2(320, 75), new Vector2(0.5f, 0));
            offsetRoot.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 20);
            Slider slider = CreateSlider(offsetRoot.transform);
            TMP_Text offsetText = CreateText(offsetRoot.transform, "Offset Label", "INPUT OFFSET  0 ms", 17, TextAlignmentOptions.Top, new Vector2(0, -4), new Vector2(300, 25), new Vector2(0.5f, 1));

            GameObject startRoot = CreatePanel(canvasGo.transform, "Start Screen", new Color(0.01f, 0.02f, 0.06f, 0.96f), new Vector2(900, 560), new Vector2(0.5f, 0.5f));
            TMP_Text title = CreateText(startRoot.transform, "Title", "MUSIC FOUNTAIN", 58, TextAlignmentOptions.Center, new Vector2(0, 160), new Vector2(800, 90), new Vector2(0.5f, 0.5f));
            title.color = new Color(0.45f, 0.9f, 1f);
            CreateText(startRoot.transform, "Rules", "Listen to the melody.\nWhen ECHO appears, play it back.\n\nLEFT = LOW    CENTER = MID    RIGHT = HIGH", 30, TextAlignmentOptions.Center, new Vector2(0, 40), new Vector2(760, 190), new Vector2(0.5f, 0.5f));
            Button startButton = CreateButton(startRoot.transform, "START", new Vector2(0, -130));

            GameObject resultRoot = CreatePanel(canvasGo.transform, "Result Screen", new Color(0.01f, 0.02f, 0.06f, 0.97f), new Vector2(900, 780), new Vector2(0.5f, 0.5f));
            TMP_Text summary = CreateText(resultRoot.transform, "Summary", "", 30, TextAlignmentOptions.Center, new Vector2(0, 45), new Vector2(780, 600), new Vector2(0.5f, 0.5f));
            Button replay = CreateButton(resultRoot.transform, "REPLAY", new Vector2(0, -310));

            GameObject debugRoot = CreatePanel(canvasGo.transform, "Debug HUD", new Color(0, 0, 0, 0.72f), new Vector2(480, 270), new Vector2(0, 0));
            debugRoot.GetComponent<RectTransform>().anchoredPosition = new Vector2(15, 15);
            TMP_Text debugText = CreateText(debugRoot.transform, "Debug Text", "", 18, TextAlignmentOptions.TopLeft, new Vector2(12, -10), new Vector2(450, 245), new Vector2(0, 1));

            GameplayHUD hud = canvasGo.AddComponent<GameplayHUD>();
            Set(hud, "scoreText", score); Set(hud, "comboText", combo); Set(hud, "inputOffsetSlider", slider); Set(hud, "inputOffsetText", offsetText);
            PhaseIndicator phase = canvasGo.AddComponent<PhaseIndicator>(); Set(phase, "label", phaseText);
            StartPanel start = canvasGo.AddComponent<StartPanel>(); Set(start, "root", startRoot); Set(start, "startButton", startButton);
            ResultPanel result = canvasGo.AddComponent<ResultPanel>(); Set(result, "root", resultRoot); Set(result, "summary", summary); Set(result, "replayButton", replay);
            DebugHud debug = canvasGo.AddComponent<DebugHud>(); Set(debug, "root", debugRoot); Set(debug, "text", debugText); Set(debug, "visible", false);
            resultRoot.SetActive(false);
            debugRoot.SetActive(false);
            return new UiReferences(start, hud, phase, result, debug);
        }

        private static TMP_Text CreateText(Transform parent, string name, string value, float size, TextAlignmentOptions alignment, Vector2 position, Vector2 dimensions, Vector2 anchor)
        {
            GameObject go = new(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = anchor;
            rect.pivot = anchor;
            rect.sizeDelta = dimensions;
            rect.anchoredPosition = position;
            TextMeshProUGUI text = go.GetComponent<TextMeshProUGUI>();
            text.text = value; text.fontSize = size; text.alignment = alignment; text.color = Color.white;
            text.raycastTarget = false;
            return text;
        }

        private static GameObject CreatePanel(Transform parent, string name, Color color, Vector2 size, Vector2 anchor)
        {
            GameObject go = new(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = anchor;
            rect.pivot = anchor;
            rect.sizeDelta = size;
            go.GetComponent<Image>().color = color;
            return go;
        }

        private static Button CreateButton(Transform parent, string label, Vector2 position)
        {
            GameObject go = CreatePanel(parent, label + " Button", new Color(0.08f, 0.55f, 0.75f, 1f), new Vector2(280, 74), new Vector2(0.5f, 0.5f));
            go.GetComponent<RectTransform>().anchoredPosition = position;
            Button button = go.AddComponent<Button>();
            CreateText(go.transform, "Label", label, 30, TextAlignmentOptions.Center, Vector2.zero, new Vector2(260, 70), new Vector2(0.5f, 0.5f));
            return button;
        }

        private static Slider CreateSlider(Transform parent)
        {
            GameObject go = new("Slider", typeof(RectTransform), typeof(Slider));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0);
            rect.pivot = new Vector2(0.5f, 0);
            rect.sizeDelta = new Vector2(280, 28);
            rect.anchoredPosition = new Vector2(0, 10);
            GameObject background = CreatePanel(go.transform, "Background", new Color(1, 1, 1, 0.22f), new Vector2(280, 8), new Vector2(0.5f, 0.5f));
            GameObject handle = CreatePanel(go.transform, "Handle", new Color(0.4f, 0.95f, 1f, 1f), new Vector2(18, 28), new Vector2(0.5f, 0.5f));
            Slider slider = go.GetComponent<Slider>();
            slider.minValue = -300; slider.maxValue = 300; slider.value = 0; slider.wholeNumbers = true;
            slider.targetGraphic = handle.GetComponent<Image>();
            slider.handleRect = handle.GetComponent<RectTransform>();
            return slider;
        }

        private static Material CreateMaterial(string name, Color color, bool transparent = false)
        {
            string path = Root + "/Materials/" + name + ".mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                material = new Material(shader) { name = name };
                AssetDatabase.CreateAsset(material, path);
            }
            material.color = color;
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
            if (transparent && material.HasProperty("_Surface")) material.SetFloat("_Surface", 1f);
            EditorUtility.SetDirty(material);
            return material;
        }

        private static void EnsureUrp()
        {
            const string rendererPath = Root + "/ScriptableObjects/MusicFountainRenderer.asset";
            const string pipelinePath = Root + "/ScriptableObjects/MusicFountainURP.asset";
            UniversalRendererData renderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(rendererPath);
            if (renderer == null)
            {
                renderer = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(renderer, rendererPath);
            }
            UniversalRenderPipelineAsset pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(pipelinePath);
            if (pipeline == null)
            {
                pipeline = ScriptableObject.CreateInstance<UniversalRenderPipelineAsset>();
                AssetDatabase.CreateAsset(pipeline, pipelinePath);
            }
            SerializedObject so = new(pipeline);
            SerializedProperty renderers = so.FindProperty("m_RendererDataList");
            renderers.arraySize = 1;
            renderers.GetArrayElementAtIndex(0).objectReferenceValue = renderer;
            SerializedProperty defaultIndex = so.FindProperty("m_DefaultRendererIndex");
            if (defaultIndex != null) defaultIndex.intValue = 0;
            so.ApplyModifiedPropertiesWithoutUndo();
            GraphicsSettings.defaultRenderPipeline = pipeline;
            QualitySettings.renderPipeline = pipeline;
            EditorUtility.SetDirty(pipeline);
        }

        private static void EnsureTextMeshProResources()
        {
            if (File.Exists("Assets/TextMesh Pro/Resources/TMP Settings.asset")) return;
            TMP_PackageResourceImporter.ImportResources(true, false, false);
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        }

        private static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) return asset;
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static void Set(Object target, string property, Object value)
        {
            SerializedObject so = new(target); so.FindProperty(property).objectReferenceValue = value; so.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(target);
        }
        private static void Set(Object target, string property, string value)
        {
            SerializedObject so = new(target); so.FindProperty(property).stringValue = value; so.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(target);
        }
        private static void Set(Object target, string property, double value)
        {
            SerializedObject so = new(target); so.FindProperty(property).doubleValue = value; so.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(target);
        }
        private static void Set(Object target, string property, bool value)
        {
            SerializedObject so = new(target); so.FindProperty(property).boolValue = value; so.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(target);
        }
        private static void Set<T>(Object target, string property, T[] values) where T : Object
        {
            SerializedObject so = new(target); SerializedProperty p = so.FindProperty(property); p.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            so.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(target);
        }

        private static void EnsureFolders()
        {
            string[] folders = { "Audio", "Charts", "Materials", "Prefabs", "Scenes", "ScriptableObjects" };
            foreach (string folder in folders)
                if (!AssetDatabase.IsValidFolder(Root + "/" + folder)) AssetDatabase.CreateFolder(Root, folder);
        }

        private readonly struct UiReferences
        {
            public UiReferences(StartPanel start, GameplayHUD hud, PhaseIndicator phase, ResultPanel result, DebugHud debug)
            { Start = start; Hud = hud; Phase = phase; Result = result; Debug = debug; }
            public StartPanel Start { get; }
            public GameplayHUD Hud { get; }
            public PhaseIndicator Phase { get; }
            public ResultPanel Result { get; }
            public DebugHud Debug { get; }
        }
    }
}
#endif
