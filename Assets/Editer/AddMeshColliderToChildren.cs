using UnityEngine;
using UnityEditor;

public class AddMeshColliderToChildren
{
    [MenuItem("Tools/Add Mesh Colliders To Selected Children")]
    public static void AddMeshColliders()
    {
        GameObject selectedObject = Selection.activeGameObject;

        if (selectedObject == null)
        {
            Debug.LogWarning("Please select a parent object first.");
            return;
        }

        Transform[] children = selectedObject.GetComponentsInChildren<Transform>(true);

        int addedCount = 0;
        int existedCount = 0;
        int skippedCount = 0;

        foreach (Transform child in children)
        {
            GameObject obj = child.gameObject;

            MeshFilter meshFilter = obj.GetComponent<MeshFilter>();

            if (meshFilter == null || meshFilter.sharedMesh == null)
            {
                skippedCount++;
                continue;
            }

            MeshCollider meshCollider = obj.GetComponent<MeshCollider>();

            if (meshCollider == null)
            {
                meshCollider = obj.AddComponent<MeshCollider>();
                addedCount++;
            }
            else
            {
                existedCount++;
            }

            meshCollider.sharedMesh = meshFilter.sharedMesh;
            meshCollider.convex = false;
        }

        Debug.Log(
            "Add Mesh Collider complete for: " + selectedObject.name +
            "\nAdded Mesh Colliders: " + addedCount +
            "\nAlready Had Mesh Colliders: " + existedCount +
            "\nSkipped Objects Without Mesh: " + skippedCount
        );
    }
}