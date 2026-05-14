using UnityEngine;

public class HoldableItem : InteractableObject
{
    [Header("Item Info")]
    public string itemName = "Item";

    [Header("Item Settings")]
    public bool canUse = true;
    public bool canPlace = false;
    public bool destroyAfterUse = false;

    protected virtual void Start()
    {
        interactName = itemName;
    }

    public override void Interact()
    {
        if (PlayerHand.Instance == null)
        {
            Debug.LogWarning("PlayerHand not found.");
            return;
        }

        PlayerHand.Instance.PickUpItem(this);
    }

    public virtual void UseItem()
    {
        if (!canUse)
        {
            Debug.Log(itemName + " cannot be used.");
            return;
        }

        Debug.Log("Used item: " + itemName);

        if (destroyAfterUse)
        {
            PlayerHand.Instance.ClearHeldItem();
            Destroy(gameObject);
        }
    }

    public virtual void PlaceItem()
    {
        if (!canPlace)
        {
            Debug.Log(itemName + " cannot be placed.");
            return;
        }

        Debug.Log("Placed item: " + itemName);
    }
}