using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using MutationSurvivor.App;
using MutationSurvivor.Content;
using MutationSurvivor.Gameplay.Planar;
using MutationSurvivor.Gameplay.Player;
using MutationSurvivor.Physics3D;
using MutationSurvivor.Presentation;
using MutationSurvivor.UI;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object = UnityEngine.Object;

namespace MutationSurvivor.EditorTools
{
    /// <summary>
    /// One-shot, idempotent project setup for the 2.5D target (M1 rewrite; the 2D version is superseded, P17 and P29).
    /// Run from the menu "Mutation Survivor > Setup > Run Foundation Setup" or in batch mode:
    /// Unity -batchmode -quit -projectPath . -executeMethod MutationSurvivor.EditorTools.FoundationSetup.RunAll
    ///
    /// Creates: layers, the Physics (3D) collision matrix (with a self-check), three URP Universal (3D) pipeline and
    /// renderer assets (PC, Android, Web) mapped to the Quality levels, content assets, placeholder materials, and the
    /// Bootstrap, Menu and Arena scenes (Arena = 3D arena built from primitives).
    /// It never deletes anything: the obsolete 2D assets stay until the owner approves their removal (P29).
    /// Every failure throws with the name of the missing thing. Unity APIs only, no external packages.
    /// STATUS: Implemented, NOT compiled or run. Unity 6 / URP 17 API names written from memory are listed in
    /// MIGRATION_VERIFICATION.md.
    /// </summary>
    public static class FoundationSetup
    {
        private const string GameRoot = "Assets/Game";
        private const string ControlsPath = GameRoot + "/Settings/Input/MutationSurvivorControls.inputactions";
        private const string ConfigPath = GameRoot + "/Content/Config/GameConfig.asset";
        private const string PlayerAssetPath = GameRoot + "/Content/Actors/Player.asset";
        private const string UrpFolder = GameRoot + "/Settings/URP";
        private const string MaterialsFolder = GameRoot + "/Art/Materials";
        private const string BootstrapScene = GameRoot + "/Scenes/Bootstrap/Bootstrap.unity";
        private const string MenuScene = GameRoot + "/Scenes/Menu/Menu.unity";
        private const string ArenaScene = GameRoot + "/Scenes/Arena/Arena.unity";

        // Render configurations (P20). Names are Proposed.
        private const string ConfigPc = "PC";
        private const string ConfigAndroid = "Android";
        private const string ConfigWeb = "Web";
        private static readonly string[] RenderConfigs = { ConfigPc, ConfigAndroid, ConfigWeb };

        // Placeholder per-configuration values. NOT budgets and NOT validated: replace from M2 profiling (P20, P37).
        private const float ShadowDistanceUnits = 40f;     // camera is 20 m above the ground (P19); covers ground and walls
        private const int PcShadowMapResolution = 2048;
        private const int MobileShadowMapResolution = 1024; // Android and Web

        // Physics layers (user layers start at 6). Unchanged from the Chat 1 matrix except Enemy x Enemy (P26, P38).
        private static readonly string[] Layers = { "Player", "Enemy", "PlayerProjectile", "EnemyProjectile", "Pickup", "World", "Hazard" };
        private const int FirstUserLayer = 6;

        // Placeholder presentation sizes in metres (not budgets, not final art).
        private const float WallHeight = 1.5f;
        private const float ObstacleHeight = 1.0f;
        private const float FloorThickness = 0.2f;
        private const float PlayerVisualHeight = 1.8f;

        [MenuItem("Mutation Survivor/Setup/Run Foundation Setup")]
        public static void RunAll()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("Stop Play Mode before running Foundation Setup.");
                return;
            }

