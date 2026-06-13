using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CanVariant
{
    public string variantName;
    public Material tapaMaterial;
    public Material volumenesMaterial;
}

public class CanMaterialSwapper : MonoBehaviour
{
    [Header("Renderers")]
    public Renderer tapaInterior;
    public Renderer volumenes;

    [Header("Variantes")]
    public List<CanVariant> variants = new List<CanVariant>();

    public System.Action<int, CanVariant> OnVariantChange;

    private int currentIndex;

    void Start()
    {
        if (variants.Count > 0)
        {
            Apply(0);
        }
    }

    public void NextVariant()
    {
        if (variants.Count == 0) return;

        currentIndex = (currentIndex + 1) % variants.Count;

        Apply(currentIndex);

        OnVariantChange?.Invoke(currentIndex, variants[currentIndex]);
    }

    public void PreviousVariant()
    {
        if (variants.Count == 0) return;

        currentIndex = (currentIndex - 1 + variants.Count) % variants.Count;

        Apply(currentIndex);

        OnVariantChange?.Invoke(currentIndex, variants[currentIndex]);
    }

    public void SetVariantIndex(int index)
    {
        if (index < 0 || index >= variants.Count)
        {
            Debug.LogError("Índice fuera de rango");
            return;
        }

        currentIndex = index;

        Apply(currentIndex);

        OnVariantChange?.Invoke(currentIndex, variants[currentIndex]);
    }

    void Apply(int index)
    {
        if (index >= variants.Count)
        {
            Debug.LogError("Índice fuera de rango");
            return;
        }

        CanVariant variant = variants[index];

        if (tapaInterior != null)
            tapaInterior.material = variant.tapaMaterial;

        if (volumenes != null)
            volumenes.material = variant.volumenesMaterial;
    }

    public CanVariant CurrentVariant =>
        variants.Count > 0 ? variants[currentIndex] : null;

    public int CurrentIndex => currentIndex;

    public int VariantCount => variants.Count;

    public string CurrentVariantName =>
        CurrentVariant?.variantName ?? "";
}