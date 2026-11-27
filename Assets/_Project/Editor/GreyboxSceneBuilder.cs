using System.Collections.Generic;
using Lukamari.AI;
using Lukamari.CameraSystem;
using Lukamari.Core;
using Lukamari.Gameplay;
using Lukamari.Input;
using Lukamari.Movement;
using Lukamari.Sound;
using Lukamari.Stealth;
using Lukamari.UI;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Lukamari.Editor
{
    /// <summary>
    /// One-click generator for a playable greybox scene ready to Build & Run on Android/iOS.
    /// Menu: Lukamari -> Build Playable Greybox Scene
    /// </summary>
    public static class GreyboxSceneBuilder
    {
        private const string SceneFolder = "Assets/_Project/Scenes";
        private const string ScenePath = SceneFolder + "/Greybox_PatanCourtyard.unity";

        [MenuItem("Lukamari/Build Playable Greybox Scene")]
        public static void BuildGreyboxScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            // 1. Ground & Courtyard Walls
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "CourtyardGround";
            ground.transform.localScale = new Vector3(3.6f, 1f, 3.6f); // 36m x 36m
            SetColor(ground, new Color(0.851f, 0.824f, 0.773f)); // Courtyard Stone #D9D2C5

            CreateWall("Wall_North", new Vector3(0f, 1.5f, 18f), new Vector3(36f, 3f, 1f));
            CreateWall("Wall_South", new Vector3(0f, 1.5f, -18f), new Vector3(36f, 3f, 1f));
            CreateWall("Wall_East", new Vector3(18f, 1.5f, 0f), new Vector3(1f, 3f, 36f));
            CreateWall("Wall_West", new Vector3(-18f, 1.5f, 0f), new Vector3(1f, 3f, 36f));

            // Occludable interior cover walls
            CreateWall("CourtyardHouse_West", new Vector3(-8f, 2f, -2f), new Vector3(4f, 4f, 6f), occludable: true);
            CreateWall("CourtyardHouse_East", new Vector3(8f, 2f, 2f), new Vector3(4f, 4f, 6f), occludable: true);

            // 2. Core Managers
            GameObject systemsGo = new GameObject("LukamariSystems");
            MatchFlowController matchFlow = systemsGo.AddComponent<MatchFlowController>();
            systemsGo.AddComponent<SoundRippleManager>();

            // 3. Dhap Home Base
            GameObject dhapGo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            dhapGo.name = "DhapBase_PeepalTree";
            dhapGo.transform.position = new Vector3(0f, 1.5f, -14f);
            dhapGo.transform.localScale = new Vector3(1.6f, 1.5f, 1.6f);
            SetColor(dhapGo, new Color(0.957f, 0.635f, 0.149f)); // Marigold Gold #F4A226
            DhapBase dhapBase = dhapGo.AddComponent<DhapBase>();
            SetSerializedField(dhapBase, "matchFlow", matchFlow);

            // 4. Hiding Spots
            List<HidingSpot> spots = new List<HidingSpot>
            {
                CreateHidingSpot("Gagri_West", HidingSpotType.GAGRI_POT, new Vector3(-10.5f, 0.6f, -4f), 0.92f),
                CreateHidingSpot("Doko_East", HidingSpotType.DOKO_BASKET, new Vector3(10.5f, 0.6f, -3.5f), 0.88f),
                CreateHidingSpot("Laundry_Center", HidingSpotType.LAUNDRY_LINE, new Vector3(-2f, 0.8f, 1.5f), 0.72f),
                CreateHidingSpot("Bush_NW", HidingSpotType.CHAUTARI_BUSH, new Vector3(-11.5f, 0.7f, 8.5f), 0.80f),
                CreateHidingSpot("Wood_NE", HidingSpotType.WOOD_STACK, new Vector3(11.5f, 0.7f, 8f), 0.85f),
                CreateHidingSpot("Gagri_MidEast", HidingSpotType.GAGRI_POT, new Vector3(5f, 0.6f, -6f), 0.90f)
            };

            // 5. Environmental Hazards
            CreateHazard("DryLeaves_West", SoundSourceType.DRY_LEAVES, new Vector3(-6f, 0.1f, -5f), 8.0f, 3.0f);
            CreateHazard("StrayDog_East", SoundSourceType.STRAY_DOG, new Vector3(6.5f, 0.4f, 3f), 11.0f, 12.0f);

            // 6. Local Player (Hider)
            GameObject playerGo = CreateCharacter("LocalPlayer_Hider", new Vector3(-10f, 1f, 6f), new Color(0.180f, 0.251f, 0.341f)); // Slate Blue
            LocalPlayerInput localInput = playerGo.AddComponent<LocalPlayerInput>();
            CharacterMotor playerMotor = playerGo.AddComponent<CharacterMotor>();
            SetSerializedField(playerMotor, "role", GameRole.Hider);
            SetSerializedField(playerMotor, "initialInputProviderBehaviour", localInput);
            playerGo.AddComponent<HiderStealthController>();
            HiderMatchParticipant playerParticipant = playerGo.AddComponent<HiderMatchParticipant>();
            playerGo.AddComponent<CharacterSprintNoiseBridge>();
            playerGo.AddComponent<PebbleThrower>();

            // 7. AI Seeker
            GameObject seekerGo = CreateCharacter("Seeker_AI", new Vector3(0f, 1f, -12f), new Color(0.784f, 0.353f, 0.196f)); // Terracotta
            AIControllerInput seekerInput = seekerGo.AddComponent<AIControllerInput>();
            CharacterMotor seekerMotor = seekerGo.AddComponent<CharacterMotor>();
            SetSerializedField(seekerMotor, "role", GameRole.Seeker);
            SetSerializedField(seekerMotor, "initialInputProviderBehaviour", seekerInput);
            SeekerVisionCone visionCone = seekerGo.AddComponent<SeekerVisionCone>();
            SetSerializedField(visionCone, "seekerMotor", seekerMotor);
            SeekerTagController tagController = seekerGo.AddComponent<SeekerTagController>();
            SetSerializedField(tagController, "matchFlow", matchFlow);
            SeekerAIController seekerAI = seekerGo.AddComponent<SeekerAIController>();
            SetSerializedField(seekerAI, "matchFlow", matchFlow);
            SetSerializedField(seekerAI, "visionCone", visionCone);
            seekerAI.SetPatrolSpots(spots);

            // Vision Cone visual child
            GameObject coneVisual = new GameObject("VisionConeVisual");
            coneVisual.transform.SetParent(seekerGo.transform, false);
            coneVisual.AddComponent<VisionConeMeshRenderer>();

            // Wire MatchFlowController
            SetSerializedField(matchFlow, "dhapBase", dhapBase);
            SetSerializedField(matchFlow, "seekerMotor", seekerMotor);
            matchFlow.RegisterHider(playerParticipant);

            // 8. Isometric Camera
            Camera mainCam = Camera.main;
            if (mainCam != null)
            {
                IsometricCameraController isoCam = mainCam.gameObject.AddComponent<IsometricCameraController>();
                isoCam.SetTarget(playerGo.transform, snapImmediately: true);
                BuildingOcclusionFader fader = mainCam.gameObject.AddComponent<BuildingOcclusionFader>();
                fader.SetTarget(playerGo.transform);
            }

            // 9. Mobile HUD Canvas (Virtual Joystick + Sprint/Hide Buttons + Timer/Stamina)
            BuildMobileHud(matchFlow, playerMotor, seekerGo.transform, localInput);

            // 10. Save Scene & Register in Build Settings
            if (!AssetDatabase.IsValidFolder(SceneFolder))
            {
                AssetDatabase.CreateFolder("Assets/_Project", "Scenes");
            }

            EditorSceneManager.SaveScene(scene, ScenePath);
            AddSceneToBuildSettings(ScenePath);
            Debug.Log($"[GreyboxSceneBuilder] Created playable greybox scene at {ScenePath}. Press Play or Build & Run!");
        }

        private static GameObject CreateCharacter(string name, Vector3 position, Color color)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            go.name = name;
            go.transform.position = position;
            Object.DestroyImmediate(go.GetComponent<CapsuleCollider>());
            go.AddComponent<CharacterController>();
            SetColor(go, color);
            return go;
        }

        private static void CreateWall(string name, Vector3 pos, Vector3 scale, bool occludable = false)
        {
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = name;
            wall.transform.position = pos;
            wall.transform.localScale = scale;
            SetColor(wall, new Color(0.784f, 0.353f, 0.196f)); // Terracotta Brick #C85A32
            if (occludable)
            {
                wall.AddComponent<OccludableArchitecture>();
            }
        }

        private static HidingSpot CreateHidingSpot(string name, HidingSpotType type, Vector3 pos, float concealment)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            go.transform.position = pos;
            go.transform.localScale = new Vector3(1.2f, 0.6f, 1.2f);
            SetColor(go, new Color(0.45f, 0.35f, 0.25f));
            HidingSpot spot = go.AddComponent<HidingSpot>();
            spot.Configure(name.ToLowerInvariant(), type, 1, concealment, true);
            return spot;
        }

        private static void CreateHazard(string name, SoundSourceType type, Vector3 pos, float radius, float cooldown)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.position = pos;
            go.transform.localScale = new Vector3(2f, 0.2f, 2f);
            Collider col = go.GetComponent<Collider>();
            col.isTrigger = true;
            SetColor(go, new Color(0.957f, 0.635f, 0.149f));
            EnvironmentalNoiseHazard hazard = go.AddComponent<EnvironmentalNoiseHazard>();
            hazard.Configure(name.ToLowerInvariant(), type, radius, cooldown);
        }

        private static void BuildMobileHud(
            MatchFlowController matchFlow,
            CharacterMotor playerMotor,
            Transform seekerTransform,
            LocalPlayerInput localInput)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();

            GameObject canvasGo = new GameObject("MobileHUD_Canvas");
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            canvasGo.AddComponent<GraphicRaycaster>();

            // Virtual Joystick (Bottom-Left)
            GameObject joyBg = CreateUiPanel("VirtualJoystick", canvasGo.transform, new Vector2(0f, 0f), new Vector2(180f, 180f), new Vector2(220f, 220f), new Color(1f, 1f, 1f, 0.25f));
            GameObject joyHandle = CreateUiPanel("Handle", joyBg.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(90f, 90f), new Color(1f, 1f, 1f, 0.75f));
            VirtualJoystick joystick = joyBg.AddComponent<VirtualJoystick>();
            SetSerializedField(joystick, "background", joyBg.GetComponent<RectTransform>());
            SetSerializedField(joystick, "handle", joyHandle.GetComponent<RectTransform>());
            SetSerializedField(localInput, "virtualJoystick", joystick);

            // Hide / Interact Button (Bottom-Right)
            GameObject interactBtnGo = CreateUiPanel("InteractButton", canvasGo.transform, new Vector2(1f, 0f), new Vector2(-180f, 160f), new Vector2(180f, 180f), new Color(0.957f, 0.635f, 0.149f, 0.9f));
            Button interactBtn = interactBtnGo.AddComponent<Button>();
            UnityEventTools.AddPersistentListener(interactBtn.onClick, localInput.TriggerInteract);

            // HUD Controller
            MatchHudController hud = canvasGo.AddComponent<MatchHudController>();
            SetSerializedField(hud, "matchFlow", matchFlow);
            SetSerializedField(hud, "localPlayerMotor", playerMotor);
            SetSerializedField(hud, "seekerTransform", seekerTransform);
        }

        private static GameObject CreateUiPanel(string name, Transform parent, Vector2 anchor, Vector2 anchoredPos, Vector2 size, Color color)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
            Image img = go.AddComponent<Image>();
            img.color = color;
            return go;
        }

        private static void SetColor(GameObject go, Color color)
        {
            Renderer r = go.GetComponent<Renderer>();
            if (r != null && r.sharedMaterial != null)
            {
                Material mat = new Material(r.sharedMaterial) { color = color };
                r.sharedMaterial = mat;
            }
        }

        private static void SetSerializedField(Object target, string fieldName, object value)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty prop = so.FindProperty(fieldName);
            if (prop == null)
            {
                return;
            }

            if (value is Object objVal)
            {
                prop.objectReferenceValue = objVal;
            }
            else if (value is System.Enum enumVal)
            {
                prop.enumValueIndex = System.Convert.ToInt32(enumVal);
            }

            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void AddSceneToBuildSettings(string path)
        {
            EditorBuildSettingsScene[] existing = EditorBuildSettings.scenes;
            for (int i = 0; i < existing.Length; i++)
            {
                if (existing[i].path == path)
                {
                    return;
                }
            }

            List<EditorBuildSettingsScene> updated = new List<EditorBuildSettingsScene>(existing)
            {
                new EditorBuildSettingsScene(path, true)
            };
            EditorBuildSettings.scenes = updated.ToArray();
        }
    }
}