            try
            {
                ConfigureLayers();
                ConfigurePhysicsMatrix();
                ConfigureProjectSettings();
                CreateRenderPipelines();
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                CreateContentAssets();
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                CreateScenes();
                AssetDatabase.SaveAssets();
                Debug.Log("Mutation Survivor 2.5D foundation setup finished. Obsolete 2D assets are removed separately with " +
                          "Mutation Survivor/Setup/Remove Obsolete 2D Assets (P46). " +
                          "If Active Input Handling was changed, restart the Editor when prompted.");
            }
            catch (Exception e)
            {
                Debug.LogError("Foundation setup failed: " + e);
                if (Application.isBatchMode) EditorApplication.Exit(1);
            }
        }

        // ---------- Layers and the Physics (3D) collision matrix ----------

        private static void ConfigureLayers()
        {
            var tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            var layers = tagManager.FindProperty("layers");
            for (int i = 0; i < Layers.Length; i++)
            {
                var element = layers.GetArrayElementAtIndex(FirstUserLayer + i);
                if (string.IsNullOrEmpty(element.stringValue)) element.stringValue = Layers[i];
                else if (element.stringValue != Layers[i])
                    throw new InvalidOperationException($"Layer slot {FirstUserLayer + i} is named '{element.stringValue}' but '{Layers[i]}' is required. Rename it in Project Settings > Tags and Layers, then re-run.");
            }
            // Sorting layers are obsolete for 3D meshes (P29); existing ones are left untouched, none are created.
            tagManager.ApplyModifiedPropertiesWithoutUndo();
        }

        private static bool[,] BuildCollisionMatrix()
        {
            const int P = 0, E = 1, PP = 2, EP = 3, PK = 4, W = 5, H = 6;
            int n = Layers.Length;
            bool[,] collide = new bool[n, n];
            void Pair(int a, int b) { collide[a, b] = true; collide[b, a] = true; }
            Pair(P, E); Pair(P, EP); Pair(P, PK); Pair(P, W); Pair(P, H);
            Pair(E, PP); Pair(E, W); Pair(E, H);   // Enemy x Enemy is OFF in 3D: enemies use steering and separation (P26, P38)
            Pair(PP, W); Pair(EP, W);
            return collide;
        }

        private static void ConfigurePhysicsMatrix()
        {
            bool[,] collide = BuildCollisionMatrix();
            int n = Layers.Length;

            // Use the Physics API instead of writing the serialized matrix by hand: the stored layout is triangular and a
            // manual write once produced an all-unticked 2D matrix (Chat 1 lesson).
            for (int a = 0; a < n; a++)
                for (int b = a; b < n; b++)
                    Physics.IgnoreLayerCollision(FirstUserLayer + a, FirstUserLayer + b, !collide[a, b]);

            var settings = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/DynamicsManager.asset");
            if (settings.Length > 0) EditorUtility.SetDirty(settings[0]);

            // Self-check so a bad result fails immediately.
            for (int a = 0; a < n; a++)
            {
                for (int b = a; b < n; b++)
                {
                    bool collides = !Physics.GetIgnoreLayerCollision(FirstUserLayer + a, FirstUserLayer + b);
                    if (collides != collide[a, b])
                        throw new InvalidOperationException($"Physics (3D) collision matrix mismatch: {Layers[a]} x {Layers[b]} expected {collide[a, b]} but is {collides}. Set it manually in Project Settings > Physics.");
                }
            }
        }

        // ---------- Project settings ----------

        private static void ConfigureProjectSettings()
        {
            PlayerSettings.productName = "Mutation Survivor";
            PlayerSettings.colorSpace = ColorSpace.Linear;

            // Windows
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.resizableWindow = true;

            // Android (orientation is PROPOSED landscape; Pending approval)
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            try
            {
                PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
                PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            }
            catch (Exception e)
            {
                Debug.LogWarning("Android settings skipped (Android Build Support module missing?): " + e.Message);
            }

            // Input System only (requires Editor restart)
            var projectSettings = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
            var handler = projectSettings.FindProperty("activeInputHandler");
            if (handler != null && handler.intValue != 1)
            {
                handler.intValue = 1;
                projectSettings.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        // ---------- URP Universal (3D) renderer: PC, Android and Web configurations ----------

        private static string PipelinePath(string config) => $"{UrpFolder}/UniversalRP3D_{config}.asset";
        private static string RendererPath(string config) => $"{UrpFolder}/UniversalRenderer3D_{config}.asset";

        /// <summary>Quality level to configuration. Chosen to match the template's per-platform defaults
        /// (Standalone 5, Android 2, WebGL 3) so no per-platform default has to change: 0-2 Android, 3 Web, 4 and above PC.</summary>
        private static string ConfigForQualityLevel(int level) => level <= 2 ? ConfigAndroid : level == 3 ? ConfigWeb : ConfigPc;

        private static void CreateRenderPipelines()
        {
            EnsureFolder(UrpFolder);
            var pipelines = new Dictionary<string, UniversalRenderPipelineAsset>();

            foreach (string config in RenderConfigs)
            {
                var rendererData = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(RendererPath(config));
                if (rendererData == null)
                {
                    rendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
                    AssetDatabase.CreateAsset(rendererData, RendererPath(config));
                }

                var urp = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelinePath(config));
                if (urp == null)
                {
                    urp = UniversalRenderPipelineAsset.Create(rendererData);
                    AssetDatabase.CreateAsset(urp, PipelinePath(config));
                }

                ConfigurePipeline(urp, config);
                EditorUtility.SetDirty(rendererData);
                pipelines[config] = urp;
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            // Reload by GUID so the assigned references are the persisted assets, not the in-memory instances.
            foreach (string config in RenderConfigs)
                pipelines[config] = Require<UniversalRenderPipelineAsset>(PipelinePath(config));

            GraphicsSettings.defaultRenderPipeline = pipelines[ConfigPc];
            int original = QualitySettings.GetQualityLevel();
            int count = QualitySettings.names.Length;
            for (int i = 0; i < count; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.renderPipeline = pipelines[ConfigForQualityLevel(i)];
            }
            QualitySettings.SetQualityLevel(original, false);

            VerifyRenderPipelines(pipelines);
        }

        private static void ConfigurePipeline(UniversalRenderPipelineAsset urp, string config)
        {
            var so = new SerializedObject(urp);
            bool pc = config == ConfigPc;

            // P21 (Proposed): single main-light cascade, additional lights without shadows, no depth or opaque texture,
            // minimal post-processing. Resolution and HDR differ only to give the three configurations a starting point;
            // all values are placeholders to be replaced from M2 profiling (no budgets are implied).
            Prop(so, "m_MainLightShadowsSupported").boolValue = true;
            Prop(so, "m_MainLightShadowmapResolution").intValue = pc ? PcShadowMapResolution : MobileShadowMapResolution;
            Prop(so, "m_AdditionalLightShadowsSupported").boolValue = false;
            Prop(so, "m_ShadowCascadeCount").intValue = 1;
            Prop(so, "m_ShadowDistance").floatValue = ShadowDistanceUnits;
            Prop(so, "m_SupportsHDR").boolValue = pc;
            Prop(so, "m_MSAA").intValue = 1; // 1 = anti-aliasing off; per-configuration AA is Pending
            Prop(so, "m_RequireDepthTexture").boolValue = false;
            Prop(so, "m_RequireOpaqueTexture").boolValue = false;
            Prop(so, "m_UseSRPBatcher").boolValue = true;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(urp);
        }

        private static SerializedProperty Prop(SerializedObject so, string name)
            => so.FindProperty(name) ?? throw new InvalidOperationException($"Serialized property '{name}' not found on {so.targetObject.name} ({so.targetObject.GetType().Name}). The URP version changed its serialized layout; set this value manually and update FoundationSetup.");

        private static void VerifyRenderPipelines(Dictionary<string, UniversalRenderPipelineAsset> pipelines)
        {
            foreach (var pair in pipelines)
            {
                if (!(pair.Value.scriptableRenderer is UniversalRenderer))
                    throw new InvalidOperationException($"{PipelinePath(pair.Key)} does not use a URP Universal (3D) renderer. If CreateInstance<UniversalRendererData> is not valid in this URP version, create the renderer with Assets > Create > Rendering > URP Asset (with Universal Renderer), name the files exactly as in MIGRATION_VERIFICATION.md, and re-run.");
            }
            if (GraphicsSettings.defaultRenderPipeline != pipelines[ConfigPc])
                throw new InvalidOperationException("Graphics default render pipeline was not set to " + PipelinePath(ConfigPc));
            for (int i = 0; i < QualitySettings.names.Length; i++)
            {
                var expected = pipelines[ConfigForQualityLevel(i)];
                if (QualitySettings.GetRenderPipelineAssetAt(i) != expected)
                    throw new InvalidOperationException($"Quality level {i} ('{QualitySettings.names[i]}') is not mapped to {expected.name}.");
            }
        }

        // ---------- Obsolete 2D asset removal (owner-approved 2026-12-11, P46) ----------

        private static readonly string[] Obsolete2DAssets =
        {
            GameRoot + "/Art/Placeholder",
            GameRoot + "/Settings/URP/Renderer2D.asset",
            GameRoot + "/Settings/URP/UniversalRP2D.asset",
            GameRoot + "/Content/Actors/PlaceholderPlayer.asset",
            "Assets/Settings/Renderer2D.asset",
            "Assets/Settings/UniversalRP.asset",
            "Assets/Settings/Lit2DSceneTemplate.scenetemplate",
            "Assets/Settings/Scenes/URP2DSceneTemplate.unity",
            "Assets/Scenes/SampleScene.unity",
        };

        /// <summary>
        /// Deletes the obsolete 2D template and placeholder assets. Refuses to run unless the default render pipeline and every
        /// quality level already use the 3D configurations (run Foundation Setup first). Keeps InputSystem_Actions.inputactions
        /// (registered as project-wide actions) and the URP global settings and default volume profile.
        /// Missing paths are skipped, so it is safe to run twice.
        /// </summary>
        [MenuItem("Mutation Survivor/Setup/Remove Obsolete 2D Assets")]
        public static void RemoveObsolete2DAssets()
        {
            try
            {
                var defaultPipeline = GraphicsSettings.defaultRenderPipeline;
                if (defaultPipeline == null || !defaultPipeline.name.StartsWith("UniversalRP3D_"))
                    throw new InvalidOperationException("Default render pipeline is not a UniversalRP3D_* asset. Run Foundation Setup first.");
                for (int i = 0; i < QualitySettings.names.Length; i++)
                {
                    var asset = QualitySettings.GetRenderPipelineAssetAt(i);
                    if (asset == null || !asset.name.StartsWith("UniversalRP3D_"))
                        throw new InvalidOperationException("Quality level " + i + " does not use a UniversalRP3D_* asset. Run Foundation Setup first.");
                }

                int removed = 0;
                foreach (var path in Obsolete2DAssets)
                {
                    if (AssetDatabase.LoadMainAssetAtPath(path) == null) { Debug.Log("Already gone: " + path); continue; }
                    if (!AssetDatabase.DeleteAsset(path)) throw new InvalidOperationException("Could not delete " + path);
                    Debug.Log("Removed obsolete 2D asset: " + path);
                    removed++;
                }
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                Debug.Log("Obsolete 2D asset removal finished (" + removed + " removed). Run Foundation Setup again, then both test suites.");
            }
            catch (Exception e)
            {
                Debug.LogError("Removing obsolete 2D assets failed: " + e);
            }
        }

        // ---------- Content assets ----------

        private static void CreateContentAssets()
        {
            var controls = AssetDatabase.LoadAssetAtPath<InputActionAsset>(ControlsPath);
            if (controls == null) throw new InvalidOperationException("Controls asset not found/imported at " + ControlsPath);

            var player = LoadOrCreate<PlayerDefinition>(PlayerAssetPath);
            SetString(player, "id", "actor.player");

            var config = LoadOrCreate<GameConfig>(ConfigPath);
            SetString(config, "id", "config.game");
            SetRef(config, "controls", controls);
        }

        // ---------- Scenes ----------

        private static void CreateScenes()
        {
            AssetDatabase.SaveAssets();
            var config = Require<GameConfig>(ConfigPath);
            var playerDefinition = Require<PlayerDefinition>(PlayerAssetPath);

            var floorMat = LoadOrCreateMaterial("M_Floor", new Color(0.16f, 0.2f, 0.18f));
            var wallMat = LoadOrCreateMaterial("M_Wall", new Color(0.3f, 0.3f, 0.34f));
            var obstacleMat = LoadOrCreateMaterial("M_Obstacle", new Color(0.45f, 0.3f, 0.35f));
            var playerMat = LoadOrCreateMaterial("M_Player", playerDefinition.Tint);
            var markerMat = LoadOrCreateMaterial("M_FacingMarker", new Color(1f, 0.85f, 0.2f));
            AssetDatabase.SaveAssets();
            floorMat = Require<Material>(MaterialPath("M_Floor"));
            wallMat = Require<Material>(MaterialPath("M_Wall"));
            obstacleMat = Require<Material>(MaterialPath("M_Obstacle"));
            playerMat = Require<Material>(MaterialPath("M_Player"));
            markerMat = Require<Material>(MaterialPath("M_FacingMarker"));

            int worldLayer = RequireLayer("World");
            int playerLayer = RequireLayer("Player");

            // NewScene(Single) unloads unused assets, which destroys any ScriptableObject or Material loaded earlier
            // (seen as "the value to assign is null"). Resolve every asset again from disk after each NewScene.
            void ReloadAssets()
            {
                config = Require<GameConfig>(ConfigPath);
                playerDefinition = Require<PlayerDefinition>(PlayerAssetPath);
                floorMat = Require<Material>(MaterialPath("M_Floor"));
                wallMat = Require<Material>(MaterialPath("M_Wall"));
                obstacleMat = Require<Material>(MaterialPath("M_Obstacle"));
                playerMat = Require<Material>(MaterialPath("M_Player"));
                markerMat = Require<Material>(MaterialPath("M_FacingMarker"));
            }

            // Bootstrap
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            ReloadAssets();
            CreateCamera("Main Camera", new Color(0.05f, 0.05f, 0.08f), false, config);
            var boot = new GameObject("Bootstrapper").AddComponent<Bootstrapper>();
            SetRef(boot, "config", config);
            SaveScene(scene, BootstrapScene);

            // Menu
            scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            ReloadAssets();
            CreateCamera("Main Camera", new Color(0.05f, 0.05f, 0.08f), false, config);
            new GameObject("MainMenuController").AddComponent<MainMenuController>();
            SaveScene(scene, MenuScene);

            // Arena (foundation test scene, 3D)
            scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            ReloadAssets();
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.34f, 0.36f, 0.4f);

            var cam = CreateCamera("Main Camera", new Color(0.04f, 0.06f, 0.05f), true, config);

            // One angled main directional light with shadows (P21, Proposed): vertical shape casts readable ground shadows.
            var lightGo = new GameObject("Main Light");
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.shadows = LightShadows.Soft;
            light.intensity = 1.1f;
            light.color = new Color(1f, 0.96f, 0.9f);
            RenderSettings.sun = light;

            float aw = config.ArenaWidth, ah = config.ArenaHeight;
            var env = new GameObject("Environment").transform;
            // Floor: top surface at Y = 0, no collider (aiming uses ray-plane math, not a physics floor).
            MakeBox("Floor", env, new Vector2(0f, 0f), new Vector2(aw, ah), -FloorThickness * 0.5f, FloorThickness, floorMat, 0, false);
            float wy = WallHeight * 0.5f;
            MakeBox("Wall_Top", env, new Vector2(0f, ah / 2f + 0.5f), new Vector2(aw + 2f, 1f), wy, WallHeight, wallMat, worldLayer, true);
            MakeBox("Wall_Bottom", env, new Vector2(0f, -ah / 2f - 0.5f), new Vector2(aw + 2f, 1f), wy, WallHeight, wallMat, worldLayer, true);
            MakeBox("Wall_Left", env, new Vector2(-aw / 2f - 0.5f, 0f), new Vector2(1f, ah), wy, WallHeight, wallMat, worldLayer, true);
            MakeBox("Wall_Right", env, new Vector2(aw / 2f + 0.5f, 0f), new Vector2(1f, ah), wy, WallHeight, wallMat, worldLayer, true);
            float oy = ObstacleHeight * 0.5f;
            MakeBox("Obstacle_A", env, new Vector2(-4f, 1.5f), new Vector2(2f, 1.2f), oy, ObstacleHeight, obstacleMat, worldLayer, true);
            MakeBox("Obstacle_B", env, new Vector2(3.5f, -2f), new Vector2(1.5f, 2.5f), oy, ObstacleHeight, obstacleMat, worldLayer, true);
            MakeBox("Obstacle_C", env, new Vector2(0.5f, 3f), new Vector2(3f, 0.8f), oy, ObstacleHeight, obstacleMat, worldLayer, true);

            // Player: physics Root (pivot at the feet on Y = 0) + separate Visual child (P27).
            float radius = playerDefinition.Radius;
            var playerGo = new GameObject("Player") { layer = playerLayer };
            playerGo.transform.position = Vector3.zero;
            var body = playerGo.AddComponent<Rigidbody>();
            PlayerBody3D.ApplyPlanarBodySettings(body);
            var collider = playerGo.AddComponent<SphereCollider>();
            collider.radius = radius;
            collider.center = new Vector3(0f, radius, 0f);

            var visualRoot = new GameObject("Visual");
            visualRoot.transform.SetParent(playerGo.transform, false);
            var capsule = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            capsule.name = "Body";
            capsule.transform.SetParent(visualRoot.transform, false);
            capsule.transform.localPosition = new Vector3(0f, PlayerVisualHeight * 0.5f, 0f);
            capsule.transform.localScale = new Vector3(radius * 2f, PlayerVisualHeight * 0.5f, radius * 2f);
            Object.DestroyImmediate(capsule.GetComponent<Collider>());
            capsule.GetComponent<MeshRenderer>().sharedMaterial = playerMat;
            var marker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            marker.name = "FacingMarker";
            marker.transform.SetParent(visualRoot.transform, false);
            marker.transform.localPosition = new Vector3(0f, PlayerVisualHeight * 0.7f, radius);
            marker.transform.localScale = new Vector3(0.25f, 0.25f, 0.5f);
            Object.DestroyImmediate(marker.GetComponent<Collider>());
            marker.GetComponent<MeshRenderer>().sharedMaterial = markerMat;

            var playerBody = playerGo.AddComponent<PlayerBody3D>();
            playerGo.AddComponent<PlayerAnimationBridge>();
            var visualAdapter = playerGo.AddComponent<PlayerVisualAdapter>();
            SetRef(visualAdapter, "visual", visualRoot.transform);

            var hud = new GameObject("FoundationHud").AddComponent<FoundationHud>();

            var controller = new GameObject("ArenaController").AddComponent<ArenaController>();
            SetRef(controller, "fixedCamera", cam.GetComponent<FixedTopDownCamera>());
            SetRef(controller, "player", playerBody);
            SetRef(controller, "playerDefinition", playerDefinition);
            SetRef(controller, "hud", hud);
            SaveScene(scene, ArenaScene);

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(BootstrapScene, true),
                new EditorBuildSettingsScene(MenuScene, true),
                new EditorBuildSettingsScene(ArenaScene, true),
            };

            // Saved scene references have failed to persist before (Chat 2, cause unknown): read every scene back from disk.
            VerifySavedReferences<Bootstrapper>(BootstrapScene, "config");
            VerifySavedReferences<ArenaController>(ArenaScene, "fixedCamera", "player", "playerDefinition", "hud");
            VerifySavedReferences<PlayerVisualAdapter>(ArenaScene, "visual");
            VerifyArenaBody();
        }

        private static string MaterialPath(string name) => $"{MaterialsFolder}/{name}.mat";

        private static Material LoadOrCreateMaterial(string name, Color color)
        {
            EnsureFolder(MaterialsFolder);
            string path = MaterialPath(name);
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                var shader = Shader.Find("Universal Render Pipeline/Lit")
                    ?? throw new InvalidOperationException("Shader 'Universal Render Pipeline/Lit' not found. Is URP installed?");
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Smoothness", 0.15f);
            EditorUtility.SetDirty(material);
            return material;
        }

        private static int RequireLayer(string layerName)
        {
            int layer = LayerMask.NameToLayer(layerName);
            if (layer < 0) throw new InvalidOperationException($"Layer '{layerName}' does not exist. Layer setup did not apply.");
            return layer;
        }

        private static Camera CreateCamera(string name, Color background, bool fixedTopDown, GameConfig config)
        {
            var go = new GameObject(name) { tag = "MainCamera" };
            go.transform.position = new Vector3(0f, 0f, -10f);
            var cam = go.AddComponent<Camera>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = background;
            go.AddComponent<AudioListener>();
            if (fixedTopDown)
            {
                go.AddComponent<FixedTopDownCamera>();
                FixedTopDownCamera.ApplyPose(go.transform);
                cam.nearClipPlane = FixedTopDownCamera.NearClip;
                cam.farClipPlane = FixedTopDownCamera.FarClip;
                cam.orthographicSize = config.OrthographicSizeOverride > 0f ? config.OrthographicSizeOverride : config.ReferenceWorldHeight * 0.5f;
            }
            return cam;
        }

        /// <summary>A cube footprint on the XZ plane. <paramref name="centerY"/> is the world Y of the cube centre.</summary>
        private static void MakeBox(string name, Transform parent, Vector2 centerPlanar, Vector2 sizePlanar, float centerY, float height,
            Material material, int layer, bool collider)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.position = GroundPlane.ToWorld(centerPlanar, centerY);
            go.transform.localScale = new Vector3(sizePlanar.x, height, sizePlanar.y);
            go.layer = layer;
            go.GetComponent<MeshRenderer>().sharedMaterial = material;
            if (!collider) Object.DestroyImmediate(go.GetComponent<Collider>());
        }

        // ---------- Verification of what was saved ----------

        private static void VerifySavedReferences<T>(string scenePath, params string[] fields) where T : Component
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); // drop the in-memory copy
            EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);               // read it back from disk
            var component = Object.FindFirstObjectByType<T>()
                ?? throw new InvalidOperationException($"{scenePath}: component {typeof(T).Name} was not found after reloading the scene.");
            var so = new SerializedObject(component);
            foreach (string field in fields)
            {
                var property = so.FindProperty(field)
                    ?? throw new InvalidOperationException($"{scenePath}: {typeof(T).Name}.{field} is not a serialized field.");
                if (property.objectReferenceValue == null)
                    throw new InvalidOperationException($"{scenePath}: {typeof(T).Name}.{field} was saved EMPTY (reference did not persist). Re-run setup; if it repeats, report this message.");
            }
        }

        private static void VerifyArenaBody()
        {
            EditorSceneManager.OpenScene(ArenaScene, OpenSceneMode.Single);
            var player = Object.FindFirstObjectByType<PlayerBody3D>()
                ?? throw new InvalidOperationException("Arena: PlayerBody3D not found after reload.");
            var rb = player.GetComponent<Rigidbody>();
            if (rb.useGravity || rb.isKinematic || (rb.constraints & RigidbodyConstraints.FreezePositionY) == 0 ||
                (rb.constraints & RigidbodyConstraints.FreezeRotation) != RigidbodyConstraints.FreezeRotation)
                throw new InvalidOperationException("Arena: the Player Rigidbody is not gravity-free, non-kinematic and Y/rotation-frozen.");
            if (Mathf.Abs(player.transform.position.y) > 1e-4f) throw new InvalidOperationException("Arena: the Player pivot is not on Y = 0.");
            if (player.gameObject.layer != RequireLayer("Player")) throw new InvalidOperationException("Arena: the Player is not on the Player layer.");
            if (player.GetComponentInChildren<Collider2D>() != null) throw new InvalidOperationException("Arena: a 2D collider is present on the Player (2D and 3D physics must never be mixed).");
            if (Object.FindFirstObjectByType<Camera>().transform.rotation != FixedTopDownCamera.PoseRotation)
                throw new InvalidOperationException("Arena: the camera is not in the overhead pose.");
        }

        // ---------- Helpers ----------

        /// <summary>Imports the asset, resolves it through its GUID and returns the persisted instance; throws with the path if anything is missing.</summary>
        private static T Require<T>(string path) where T : Object
        {
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            string guid = AssetDatabase.AssetPathToGUID(path);
            if (string.IsNullOrEmpty(guid)) throw new InvalidOperationException("Asset not found at " + path);
            var asset = AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid));
            if (asset == null) throw new InvalidOperationException($"Asset at {path} (guid {guid}) did not load as {typeof(T).Name}.");
            return asset;
        }

        private static void SaveScene(UnityEngine.SceneManagement.Scene scene, string path)
        {
            EnsureFolder(Path.GetDirectoryName(path).Replace('\\', '/'));
            if (!EditorSceneManager.SaveScene(scene, path)) throw new InvalidOperationException("Failed to save scene " + path);
        }

        private static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) return asset;
            EnsureFolder(Path.GetDirectoryName(path).Replace('\\', '/'));
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static void EnsureFolder(string folder)
        {
            if (AssetDatabase.IsValidFolder(folder)) return;
            string parent = Path.GetDirectoryName(folder).Replace('\\', '/');
            if (!string.IsNullOrEmpty(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(folder));
        }

        private static void SetRef(Object target, string property, Object value)
        {
            if (value == null) throw new InvalidOperationException($"Cannot assign '{property}' on {target.GetType().Name}: the value to assign is null.");

            // Assign the backing field directly. SerializedObject can accept an external asset
            // reference here without persisting it when the component was just added to a new scene.
            var field = target.GetType().GetField(property, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (field == null)
                throw new InvalidOperationException($"Field '{property}' not found on {target.GetType().Name}.");
            field.SetValue(target, value);

            var so = new SerializedObject(target);
            so.Update();
            var prop = so.FindProperty(property) ?? throw new InvalidOperationException($"Property '{property}' not serialized on {target.GetType().Name}.");
            if (prop.objectReferenceValue != value)
                throw new InvalidOperationException($"Reference '{property}' did not apply on {target.GetType().Name}.");
            EditorUtility.SetDirty(target);

            // SerializedObject changes to scene components do not always mark their scene dirty,
            // especially when the new value is an asset reference. Ensure SaveScene writes it.
            if (target is Component component && component.gameObject.scene.IsValid())
                EditorSceneManager.MarkSceneDirty(component.gameObject.scene);
        }

        private static void SetString(Object target, string property, string value)
        {
            var so = new SerializedObject(target);
            var prop = so.FindProperty(property) ?? throw new InvalidOperationException($"Property '{property}' not found on {target.GetType().Name}.");
            prop.stringValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(target);
        }
    }
}