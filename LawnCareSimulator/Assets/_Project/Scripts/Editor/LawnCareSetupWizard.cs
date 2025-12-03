using UnityEngine;
using UnityEditor;
using System.IO;

/// <summary>
/// Editor wizard to help set up the Lawn Care Simulator project.
/// Access via menu: Tools > Lawn Care Simulator > Setup Wizard
/// </summary>
public class LawnCareSetupWizard : EditorWindow
{
    private Vector2 scrollPos;
    private bool layersCreated = false;
    private bool tilePrefabCreated = false;
    private bool toolsCreated = false;

    [MenuItem("Tools/Lawn Care Simulator/Setup Wizard")]
    public static void ShowWindow()
    {
        var window = GetWindow<LawnCareSetupWizard>("Lawn Care Setup");
        window.minSize = new Vector2(400, 500);
    }

    private void OnGUI()
    {
        scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

        GUILayout.Label("Lawn Care Simulator Setup", EditorStyles.boldLabel);
        GUILayout.Label("Follow these steps to set up your project:", EditorStyles.wordWrappedLabel);

        EditorGUILayout.Space(10);

        // Step 1: Layers
        DrawSection("Step 1: Create Layers", () =>
        {
            EditorGUILayout.HelpBox(
                "Required layers:\n" +
                "• Player - For the player character\n" +
                "• Ground - For walkable surfaces\n" +
                "• LawnTile - For lawn tiles (optional, can use Ground)",
                MessageType.Info);

            if (GUILayout.Button("Create Layers Automatically", GUILayout.Height(30)))
            {
                CreateLayers();
            }

            layersCreated = LayerMask.NameToLayer("Player") != -1 &&
                           LayerMask.NameToLayer("Ground") != -1;

            EditorGUILayout.LabelField("Status:", layersCreated ? "✓ Layers exist" : "✗ Layers missing");
        });

        EditorGUILayout.Space(10);

        // Step 2: Folders
        DrawSection("Step 2: Verify Folders", () =>
        {
            if (GUILayout.Button("Create Required Folders", GUILayout.Height(25)))
            {
                CreateFolders();
            }
        });

        EditorGUILayout.Space(10);

        // Step 3: Lawn Tile Prefab
        DrawSection("Step 3: Create Lawn Tile Prefab", () =>
        {
            EditorGUILayout.HelpBox(
                "Creates a 1x0.1x1 cube with:\n" +
                "• LawnTileInteractive component\n" +
                "• Green grass material\n" +
                "• Ground layer assigned",
                MessageType.Info);

            if (GUILayout.Button("Create Lawn Tile Prefab", GUILayout.Height(30)))
            {
                CreateLawnTilePrefab();
            }

            tilePrefabCreated = AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/_Project/Prefabs/LawnTile.prefab") != null;

            EditorGUILayout.LabelField("Status:", tilePrefabCreated ? "✓ Prefab exists" : "✗ Not created yet");
        });

        EditorGUILayout.Space(10);

        // Step 4: Tool Assets
        DrawSection("Step 4: Create Tool Data Assets", () =>
        {
            EditorGUILayout.HelpBox(
                "Creates essential tools:\n" +
                "• Push Mower (75mm cutting height)\n" +
                "• Preemergent Spreader (crabgrass prevention)\n" +
                "• Soil Thermometer (timing tool)",
                MessageType.Info);

            if (GUILayout.Button("Create All Tool Assets", GUILayout.Height(30)))
            {
                CreateToolAssets();
            }

            toolsCreated = AssetDatabase.LoadAssetAtPath<ToolData>(
                "Assets/_Project/Resources/Data/Tools/PushMower.asset") != null;

            EditorGUILayout.LabelField("Status:", toolsCreated ? "✓ Tools exist" : "✗ Not created yet");
        });

        EditorGUILayout.Space(10);

        // Step 5: Scene Setup
        DrawSection("Step 5: Scene Setup", () =>
        {
            EditorGUILayout.HelpBox(
                "Creates the complete scene hierarchy:\n" +
                "• Player with FirstPersonController\n" +
                "• LawnGrid (10x10)\n" +
                "• Game Systems\n" +
                "• Ground plane",
                MessageType.Info);

            if (GUILayout.Button("Setup Current Scene", GUILayout.Height(30)))
            {
                SetupScene();
            }
        });

        EditorGUILayout.Space(20);

        // Quick Actions
        GUILayout.Label("Quick Actions", EditorStyles.boldLabel);

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Run ALL Setup Steps", GUILayout.Height(40)))
        {
            RunFullSetup();
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(10);

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Open Gameplay Scene"))
        {
            string scenePath = "Assets/_Project/Scenes/Gameplay.unity";
            if (File.Exists(Application.dataPath + "/../" + scenePath))
            {
                UnityEditor.SceneManagement.EditorSceneManager.OpenScene(scenePath);
            }
            else
            {
                EditorUtility.DisplayDialog("Scene Not Found",
                    "Gameplay.unity not found. Create a new scene first.", "OK");
            }
        }

        if (GUILayout.Button("Play"))
        {
            EditorApplication.isPlaying = true;
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.EndScrollView();
    }

    private void DrawSection(string title, System.Action content)
    {
        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        GUILayout.Label(title, EditorStyles.boldLabel);
        content?.Invoke();
        EditorGUILayout.EndVertical();
    }

    private void CreateLayers()
    {
        SerializedObject tagManager = new SerializedObject(
            AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty layers = tagManager.FindProperty("layers");

        string[] layersToAdd = { "Player", "Ground", "LawnTile" };

        foreach (string layerName in layersToAdd)
        {
            // Check if layer already exists
            bool exists = false;
            for (int i = 0; i < layers.arraySize; i++)
            {
                if (layers.GetArrayElementAtIndex(i).stringValue == layerName)
                {
                    exists = true;
                    break;
                }
            }

            if (!exists)
            {
                // Find first empty slot (user layers start at 8)
                for (int i = 8; i < layers.arraySize; i++)
                {
                    SerializedProperty layer = layers.GetArrayElementAtIndex(i);
                    if (string.IsNullOrEmpty(layer.stringValue))
                    {
                        layer.stringValue = layerName;
                        Debug.Log($"Created layer '{layerName}' at index {i}");
                        break;
                    }
                }
            }
        }

        tagManager.ApplyModifiedProperties();
        Debug.Log("Layers setup complete!");
    }

    private void CreateFolders()
    {
        string[] folders = {
            "Assets/_Project/Prefabs",
            "Assets/_Project/Materials",
            "Assets/_Project/Resources/Data/Tools"
        };

        foreach (string folder in folders)
        {
            if (!AssetDatabase.IsValidFolder(folder))
            {
                string[] parts = folder.Split('/');
                string currentPath = parts[0];

                for (int i = 1; i < parts.Length; i++)
                {
                    string newPath = currentPath + "/" + parts[i];
                    if (!AssetDatabase.IsValidFolder(newPath))
                    {
                        AssetDatabase.CreateFolder(currentPath, parts[i]);
                    }
                    currentPath = newPath;
                }
            }
        }

        AssetDatabase.Refresh();
        Debug.Log("Folders created!");
    }

    private void CreateLawnTilePrefab()
    {
        CreateFolders();

        // Create material first
        string matPath = "Assets/_Project/Materials/GrassMaterial.mat";
        Material grassMat = AssetDatabase.LoadAssetAtPath<Material>(matPath);

        if (grassMat == null)
        {
            grassMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            if (grassMat.shader == null)
            {
                grassMat = new Material(Shader.Find("Standard"));
            }
            grassMat.color = new Color(0.18f, 0.49f, 0.2f); // #2E7D32
            AssetDatabase.CreateAsset(grassMat, matPath);
        }

        // Create tile GameObject
        GameObject tile = GameObject.CreatePrimitive(PrimitiveType.Cube);
        tile.name = "LawnTile";
        tile.transform.localScale = new Vector3(1f, 0.1f, 1f);

        // Set layer
        int groundLayer = LayerMask.NameToLayer("Ground");
        if (groundLayer != -1)
        {
            tile.layer = groundLayer;
        }

        // Apply material
        tile.GetComponent<MeshRenderer>().sharedMaterial = grassMat;

        // Add LawnTileInteractive component
        tile.AddComponent<LawnTileInteractive>();

        // Save as prefab
        string prefabPath = "Assets/_Project/Prefabs/LawnTile.prefab";
        PrefabUtility.SaveAsPrefabAsset(tile, prefabPath);

        // Clean up scene object
        DestroyImmediate(tile);

        AssetDatabase.Refresh();
        Debug.Log("Lawn Tile prefab created at: " + prefabPath);
    }

    private void CreateToolAssets()
    {
        CreateFolders();

        string toolsPath = "Assets/_Project/Resources/Data/Tools/";

        // Push Mower
        CreateToolAsset(toolsPath + "PushMower.asset", tool =>
        {
            tool.toolName = "Push Mower";
            tool.description = "Standard push mower for cutting grass to 3 inches (75mm)";
            tool.toolType = ToolType.Mower;
            tool.cuttingHeightMM = 75;
            tool.useDuration = 1.5f;
            tool.cooldown = 0.3f;
            tool.range = 2f;
        });

        // Preemergent Spreader
        CreateToolAsset(toolsPath + "PreemergentSpreader.asset", tool =>
        {
            tool.toolName = "Preemergent Spreader";
            tool.description = "Apply before soil reaches 55°F to prevent crabgrass!";
            tool.toolType = ToolType.Spreader;
            tool.productType = ProductType.Preemergent_Crabgrass;
            tool.applicationRate = 1f;
            tool.useDuration = 2f;
            tool.cooldown = 0.5f;
            tool.range = 2f;
            tool.areaOfEffect = 0.5f;
        });

        // Soil Thermometer
        CreateToolAsset(toolsPath + "SoilThermometer.asset", tool =>
        {
            tool.toolName = "Soil Thermometer";
            tool.description = "Check soil temperature for optimal preemergent timing (50-55°F)";
            tool.toolType = ToolType.Thermometer;
            tool.useDuration = 1f;
            tool.cooldown = 0.2f;
            tool.range = 2f;
        });

        // Postemergent Sprayer
        CreateToolAsset(toolsPath + "PostemergentSprayer.asset", tool =>
        {
            tool.toolName = "Postemergent Sprayer";
            tool.description = "Kill existing crabgrass (most effective on young weeds)";
            tool.toolType = ToolType.Sprayer;
            tool.productType = ProductType.Postemergent_Grassy;
            tool.applicationRate = 1f;
            tool.useDuration = 1.5f;
            tool.cooldown = 0.5f;
            tool.range = 2f;
        });

        // Fertilizer Spreader
        CreateToolAsset(toolsPath + "FertilizerSpreader.asset", tool =>
        {
            tool.toolName = "Fertilizer Spreader";
            tool.description = "Apply balanced fertilizer for healthy grass growth";
            tool.toolType = ToolType.Spreader;
            tool.productType = ProductType.Balanced_Fertilizer;
            tool.applicationRate = 1f;
            tool.useDuration = 1.5f;
            tool.cooldown = 0.5f;
            tool.range = 2f;
            tool.areaOfEffect = 0.5f;
        });

        AssetDatabase.Refresh();
        Debug.Log("Tool assets created!");
    }

    private void CreateToolAsset(string path, System.Action<ToolData> configure)
    {
        ToolData tool = AssetDatabase.LoadAssetAtPath<ToolData>(path);

        if (tool == null)
        {
            tool = ScriptableObject.CreateInstance<ToolData>();
            configure(tool);
            AssetDatabase.CreateAsset(tool, path);
        }
    }

    private void SetupScene()
    {
        // Create ground plane
        GameObject ground = GameObject.Find("GroundPlane");
        if (ground == null)
        {
            ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "GroundPlane";
            ground.transform.position = new Vector3(5f, -0.05f, 5f);
            ground.transform.localScale = new Vector3(2f, 1f, 2f);

            int groundLayer = LayerMask.NameToLayer("Ground");
            if (groundLayer != -1) ground.layer = groundLayer;

            // Apply darker material for contrast
            Material darkGreen = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            if (darkGreen.shader == null) darkGreen = new Material(Shader.Find("Standard"));
            darkGreen.color = new Color(0.1f, 0.3f, 0.1f);
            ground.GetComponent<MeshRenderer>().sharedMaterial = darkGreen;
        }

        // Create LawnGrid
        GameObject lawnGrid = GameObject.Find("LawnGrid");
        if (lawnGrid == null)
        {
            lawnGrid = new GameObject("LawnGrid");
            lawnGrid.transform.position = Vector3.zero;

            LawnGridManager gridManager = lawnGrid.AddComponent<LawnGridManager>();

            // Try to assign tile prefab
            GameObject tilePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/_Project/Prefabs/LawnTile.prefab");
            if (tilePrefab != null)
            {
                SerializedObject so = new SerializedObject(gridManager);
                so.FindProperty("tilePrefab").objectReferenceValue = tilePrefab;
                so.ApplyModifiedProperties();
            }
        }

        // Create Player
        GameObject player = GameObject.Find("Player");
        if (player == null)
        {
            player = new GameObject("Player");
            player.transform.position = new Vector3(5f, 1f, -2f);

            int playerLayer = LayerMask.NameToLayer("Player");
            if (playerLayer != -1) player.layer = playerLayer;

            // Add CharacterController
            CharacterController cc = player.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.center = new Vector3(0, 0.9f, 0);
            cc.radius = 0.3f;

            // Add FirstPersonController
            player.AddComponent<FirstPersonController>();
            player.AddComponent<PlayerInteraction>();

            // Add ToolSystem and assign tools
            ToolSystem toolSystem = player.AddComponent<ToolSystem>();
            AssignToolsToPlayer(toolSystem);

            // Create camera holder
            GameObject cameraHolder = new GameObject("CameraHolder");
            cameraHolder.transform.SetParent(player.transform);
            cameraHolder.transform.localPosition = new Vector3(0, 1.6f, 0);

            // Create or move main camera
            Camera mainCam = Camera.main;
            if (mainCam == null)
            {
                GameObject camObj = new GameObject("MainCamera");
                camObj.tag = "MainCamera";
                mainCam = camObj.AddComponent<Camera>();
                camObj.AddComponent<AudioListener>();
            }
            mainCam.transform.SetParent(cameraHolder.transform);
            mainCam.transform.localPosition = Vector3.zero;
            mainCam.transform.localRotation = Quaternion.identity;

            // Create ground check
            GameObject groundCheck = new GameObject("GroundCheck");
            groundCheck.transform.SetParent(player.transform);
            groundCheck.transform.localPosition = Vector3.zero;

            // Configure FirstPersonController
            FirstPersonController fpc = player.GetComponent<FirstPersonController>();
            SerializedObject fpcSO = new SerializedObject(fpc);
            fpcSO.FindProperty("cameraTransform").objectReferenceValue = mainCam.transform;
            fpcSO.FindProperty("groundCheck").objectReferenceValue = groundCheck.transform;

            int groundMask = LayerMask.GetMask("Ground");
            fpcSO.FindProperty("groundMask").intValue = groundMask;
            fpcSO.ApplyModifiedProperties();
        }

        // Create directional light if none exists
        if (FindObjectOfType<Light>() == null)
        {
            GameObject lightObj = new GameObject("Directional Light");
            Light light = lightObj.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1f;
            lightObj.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        }

        Debug.Log("Scene setup complete! Press Play to test.");

        // Mark scene dirty so user can save
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());
    }

    private void AssignToolsToPlayer(ToolSystem toolSystem)
    {
        string[] toolPaths = {
            "Assets/_Project/Resources/Data/Tools/PushMower.asset",
            "Assets/_Project/Resources/Data/Tools/PreemergentSpreader.asset",
            "Assets/_Project/Resources/Data/Tools/SoilThermometer.asset",
            "Assets/_Project/Resources/Data/Tools/PostemergentSprayer.asset",
            "Assets/_Project/Resources/Data/Tools/FertilizerSpreader.asset"
        };

        SerializedObject so = new SerializedObject(toolSystem);
        SerializedProperty toolList = so.FindProperty("availableTools");
        toolList.ClearArray();

        foreach (string path in toolPaths)
        {
            ToolData tool = AssetDatabase.LoadAssetAtPath<ToolData>(path);
            if (tool != null)
            {
                toolList.InsertArrayElementAtIndex(toolList.arraySize);
                toolList.GetArrayElementAtIndex(toolList.arraySize - 1).objectReferenceValue = tool;
            }
        }

        so.ApplyModifiedProperties();
    }

    private void RunFullSetup()
    {
        EditorUtility.DisplayProgressBar("Lawn Care Setup", "Creating layers...", 0.1f);
        CreateLayers();

        EditorUtility.DisplayProgressBar("Lawn Care Setup", "Creating folders...", 0.2f);
        CreateFolders();

        EditorUtility.DisplayProgressBar("Lawn Care Setup", "Creating lawn tile prefab...", 0.4f);
        CreateLawnTilePrefab();

        EditorUtility.DisplayProgressBar("Lawn Care Setup", "Creating tool assets...", 0.6f);
        CreateToolAssets();

        EditorUtility.DisplayProgressBar("Lawn Care Setup", "Setting up scene...", 0.8f);
        SetupScene();

        EditorUtility.ClearProgressBar();

        EditorUtility.DisplayDialog("Setup Complete!",
            "Lawn Care Simulator setup is complete!\n\n" +
            "1. Save the scene (Ctrl+S)\n" +
            "2. Press Play to test\n\n" +
            "Controls:\n" +
            "• WASD - Move\n" +
            "• Mouse - Look\n" +
            "• Left Click - Use tool\n" +
            "• Scroll/1-5 - Switch tools\n" +
            "• Q - Quick soil temp check",
            "Let's Go!");
    }
}
