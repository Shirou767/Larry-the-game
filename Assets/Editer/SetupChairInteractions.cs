using UnityEngine;
using UnityEditor;

public class SetupChairInteractions
{
    [MenuItem("Tools/Setup Gheda ChairInteraction With Fixed Points")]
    public static void SetupGhedaChairInteractionWithFixedPoints()
    {
        GameObject selectedObject = Selection.activeGameObject;

        if (selectedObject == null)
        {
            Debug.LogWarning("Please select a parent object first. Example: Park");
            return;
        }

        GameObject playerObject = GameObject.Find("Player");

        FirstPersonController playerController = null;
        Transform playerTransform = null;

        if (playerObject != null)
        {
            playerController = playerObject.GetComponent<FirstPersonController>();
            playerTransform = playerObject.transform;
        }
        else
        {
            Debug.LogWarning("Player object not found in scene.");
        }

        Transform[] allObjects = selectedObject.GetComponentsInChildren<Transform>(true);

        int setupCount = 0;
        int missingCube003Count = 0;

        foreach (Transform obj in allObjects)
        {
            string lowerName = obj.name.ToLower();

            bool isGhedaParent =
                lowerName.Contains("gheda") ||
                lowerName.Contains("ghe") ||
                lowerName.Contains("ghế") ||
                lowerName.Contains("ghế đá");

            if (!isGhedaParent)
            {
                continue;
            }

            Transform cube003 = obj.Find("Cube.003");

            if (cube003 == null)
            {
                missingCube003Count++;
                Debug.LogWarning("Missing Cube.003 inside: " + obj.name);
                continue;
            }

            GameObject chairObject = cube003.gameObject;

            ChairInteraction chairInteraction = chairObject.GetComponent<ChairInteraction>();

            if (chairInteraction == null)
            {
                chairInteraction = chairObject.AddComponent<ChairInteraction>();
            }

            Collider collider = chairObject.GetComponent<Collider>();

            if (collider == null)
            {
                chairObject.AddComponent<BoxCollider>();
            }

            Transform sitPoint = cube003.Find("SitPoint");

            if (sitPoint == null)
            {
                GameObject sitPointObject = new GameObject("SitPoint");
                sitPointObject.transform.SetParent(cube003);
                sitPoint = sitPointObject.transform;
            }

            sitPoint.localPosition = new Vector3(0.087f, 0.51f, 1.03f);
            sitPoint.localEulerAngles = new Vector3(-83.73f, -104.4f, -74.1f);
            sitPoint.localScale = Vector3.one;

            Transform liePoint = cube003.Find("LiePoint");

            if (liePoint == null)
            {
                GameObject liePointObject = new GameObject("LiePoint");
                liePointObject.transform.SetParent(cube003);
                liePoint = liePointObject.transform;
            }

            liePoint.localPosition = new Vector3(-0.837f, -0.010f, 1.2000f);
            liePoint.localEulerAngles = new Vector3(0f, 0f, -87.60f);
            liePoint.localScale = Vector3.one;

            chairInteraction.chairName = obj.name;
            chairInteraction.sitPoint = sitPoint;
            chairInteraction.liePoint = liePoint;

            if (playerController != null)
            {
                chairInteraction.playerController = playerController;
            }

            if (playerTransform != null)
            {
                chairInteraction.playerTransform = playerTransform;
            }

            EditorUtility.SetDirty(chairObject);
            EditorUtility.SetDirty(chairInteraction);
            EditorUtility.SetDirty(sitPoint.gameObject);
            EditorUtility.SetDirty(liePoint.gameObject);

            setupCount++;
        }

        Debug.Log(
            "Setup Gheda ChairInteraction finished." +
            "\nSelected Parent: " + selectedObject.name +
            "\nSetup Count: " + setupCount +
            "\nMissing Cube.003 Count: " + missingCube003Count
        );
    }
}