using UnityEngine;

/// <summary>
/// Helper component to set up the first-person player prefab.
/// Attach this to your Player root GameObject and click "Setup Player" in the inspector.
/// This creates all necessary child objects and components.
/// </summary>
[ExecuteInEditMode]
public class PlayerSetup : MonoBehaviour
{
    [Header("Setup Options")]
    [SerializeField] private float playerHeight = 1.8f;
    [SerializeField] private float cameraHeight = 1.6f;
    [SerializeField] private float playerRadius = 0.3f;
    
    [Header("Layer Configuration")]
    [SerializeField] private string playerLayer = "Player";
    [SerializeField] private string groundLayer = "Ground";
    
    [Header("Created References (Read Only)")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Transform cameraHolder;
    [SerializeField] private Transform toolHolder;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private AudioSource audioSource;
    
    /// <summary>
    /// Creates the complete first-person player hierarchy.
    /// Call from Inspector context menu or button.
    /// </summary>
    [ContextMenu("Setup Player")]
    public void SetupPlayer()
    {
        Debug.Log("Setting up First-Person Player...");
        
        // 1. Configure root object
        gameObject.name = "Player";
        gameObject.tag = "Player";
        
        // Try to set layer (may need to be created first)
        int layer = LayerMask.NameToLayer(playerLayer);
        if (layer >= 0)
        {
            gameObject.layer = layer;
        }
        else
        {
            Debug.LogWarning($"Layer '{playerLayer}' not found. Create it in Tags and Layers.");
        }
        
        // 2. Add CharacterController
        CharacterController cc = GetComponent<CharacterController>();
        if (cc == null)
        {
            cc = gameObject.AddComponent<CharacterController>();
        }
        cc.height = playerHeight;
        cc.radius = playerRadius;
        cc.center = new Vector3(0, playerHeight / 2f, 0);
        cc.skinWidth = 0.08f;
        cc.slopeLimit = 45f;
        cc.stepOffset = 0.3f;
        
        // 3. Create Camera Holder
        cameraHolder = CreateOrFindChild("CameraHolder");
        cameraHolder.localPosition = new Vector3(0, cameraHeight, 0);
        cameraHolder.localRotation = Quaternion.identity;
        
        // 4. Create Camera
        Transform cameraTransform = CreateOrFindChild("MainCamera", cameraHolder);
        cameraTransform.localPosition = Vector3.zero;
        cameraTransform.localRotation = Quaternion.identity;
        
        playerCamera = cameraTransform.GetComponent<Camera>();
        if (playerCamera == null)
        {
            playerCamera = cameraTransform.gameObject.AddComponent<Camera>();
        }
        playerCamera.tag = "MainCamera";
        playerCamera.nearClipPlane = 0.1f;
        playerCamera.farClipPlane = 500f;
        playerCamera.fieldOfView = 60f;
        
        // Add Audio Listener
        if (cameraTransform.GetComponent<AudioListener>() == null)
        {
            cameraTransform.gameObject.AddComponent<AudioListener>();
        }
        
        // 5. Create Tool Holder (for held tool models)
        toolHolder = CreateOrFindChild("ToolHolder", cameraHolder);
        toolHolder.localPosition = new Vector3(0.3f, -0.2f, 0.5f);
        toolHolder.localRotation = Quaternion.Euler(0, 0, 0);
        
        // 6. Create Ground Check
        groundCheck = CreateOrFindChild("GroundCheck");
        groundCheck.localPosition = new Vector3(0, 0.1f, 0);
        
        // 7. Add Audio Source
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f; // 2D sound for player actions
        
        // 8. Add Player Scripts
        AddOrGetComponent<FirstPersonController>();
        AddOrGetComponent<PlayerInteraction>();
        
        ToolSystem toolSys = AddOrGetComponent<ToolSystem>();
        
        // 9. Wire up references in FirstPersonController
        FirstPersonController fpc = GetComponent<FirstPersonController>();
        if (fpc != null)
        {
            // Use reflection or SerializedObject to set private serialized fields
            // For now, you'll need to manually assign in inspector
            Debug.Log("FirstPersonController added. Please assign references in Inspector:\n" +
                      "- Camera Transform: CameraHolder/MainCamera\n" +
                      "- Ground Check: GroundCheck\n" +
                      "- Ground Mask: Create and assign 'Ground' layer");
        }
        
        Debug.Log("Player setup complete! Please verify references in Inspector.");
        Debug.Log("Required layers: 'Player', 'Ground'");
        Debug.Log("Don't forget to assign tool prefabs in ToolSystem component.");
    }
    
    /// <summary>
    /// Creates a child object or returns existing one.
    /// </summary>
    private Transform CreateOrFindChild(string name, Transform parent = null)
    {
        if (parent == null) parent = transform;
        
        Transform child = parent.Find(name);
        if (child == null)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent);
            child = obj.transform;
        }
        
