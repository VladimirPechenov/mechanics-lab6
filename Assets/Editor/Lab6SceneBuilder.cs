using System.IO;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class Lab6SceneBuilder
{
    private const string ScriptsFolder = "Assets/_Scripts";
    private const string MaterialsFolder = "Assets/_Materials";
    private const string PrefabsFolder = "Assets/_Prefabs";
    private const string ScenesFolder = "Assets/_Scenes";
    private const string ScenePath = ScenesFolder + "/PuzzleScene.unity";
    private const string ScreenshotPath = "Reports/screenshots/puzzle_scene.png";

    public static void RebuildPuzzleScene()
    {
        EnsureFolder("Assets", "_Scripts");
        EnsureFolder("Assets", "_Materials");
        EnsureFolder("Assets", "_Prefabs");
        EnsureFolder("Assets", "_Scenes");
        EnsureTag("Key");
        EnsureTag("Gem");

        Material floorMat = CreateMaterial("M_Floor", new Color(0.42f, 0.45f, 0.42f));
        Material wallMat = CreateMaterial("M_Wall", new Color(0.68f, 0.70f, 0.66f));
        Material keyMat = CreateMaterial("M_Key", new Color(1f, 0.76f, 0.22f));
        Material gemMat = CreateMaterial("M_Gem", new Color(0.1f, 0.68f, 0.86f));
        Material doorMat = CreateMaterial("M_Door", new Color(0.36f, 0.21f, 0.12f));
        Material exitDoorMat = CreateMaterial("M_ExitDoor", new Color(0.2f, 0.42f, 0.35f));
        Material keySlotMat = CreateMaterial("M_KeySlot", new Color(1f, 0.84f, 0.38f));
        Material gemSlotMat = CreateMaterial("M_GemSlot", new Color(0.18f, 0.78f, 0.9f));
        Material lockedSlotMat = CreateMaterial("M_SlotLocked", new Color(0.25f, 0.25f, 0.25f));
        Material occupiedSlotMat = CreateMaterial("M_SlotOccupied", new Color(0.22f, 0.75f, 0.28f));
        Material highlightMat = CreateMaterial("M_Highlight", new Color(1f, 1f, 0.42f));

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "PuzzleScene";

        CreateRoom(floorMat, wallMat);
        Camera camera = CreateCamera();
        CreateLighting();

        Door keyDoor = CreateDoor("Door_KeyGate", new Vector3(0f, 1.3f, 3.65f), doorMat, new Vector3(0f, 3.2f, 0f));
        Door exitDoor = CreateDoor("Door_ExitGate", new Vector3(0f, 1.3f, 8.3f), exitDoorMat, new Vector3(0f, 3.2f, 0f));

        DraggableObject key = CreateItem("Key", PrimitiveType.Cube, "Key", new Vector3(-2.7f, 0.45f, -1.7f), new Vector3(0.75f, 0.35f, 0.35f), keyMat, highlightMat);
        DraggableObject gem = CreateItem("Gem", PrimitiveType.Sphere, "Gem", new Vector3(-2.5f, 0.45f, 5.9f), new Vector3(0.62f, 0.62f, 0.62f), gemMat, highlightMat);

        Slot keySlot = CreateSlot("Slot_Key", "Key", new Vector3(2.4f, 0.06f, 1.5f), keySlotMat, lockedSlotMat, occupiedSlotMat, true);
        Slot gemSlot = CreateSlot("Slot_Gem", "Gem", new Vector3(2.4f, 0.06f, 6.6f), gemSlotMat, lockedSlotMat, occupiedSlotMat, false);

        Text hintText = CreateHintCanvas();
        PuzzleManager puzzleManager = CreatePuzzleManager(gemSlot, gem.gameObject, hintText);

        UnityEventTools.AddPersistentListener(keySlot.onItemPlaced, keyDoor.Open);
        UnityEventTools.AddPersistentListener(keySlot.onItemPlaced, puzzleManager.OnKeyPlaced);
        UnityEventTools.AddPersistentListener(gemSlot.onItemPlaced, exitDoor.Open);
        UnityEventTools.AddPersistentListener(gemSlot.onItemPlaced, puzzleManager.OnGemPlaced);

        SavePrefab(key.gameObject, "PF_Key");
        SavePrefab(gem.gameObject, "PF_Gem");
        SavePrefab(keySlot.gameObject, "PF_KeySlot");
        SavePrefab(gemSlot.gameObject, "PF_GemSlot");
        SavePrefab(keyDoor.gameObject, "PF_KeyDoor");
        SavePrefab(exitDoor.gameObject, "PF_ExitDoor");

        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        CaptureScreenshot(camera);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"Lab 6 puzzle scene rebuilt: {ScenePath}");
    }

    private static void CreateRoom(Material floorMat, Material wallMat)
    {
        CreatePrimitive("Floor", PrimitiveType.Cube, new Vector3(0f, -0.05f, 2.6f), new Vector3(10f, 0.1f, 14f), floorMat);
        CreatePrimitive("Wall_Back", PrimitiveType.Cube, new Vector3(0f, 1.5f, -4.4f), new Vector3(10f, 3f, 0.25f), wallMat);
        CreatePrimitive("Wall_Left", PrimitiveType.Cube, new Vector3(-5f, 1.5f, 2.6f), new Vector3(0.25f, 3f, 14f), wallMat);
        CreatePrimitive("Wall_Right", PrimitiveType.Cube, new Vector3(5f, 1.5f, 2.6f), new Vector3(0.25f, 3f, 14f), wallMat);
        CreatePrimitive("Wall_Exit_Left", PrimitiveType.Cube, new Vector3(-3.2f, 1.5f, 8.45f), new Vector3(3.6f, 3f, 0.25f), wallMat);
        CreatePrimitive("Wall_Exit_Right", PrimitiveType.Cube, new Vector3(3.2f, 1.5f, 8.45f), new Vector3(3.6f, 3f, 0.25f), wallMat);
        CreatePrimitive("Wall_KeyGate_Left", PrimitiveType.Cube, new Vector3(-3.1f, 1.5f, 3.8f), new Vector3(3.8f, 3f, 0.25f), wallMat);
        CreatePrimitive("Wall_KeyGate_Right", PrimitiveType.Cube, new Vector3(3.1f, 1.5f, 3.8f), new Vector3(3.8f, 3f, 0.25f), wallMat);
    }

    private static Camera CreateCamera()
    {
        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.SetPositionAndRotation(new Vector3(0f, 12f, 2.1f), Quaternion.Euler(90f, 0f, 0f));
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.Skybox;
        camera.orthographic = true;
        camera.orthographicSize = 7.25f;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 80f;
        return camera;
    }

    private static void CreateLighting()
    {
        GameObject lightObject = new GameObject("Directional Light");
        lightObject.transform.rotation = Quaternion.Euler(50f, -35f, 0f);
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.2f;
    }

    private static DraggableObject CreateItem(string name, PrimitiveType primitiveType, string tag, Vector3 position, Vector3 scale, Material material, Material highlightMaterial)
    {
        GameObject itemObject = CreatePrimitive(name, primitiveType, position, scale, material);
        itemObject.tag = tag;
        Rigidbody rigidbody = itemObject.AddComponent<Rigidbody>();
        rigidbody.isKinematic = true;
        DraggableObject draggable = itemObject.AddComponent<DraggableObject>();
        SetSerializedObject(draggable, "highlightMaterial", highlightMaterial);
        return draggable;
    }

    private static Slot CreateSlot(string name, string requiredTag, Vector3 position, Material availableMaterial, Material unavailableMaterial, Material occupiedMaterial, bool available)
    {
        GameObject slotObject = CreatePrimitive(name, PrimitiveType.Cube, position, new Vector3(1.45f, 0.12f, 1.45f), available ? availableMaterial : unavailableMaterial);
        Slot slot = slotObject.AddComponent<Slot>();

        GameObject snapPoint = new GameObject("SnapPoint");
        snapPoint.transform.SetParent(slotObject.transform);
        snapPoint.transform.localPosition = new Vector3(0f, 0.45f, 0f);
        snapPoint.transform.localRotation = Quaternion.identity;

        SetSerializedString(slot, "requiredTag", requiredTag);
        SetSerializedObject(slot, "snapPoint", snapPoint.transform);
        SetSerializedObject(slot, "availableMaterial", availableMaterial);
        SetSerializedObject(slot, "unavailableMaterial", unavailableMaterial);
        SetSerializedObject(slot, "occupiedMaterial", occupiedMaterial);
        SetSerializedBool(slot, "isAvailable", available);
        return slot;
    }

    private static Door CreateDoor(string name, Vector3 position, Material material, Vector3 openOffset)
    {
        GameObject doorObject = CreatePrimitive(name, PrimitiveType.Cube, position, new Vector3(1.65f, 2.6f, 0.28f), material);
        Door door = doorObject.AddComponent<Door>();
        SetSerializedVector3(door, "openOffset", openOffset);
        SetSerializedFloat(door, "speed", 3.2f);
        return door;
    }

    private static Text CreateHintCanvas()
    {
        GameObject canvasObject = new GameObject("HintCanvas");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        canvasObject.AddComponent<GraphicRaycaster>();

        GameObject panelObject = new GameObject("HintPanel");
        panelObject.transform.SetParent(canvasObject.transform, false);
        Image panel = panelObject.AddComponent<Image>();
        panel.color = new Color(0.05f, 0.06f, 0.07f, 0.78f);
        RectTransform panelRect = panelObject.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 1f);
        panelRect.anchorMax = new Vector2(0.5f, 1f);
        panelRect.pivot = new Vector2(0.5f, 1f);
        panelRect.anchoredPosition = new Vector2(0f, -24f);
        panelRect.sizeDelta = new Vector2(900f, 58f);

        GameObject textObject = new GameObject("HintText");
        textObject.transform.SetParent(panelObject.transform, false);
        Text text = textObject.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 22;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.text = "Перетащите ключ в первый слот, чтобы открыть дверь.";
        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(18f, 6f);
        textRect.offsetMax = new Vector2(-18f, -6f);
        return text;
    }

    private static PuzzleManager CreatePuzzleManager(Slot gemSlot, GameObject gemObject, Text hintText)
    {
        GameObject managerObject = new GameObject("PuzzleManager");
        PuzzleManager manager = managerObject.AddComponent<PuzzleManager>();
        SetSerializedObject(manager, "gemSlot", gemSlot);
        SetSerializedObject(manager, "gemObject", gemObject);
        SetSerializedObject(manager, "hintText", hintText);
        return manager;
    }

    private static GameObject CreatePrimitive(string name, PrimitiveType primitiveType, Vector3 position, Vector3 scale, Material material)
    {
        GameObject gameObject = GameObject.CreatePrimitive(primitiveType);
        gameObject.name = name;
        gameObject.transform.position = position;
        gameObject.transform.localScale = scale;

        Renderer renderer = gameObject.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.sharedMaterial = material;
        }

        return gameObject;
    }

    private static Material CreateMaterial(string name, Color color)
    {
        string path = $"{MaterialsFolder}/{name}.mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
            {
                shader = Shader.Find("Standard");
            }

            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
        }

        material.color = color;
        EditorUtility.SetDirty(material);
        return material;
    }

    private static void SavePrefab(GameObject source, string prefabName)
    {
        string prefabPath = $"{PrefabsFolder}/{prefabName}.prefab";
        PrefabUtility.SaveAsPrefabAsset(source, prefabPath);
    }

    private static void CaptureScreenshot(Camera camera)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(ScreenshotPath));
        RenderTexture renderTexture = new RenderTexture(1280, 720, 24);
        Texture2D texture = new Texture2D(1280, 720, TextureFormat.RGB24, false);

        RenderTexture previousActive = RenderTexture.active;
        RenderTexture previousTarget = camera.targetTexture;
        camera.targetTexture = renderTexture;
        RenderTexture.active = renderTexture;
        camera.Render();
        texture.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
        texture.Apply();
        File.WriteAllBytes(ScreenshotPath, texture.EncodeToPNG());

        camera.targetTexture = previousTarget;
        RenderTexture.active = previousActive;
        Object.DestroyImmediate(texture);
        Object.DestroyImmediate(renderTexture);
    }

    private static void EnsureFolder(string parent, string child)
    {
        if (!AssetDatabase.IsValidFolder($"{parent}/{child}"))
        {
            AssetDatabase.CreateFolder(parent, child);
        }
    }

    private static void EnsureTag(string tag)
    {
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
        SerializedObject tagManager = new SerializedObject(assets[0]);
        SerializedProperty tags = tagManager.FindProperty("tags");

        for (int i = 0; i < tags.arraySize; i++)
        {
            if (tags.GetArrayElementAtIndex(i).stringValue == tag)
            {
                return;
            }
        }

        tags.InsertArrayElementAtIndex(tags.arraySize);
        tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
        tagManager.ApplyModifiedProperties();
    }

    private static void SetSerializedObject(Object target, string propertyName, Object value)
    {
        SerializedObject serializedObject = new SerializedObject(target);
        serializedObject.FindProperty(propertyName).objectReferenceValue = value;
        serializedObject.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetSerializedString(Object target, string propertyName, string value)
    {
        SerializedObject serializedObject = new SerializedObject(target);
        serializedObject.FindProperty(propertyName).stringValue = value;
        serializedObject.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetSerializedBool(Object target, string propertyName, bool value)
    {
        SerializedObject serializedObject = new SerializedObject(target);
        serializedObject.FindProperty(propertyName).boolValue = value;
        serializedObject.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetSerializedFloat(Object target, string propertyName, float value)
    {
        SerializedObject serializedObject = new SerializedObject(target);
        serializedObject.FindProperty(propertyName).floatValue = value;
        serializedObject.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetSerializedVector3(Object target, string propertyName, Vector3 value)
    {
        SerializedObject serializedObject = new SerializedObject(target);
        serializedObject.FindProperty(propertyName).vector3Value = value;
        serializedObject.ApplyModifiedPropertiesWithoutUndo();
    }
}
