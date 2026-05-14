using UnityEngine;

public class ConsumableItem : HoldableItem
{
    [Header("Consumable")]
    public string useMessage = "James used this item.";

    protected override void Start()
    {
        base.Start();

        canUse = true;
        canPlace = false;
        destroyAfterUse = true;
    }

    public override void UseItem()
    {
        if (!canUse)
        {
            Debug.Log(itemName + " cannot be used.");
            return;
        }

        Debug.Log(useMessage);

        if (destroyAfterUse)
        {
            PlayerHand.Instance.ClearHeldItem();
            Destroy(gameObject);
        }
    }
}