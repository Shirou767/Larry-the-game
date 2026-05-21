using UnityEngine;
using UnityEditor;

public class RemoveMeshColliderFromChildren
{
    [MenuItem("Tools/Remove Mesh Colliders From Selected Children")]
    public static void RemoveMeshColliders()
    {
        GameObject selectedObject = Selection.activeGameObject;

        if (selectedObject == null)
        {
            Debug.LogWarning("Please select a parent object first.");
            return;
        }

        Transform[] children = selectedObject.GetComponentsInChildren<Transform>(true);

        int removedCount = 0;

        foreach (Transform child in children)
        {
            GameObject obj = child.gameObject;

            MeshCollider[] meshColliders = obj.GetComponents<MeshCollider>();

            foreach (MeshCollider meshCollider in meshColliders)
            {
                Object.DestroyImmediate(meshCollider);
                removedCount++;
            }
        }

        Debug.Log(
            "Remove Mesh Collider complete for: " + selectedObject.name +
            "\nRemoved Mesh Colliders: " + removedCount
        );
    }
}