using UnityEngine;


/// <summary>
/// this script generates a random fish by modifying the mesh's shape keys and material colors based on defined rules.
/// specifically for the fish model in this project, but can be adapted for other models with shape keys and materials.
/// </summary>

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
        public bool useNoisePattern;

        [Header("Override Master Palette")]
        public bool useCustomGradients;
        public Gradient colorAPool;
        public Gradient colorBPool;
    }

    [Header("Mesh Reference")]
    public SkinnedMeshRenderer fishRenderer;

    [Header("Shader Property")]
    [Tooltip("Use '_BaseColor' for URP and HDRP Lit, or '_Color' for Built-in.")]
    public string colorPropertyName = "_BaseColor";

    [Header("Size Randomization")]
    [Range(0.05f, 1f)] public float minSize = 0.05f;
    [Range(0.05f, 1f)] public float maxSize = 1.0f;

    [Header("Master Color Palette")]
    public Gradient masterGradient;
    [Range(0f, 0.5f)] public float hueVariation = 0.06f;
    [Range(0f, 0.5f)] public float saturationVariation = 0.2f;
    [Range(0f, 0.5f)] public float valueVariation = 0.25f;
    [Range(0f, 1f)] public float rareNewColorChance = 0.12f;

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

        //size randomization
        float scale = Random.Range(Mathf.Min(minSize, maxSize), Mathf.Max(minSize, maxSize));
        transform.localScale = Vector3.one * scale;

        Mesh mesh = fishRenderer.sharedMesh;

        //shape key randomization
        foreach (var rule in shapeKeyRules)
        {
            int index = mesh.GetBlendShapeIndex(rule.shapeKeyName);
            if (index == -1) continue;

            float weight = (Random.value <= rule.chanceToApply)
                ? Random.Range(rule.minWeight, rule.maxWeight)
                : 0f;

            fishRenderer.SetBlendShapeWeight(index, weight);
        }

        Color fishBaseColor = masterGradient != null ? masterGradient.Evaluate(Random.value) : Color.white;

        _propBlock ??= new MaterialPropertyBlock();

        int colorAId = Shader.PropertyToID("_ColorA");
        int colorBId = Shader.PropertyToID("_ColorB");
        int tilingId = Shader.PropertyToID("_PatternTiling");
        int offsetId = Shader.PropertyToID("_PatternOffset");
        int fallbackColorId = Shader.PropertyToID(colorPropertyName);

        int totalMaterials = fishRenderer.sharedMaterials.Length;

        //material slot randomization
        foreach (var slot in materialSlotRules)
        {
            if (slot.materialIndex < 0 || slot.materialIndex >= totalMaterials) continue;

            _propBlock.Clear();
            fishRenderer.GetPropertyBlock(_propBlock, slot.materialIndex);

            if (!slot.skipRecolor)
            {
                Color colA = slot.useCustomGradients
                    ? (slot.colorAPool != null ? slot.colorAPool.Evaluate(Random.value) : Color.white)
                    : GetVariedColor(fishBaseColor);

                if (slot.useNoisePattern)
                {
                    Color colB = slot.useCustomGradients
                        ? (slot.colorBPool != null ? slot.colorBPool.Evaluate(Random.value) : colA)
                        : GetVariedColor(fishBaseColor);

                    int style = Random.Range(0, 5);
                    Vector2 tiling = style switch
                    {
                        0 => new Vector2(Random.Range(8f, 16f), Random.Range(1f, 2.5f)),
                        1 => new Vector2(Random.Range(1f, 2.5f), Random.Range(7f, 13f)),
                        2 => Vector2.one * Random.Range(6f, 12f),
                        3 => Vector2.one * Random.Range(2f, 4f),
                        _ => Vector2.one
                    };

                    if (style == 4) colB = colA;

                    _propBlock.SetColor(colorAId, colA);
                    _propBlock.SetColor(colorBId, colB);
                    _propBlock.SetVector(tilingId, tiling);
                    _propBlock.SetVector(offsetId, new Vector2(Random.Range(0f, 100f), Random.Range(0f, 100f)));
                }
                else
                {
                    _propBlock.SetColor(fallbackColorId, colA);
                }
            }

            fishRenderer.SetPropertyBlock(_propBlock, slot.materialIndex);
        }
    }

    private Color GetVariedColor(Color baseColor)
    {
        if (masterGradient != null && Random.value <= rareNewColorChance)
        {
            return masterGradient.Evaluate(Random.value);
        }

        Color.RGBToHSV(baseColor, out float h, out float s, out float v);

        h = Mathf.Repeat(h + Random.Range(-hueVariation, hueVariation), 1f);
        s = Mathf.Clamp01(s + Random.Range(-saturationVariation, saturationVariation));
        v = Mathf.Clamp01(v + Random.Range(-valueVariation, valueVariation));

        return Color.HSVToRGB(h, s, v);
    }
}