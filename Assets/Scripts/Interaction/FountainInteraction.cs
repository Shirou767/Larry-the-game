using UnityEngine;

public class FountainInteraction : InteractableObject
{
    [Header("Fountain State")]
    public bool hasWashedFace = false;

    private void Start()
    {
        interactName = "Fountain";
    }

    public override void Interact()
    {
        if (hasWashedFace)
        {
            Debug.Log("James already washed his face.");
            return;
        }

        hasWashedFace = true;

        Debug.Log("James washed his face at the fountain.");
    }
}