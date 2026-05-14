using UnityEngine;

public class InteractableObject : MonoBehaviour
{
    [Header("Interaction Info")]
    public string interactName = "Object";

    public virtual void Interact()
    {
        Debug.Log("Interacted with: " + interactName);
    }
}