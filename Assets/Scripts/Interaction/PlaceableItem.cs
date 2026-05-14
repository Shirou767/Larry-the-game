using UnityEngine;

public class PlaceableItem : HoldableItem
{
    [Header("Placeable")]
    public string placeMessage = "Item has been placed.";

    protected override void Start()
    {
        base.Start();

        canUse = false;
        canPlace = true;
        destroyAfterUse = false;
    }

    public override void PlaceItem()
    {
        if (!canPlace)
        {
            Debug.Log(itemName + " cannot be placed.");
            return;
        }

        Debug.Log(placeMessage);
    }
}