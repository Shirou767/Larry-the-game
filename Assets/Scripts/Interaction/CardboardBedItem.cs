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
        if (isLyingDown)
        {
            return;
        }

        if (!isPlaced)
        {
            PickUpCardboard();
            return;
        }

        ShowCardboardChoices();
    }

    public override void PlaceItem()
    {
        isPlaced = true;
        isLyingDown = false;

        Debug.Log("Cardboard placed.");
    }

    private void ShowCardboardChoices()
    {
        if (InteractionChoiceManager.Instance == null)
        {
            Debug.LogWarning("InteractionChoiceManager not found.");
            return;
        }

        InteractionChoiceManager.Instance.ShowChoice(
            "Cardboard",
            "Lie down",
            "Fold and pick up",
            LieDown,
            FoldAndPickUp
        );
    }

    private void PickUpCardboard()
    {
        if (PlayerHand.Instance == null)
        {
            Debug.LogWarning("PlayerHand not found.");
            return;
        }

        if (PlayerHand.Instance.heldItem != null)
        {
            Debug.Log("Player is already holding an item.");
            return;
        }

        PlayerHand.Instance.PickUpItem(this);
        Debug.Log("Picked up cardboard.");
    }

    private void FoldAndPickUp()
    {
        if (PlayerHand.Instance == null)
        {
            Debug.LogWarning("PlayerHand not found.");
            return;
        }

        if (PlayerHand.Instance.heldItem != null)
        {
            Debug.Log("Player is already holding an item.");
            return;
        }

        isPlaced = false;
        isLyingDown = false;

        PlayerHand.Instance.PickUpItem(this);
        Debug.Log("Folded and picked up cardboard.");
    }

    private void LieDown()
    {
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

        Debug.Log("Player is lying down.");
    }

    private void StandUp()
    {
        if (playerTransform == null || playerController == null)
        {
            return;
        }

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

        Debug.Log("Player stood up.");
    }
}