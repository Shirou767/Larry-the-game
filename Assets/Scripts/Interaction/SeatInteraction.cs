using UnityEngine;

public class SeatInteraction : InteractableObject
{
    [Header("Seat Info")]
    public string seatName = "Chair";

    [Header("Sit Point")]
    public Transform sitPoint;

    [Header("Player")]
    public FirstPersonController playerController;
    public Transform playerTransform;

    private bool isSitting = false;
    private Vector3 previousPosition;
    private Quaternion previousRotation;

    private void Start()
    {
        interactName = seatName;
    }

    private void Update()
    {
        if (isSitting && Input.GetKeyDown(KeyCode.Space))
        {
            StandUp();
        }
    }

    public override void Interact()
    {
        if (!isSitting)
        {
            SitDown();
        }
        else
        {
            StandUp();
        }
    }

    private void SitDown()
    {
        if (sitPoint == null)
        {
            Debug.LogWarning("SitPoint is missing.");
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

        playerTransform.position = sitPoint.position;
        playerTransform.rotation = sitPoint.rotation;

        if (characterController != null)
        {
            characterController.enabled = true;
        }

        playerController.canMove = false;
        playerController.canLook = true;

        isSitting = true;

        Debug.Log("Player sat on " + seatName);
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

        isSitting = false;

        Debug.Log("Player stood up from " + seatName);
    }
}