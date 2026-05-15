using UnityEngine;

public class CardboardBedItem : HoldableItem
{
    [Header("Cardboard Bed")]
    public Transform liePoint;

    [Header("Player")]
    public FirstPersonController playerController;
    public Transform playerTransform;

    [Header("State")]
    public bool isPlaced = false;
    public bool isLyingDown = false;

    private Vector3 previousPosition;
    private Quaternion previousRotation;

    protected override void Start()
    {
        base.Start();

        itemName = "Cardboard";
        interactName = itemName;

        canUse = false;
        canPlace = true;
        destroyAfterUse = false;
    }

    private void Update()
    {
        if (isLyingDown && Input.GetKeyDown(KeyCode.Space))
        {
            StandUp();
        }
    }

    public override void Interact()
    {
        if (!isPlaced)
        {
            if (PlayerHand.Instance == null)
            {
                Debug.LogWarning("PlayerHand not found.");
                return;
            }

            PlayerHand.Instance.PickUpItem(this);
        }
        else
        {
            LieDown();
        }
    }

    public override void PlaceItem()
    {
        isPlaced = true;
        Debug.Log("Cardboard has been placed. Player can now lie down.");
    }

    private void LieDown()
    {
        if (isLyingDown) return;

        if (liePoint == null)
        {
            Debug.LogWarning("LiePoint is missing.");
            return;
        }

        if (playerTransform == null)
        {
            Debug.LogWarning("Player Transform is missing.");
            return;
        }

        if (playerController == null)
        {
            Debug.LogWarning("Player Controller is missing.");
            return;
        }

        previousPosition = playerTransform.position;
        previousRotation = playerTransform.rotation;

        CharacterController characterController = playerTransform.GetComponent<CharacterController>();

        if (characterController != null)
        {
            characterController.enabled = false;
        }

        playerTransform.position = liePoint.position;
        playerTransform.rotation = liePoint.rotation;

        if (characterController != null)
        {
            characterController.enabled = true;
        }

        playerController.canMove = false;
        playerController.canLook = true;

        isLyingDown = true;

        Debug.Log("Player is lying down on the cardboard.");
    }

    private void StandUp()
    {
        if (playerTransform == null || playerController == null) return;

        CharacterController characterController = playerTransform.GetComponent<CharacterController>();

        if (characterController != null)
        {
            characterController.enabled = false;
        }

        playerTransform.position = previousPosition;
        playerTransform.rotation = previousRotation;

        if (characterController != null)
        {
            characterController.enabled = true;
        }

        playerController.canMove = true;
        playerController.canLook = true;

        isLyingDown = false;

        Debug.Log("Player stood up from the cardboard.");
    }
}