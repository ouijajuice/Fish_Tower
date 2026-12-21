using UnityEngine;

public class FishGenerator : MonoBehaviour
{
    [System.Serializable]
    public struct ShapeKeyRule
    {
        public string shapeKeyName;
        [Range(0f, 100f)] public float minWeight;
        [Range(0f, 100f)] public float maxWeight;
        [Range(0f, 1f)] public float chanceToApply;
    }

    [System.Serializable]
    public struct MaterialSlotRule
    {
        public string label;
        public int materialIndex;
        public bool skipRecolor;
        public Gradient colorPool;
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

    private MaterialPropertyBlock _propBlock;
    private int _colorPropId;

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

        foreach (var rule in shapeKeyRules)
        {
            int index = mesh.GetBlendShapeIndex(rule.shapeKeyName);
            if (index == -1) continue;

            float weight = (Random.value <= rule.chanceToApply)
                ? Random.Range(rule.minWeight, rule.maxWeight)
                : 0f;

            fishRenderer.SetBlendShapeWeight(index, weight);
        }

        _propBlock ??= new MaterialPropertyBlock();
        if (_colorPropId == 0) _colorPropId = Shader.PropertyToID(colorPropertyName);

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

            fishRenderer.SetPropertyBlock(_propBlock, slot.materialIndex);
        }
    }
}