using UnityEngine;

public class ChairInteraction : InteractableObject
{
    [Header("Chair Info")]
    public string chairName = "Chair";

    [Header("Points")]
    public Transform sitPoint;
    public Transform liePoint;

    [Header("Player")]
    public FirstPersonController playerController;
    public Transform playerTransform;

    [Header("State")]
    public bool isUsingChair = false;

    private Vector3 previousPosition;
    private Quaternion previousRotation;

    protected void Start()
    {
        interactName = chairName;
    }

    private void Update()
    {
        if (isUsingChair && Input.GetKeyDown(KeyCode.Space))
        {
            StandUp();
        }
    }

    public override void Interact()
    {
        if (isUsingChair)
        {
            return;
        }

        ShowChairChoices();
    }

    private void ShowChairChoices()
    {
        if (InteractionChoiceManager.Instance == null)
        {
            Debug.LogWarning("InteractionChoiceManager not found.");
            return;
        }

        InteractionChoiceManager.Instance.ShowChoice(
            chairName,
            "Sit",
            "Lie Down",
            SitDown,
            LieDown
        );
    }

    private void SitDown()
    {
        if (sitPoint == null)
        {
            Debug.LogWarning("SitPoint is missing.");
            return;
        }

        MovePlayerToPoint(sitPoint);
        Debug.Log("Player sat on " + chairName);
    }

    private void LieDown()
    {
        if (liePoint == null)
        {
            Debug.LogWarning("LiePoint is missing.");
            return;
        }

        MovePlayerToPoint(liePoint);
        Debug.Log("Player lay down on " + chairName);
    }

    private void MovePlayerToPoint(Transform targetPoint)
    {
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

        playerTransform.position = targetPoint.position;
        playerTransform.rotation = targetPoint.rotation;

        if (characterController != null)
        {
            characterController.enabled = true;
        }

        playerController.canMove = false;
        playerController.canLook = true;

        isUsingChair = true;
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

        isUsingChair = false;

        Debug.Log("Player stood up from " + chairName);
    }
}