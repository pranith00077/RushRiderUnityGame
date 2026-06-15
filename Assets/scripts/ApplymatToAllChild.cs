using UnityEngine;

public class ApplyMaterialToChildren : MonoBehaviour
{
    public Material newMaterial;

    [ContextMenu("Apply Material To All Children")]
    void ApplyMaterial()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>(true);

        foreach (Renderer rend in renderers)
        {
            Material[] mats = rend.sharedMaterials;

            for (int i = 0; i < mats.Length; i++)
            {
                mats[i] = newMaterial;
            }

            rend.sharedMaterials = mats;
        }

        Debug.Log("Material applied to all child meshes.");
    }
}