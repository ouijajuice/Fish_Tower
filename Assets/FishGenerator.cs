using UnityEngine;

public class FishGenerator : MonoBehaviour
{
    [System.Serializable]
    public struct ShapeKeyRule
    {
        public string shapeKeyName;
        [Range(0f, 100f)] public float minWeight;
        [Range(0f, 100f)] public float maxWeight;
        [Range(0f, 1f)] public float chanceToApply; // Set < 1 for rarer traits like Head_Hump or Chin_Hump
    }

    [System.Serializable]
    public struct MaterialSlotRule
    {
        public string label;        // Just for readability in the Inspector (e.g., "Body", "Fins", "Eyes")
        public int materialIndex;   // Matches the Element index in SkinnedMeshRenderer -> Materials
        public bool skipRecolor;    // Check this for eyes/pupils if you want to keep their default color
        public Gradient colorPool;  // Colors this specific part can roll from
    }

    [Header("Mesh Reference")]
    public SkinnedMeshRenderer fishRenderer;

    [Header("Shader Property")]
    [Tooltip("Use '_BaseColor' for URP/HDRP Lit, or '_Color' for Built-in Standard.")]
    public string colorPropertyName = "_BaseColor";

    [Header("Shape Keys")]
    public ShapeKeyRule[] shapeKeyRules;

    [Header("Material Slots")]
    public MaterialSlotRule[] materialSlotRules;

    [Header("Optional Swim Shader")]
    public bool useSwimShader = false;
    public Vector2 swimSpeedRange = new Vector2(4f, 7.5f);

    private MaterialPropertyBlock _propBlock;
    private int _colorPropId;
    private int _swimSpeedPropId;

    // Automatically populates your 11 Shape Keys when you attach this script in Unity
    private void Reset()
    {
        fishRenderer = GetComponentInChildren<SkinnedMeshRenderer>();

        shapeKeyRules = new ShapeKeyRule[]
        {
            new ShapeKeyRule { shapeKeyName = "Body_Length",         minWeight = 0f, maxWeight = 100f, chanceToApply = 1f },
            new ShapeKeyRule { shapeKeyName = "Body_Height",         minWeight = 0f, maxWeight = 100f, chanceToApply = 1f },
            new ShapeKeyRule { shapeKeyName = "Belly_Fatness",       minWeight = 0f, maxWeight = 100f, chanceToApply = 1f },
            new ShapeKeyRule { shapeKeyName = "Eye_Size",            minWeight = 0f, maxWeight = 100f, chanceToApply = 1f },
            new ShapeKeyRule { shapeKeyName = "Snout_Length",        minWeight = 0f, maxWeight = 100f, chanceToApply = 1f },
            new ShapeKeyRule { shapeKeyName = "Head_Hump",           minWeight = 0f, maxWeight = 100f, chanceToApply = 0.4f },
            new ShapeKeyRule { shapeKeyName = "Dorsal_Fin_Height",   minWeight = 0f, maxWeight = 100f, chanceToApply = 1f },
            new ShapeKeyRule { shapeKeyName = "Pectoral_Fin_Length", minWeight = 0f, maxWeight = 100f, chanceToApply = 1f },
            new ShapeKeyRule { shapeKeyName = "Tail_Fin_Size",       minWeight = 0f, maxWeight = 100f, chanceToApply = 1f },
            new ShapeKeyRule { shapeKeyName = "Chin_Hump",           minWeight = 0f, maxWeight = 100f, chanceToApply = 0.4f },
            new ShapeKeyRule { shapeKeyName = "Head_Crown",          minWeight = 0f, maxWeight = 100f, chanceToApply = 0.5f },
        };
    }

    private void Awake()
    {
        _colorPropId = Shader.PropertyToID(colorPropertyName);
        _swimSpeedPropId = Shader.PropertyToID("_SwimSpeed");
    }

    private void Start()
    {
        Generate(Random.Range(0, 99999));
    }

    [ContextMenu("Generate Random Fish")]
    public void GenerateRandom()
    {
        Generate(Random.Range(0, 99999));
    }

    public void Generate(int seed)
    {
        if (fishRenderer == null) return;

        Random.InitState(seed);
        Mesh mesh = fishRenderer.sharedMesh;

        // 1. Apply Shape Keys
        foreach (var rule in shapeKeyRules)
        {
            int index = mesh.GetBlendShapeIndex(rule.shapeKeyName);
            if (index == -1) continue;

            float weight = (Random.value <= rule.chanceToApply)
                ? Random.Range(rule.minWeight, rule.maxWeight)
                : 0f;

            fishRenderer.SetBlendShapeWeight(index, weight);
        }

        // 2. Recolor Each Material Slot Independently
        _propBlock ??= new MaterialPropertyBlock();
        if (_colorPropId == 0) _colorPropId = Shader.PropertyToID(colorPropertyName);
        if (_swimSpeedPropId == 0) _swimSpeedPropId = Shader.PropertyToID("_SwimSpeed");

        float swimSpeed = Random.Range(swimSpeedRange.x, swimSpeedRange.y);
        int totalMaterials = fishRenderer.sharedMaterials.Length;

        foreach (var slot in materialSlotRules)
        {
            if (slot.materialIndex < 0 || slot.materialIndex >= totalMaterials) continue;

            _propBlock.Clear();
            fishRenderer.GetPropertyBlock(_propBlock, slot.materialIndex);

            if (!slot.skipRecolor && slot.colorPool != null)
            {
                _propBlock.SetColor(_colorPropId, slot.colorPool.Evaluate(Random.value));
            }

            if (useSwimShader)
            {
                _propBlock.SetFloat(_swimSpeedPropId, swimSpeed);
            }

            fishRenderer.SetPropertyBlock(_propBlock, slot.materialIndex);
        }
    }
}