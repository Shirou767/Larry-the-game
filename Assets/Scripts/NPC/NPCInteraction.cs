using UnityEngine;

public class NPCInteraction : InteractableObject
{
    [Header("NPC Info")]
    public string npcName = "NPC";

    [TextArea(2, 5)]
    public string dialogueLine = "Hello.";

    private void Start()
    {
        interactName = npcName;
    }

    public override void Interact()
    {
        Debug.Log(npcName + ": " + dialogueLine);
    }
}