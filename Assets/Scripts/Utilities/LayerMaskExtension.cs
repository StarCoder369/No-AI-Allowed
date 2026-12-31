using UnityEngine;

public static class LayerMaskExtensions
{
    public static bool IsInLayerMask(this GameObject obj, LayerMask mask)
    {
        return (mask.value & (1 << obj.layer)) != 0;
    }
}