        return child;
    }
    
    /// <summary>
    /// Adds component if not present, returns existing otherwise.
    /// </summary>
    private T AddOrGetComponent<T>() where T : Component
    {
        T component = GetComponent<T>();
        if (component == null)
        {
            component = gameObject.AddComponent<T>();
        }
        return component;
    }
    
    /// <summary>
    /// Creates the target indicator prefab.
    /// </summary>
    [ContextMenu("Create Target Indicator")]
    public void CreateTargetIndicator()
    {
        GameObject indicator = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        indicator.name = "TargetIndicator";
        indicator.transform.localScale = new Vector3(1f, 0.01f, 1f);
        
        // Remove collider (visual only)
        Collider col = indicator.GetComponent<Collider>();
        if (col != null) DestroyImmediate(col);
        
        // Semi-transparent material
        Renderer rend = indicator.GetComponent<Renderer>();
        if (rend != null)
        {
            Material mat = new Material(Shader.Find("Standard"));
            mat.SetFloat("_Mode", 3); // Transparent
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = 3000;
            mat.color = new Color(0f, 1f, 0f, 0.3f);
            rend.material = mat;
        }
        
        Debug.Log("Target Indicator created. Save as prefab in your Prefabs folder.");
    }
    
    /// <summary>
    /// Creates a basic lawn tile prefab.
    /// </summary>
    [ContextMenu("Create Basic Lawn Tile")]
    public void CreateLawnTilePrefab()
    {
        // Create tile root
        GameObject tile = new GameObject("LawnTile");
        
        // Add collider for interaction
        BoxCollider col = tile.AddComponent<BoxCollider>();
        col.size = new Vector3(1f, 0.1f, 1f);
        col.center = new Vector3(0, -0.05f, 0);
        
        // Create visual mesh
        GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Quad);
        visual.name = "Visual";
        visual.transform.SetParent(tile.transform);
        visual.transform.localPosition = Vector3.zero;
        visual.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        
        // Remove the quad's default collider
        Collider quadCol = visual.GetComponent<Collider>();
        if (quadCol != null) DestroyImmediate(quadCol);
        
        // Set grass-like material
        Renderer rend = visual.GetComponent<Renderer>();
        if (rend != null)
        {
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(0.2f, 0.6f, 0.2f);
            rend.material = mat;
        }
        
        // Add interactive component
        tile.AddComponent<LawnTileInteractive>();
        
        Debug.Log("Lawn Tile prefab created. Save to Prefabs folder and assign to LawnGridManager.");
    }
    
    private void OnDrawGizmosSelected()
    {
        // Visualize player capsule
        Gizmos.color = Color.green;
        Vector3 center = transform.position + Vector3.up * (playerHeight / 2f);
        
        // Draw capsule approximation
        Gizmos.DrawWireSphere(transform.position + Vector3.up * playerRadius, playerRadius);
        Gizmos.DrawWireSphere(transform.position + Vector3.up * (playerHeight - playerRadius), playerRadius);
        
        // Camera position
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position + Vector3.up * cameraHeight, 0.1f);
        
        // Ground check
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position + Vector3.up * 0.1f, 0.2f);
    }
}
