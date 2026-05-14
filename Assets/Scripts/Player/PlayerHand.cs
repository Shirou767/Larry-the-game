using UnityEngine;

public class PlayerHand : MonoBehaviour
{
    public static PlayerHand Instance;

    [Header("Hand")]
    public Transform holdPoint;
    public HoldableItem heldItem;

    [Header("Drop / Place")]
    public float dropForce = 2f;
    public float placeDistance = 2f;

    private Rigidbody heldRigidbody;
    private Collider heldCollider;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        if (heldItem == null) return;

        if (Input.GetMouseButtonDown(0))
        {
            UseHeldItem();
        }

        if (Input.GetMouseButtonDown(1))
        {
            PlaceHeldItem();
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            DropItem();
        }
    }

    public void PickUpItem(HoldableItem itemToPick)
    {
        if (heldItem != null)
        {
            Debug.Log("Already holding an item.");
            return;
        }

        heldItem = itemToPick;

        heldRigidbody = heldItem.GetComponent<Rigidbody>();
        heldCollider = heldItem.GetComponent<Collider>();

        if (heldRigidbody != null)
        {
            heldRigidbody.isKinematic = true;
            heldRigidbody.useGravity = false;
        }

        if (heldCollider != null)
        {
            heldCollider.enabled = false;
        }

        heldItem.transform.SetParent(holdPoint);
        heldItem.transform.localPosition = Vector3.zero;
        heldItem.transform.localRotation = Quaternion.identity;

        Debug.Log("Picked up: " + heldItem.itemName);
    }

    private void UseHeldItem()
    {
        if (heldItem == null) return;

        heldItem.UseItem();
    }

    private void PlaceHeldItem()
    {
        if (heldItem == null) return;

        if (!heldItem.canPlace)
        {
            Debug.Log(heldItem.itemName + " cannot be placed.");
            return;
        }

        Transform cameraTransform = holdPoint.parent;

        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
        RaycastHit hit;

        Vector3 placePosition;

        if (Physics.Raycast(ray, out hit, placeDistance + 2f))
        {
            placePosition = hit.point;
        }
        else
        {
            placePosition = cameraTransform.position + cameraTransform.forward * placeDistance;
        }

        heldItem.transform.SetParent(null);
        heldItem.transform.position = placePosition;

        if (heldCollider != null)
        {
            heldCollider.enabled = true;
        }

        if (heldRigidbody != null)
        {
            heldRigidbody.isKinematic = false;
            heldRigidbody.useGravity = true;
        }

        heldItem.PlaceItem();

        Debug.Log("Placed: " + heldItem.itemName);

        ClearHeldItem();
    }

    public void DropItem()
    {
        if (heldItem == null) return;

        HoldableItem itemToDrop = heldItem;

        itemToDrop.transform.SetParent(null);

        if (heldCollider != null)
        {
            heldCollider.enabled = true;
        }

        if (heldRigidbody != null)
        {
            heldRigidbody.isKinematic = false;
            heldRigidbody.useGravity = true;
            heldRigidbody.AddForce(holdPoint.forward * dropForce, ForceMode.Impulse);
        }

        Debug.Log("Dropped: " + itemToDrop.itemName);

        ClearHeldItem();
    }

    public void ClearHeldItem()
    {
        heldItem = null;
        heldRigidbody = null;
        heldCollider = null;
    }
}