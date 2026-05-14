using UnityEngine;
using TMPro;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Raycast")]
    public Transform cameraTransform;
    public float interactDistance = 3f;

    [Header("UI")]
    public TextMeshProUGUI interactText;

    private InteractableObject currentInteractable;

    private void Update()
    {
        CheckForInteractable();

        if (currentInteractable != null && Input.GetKeyDown(KeyCode.E))
        {
            currentInteractable.Interact();
        }
    }

    private void CheckForInteractable()
    {
        currentInteractable = null;
        interactText.gameObject.SetActive(false);

        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactDistance))
        {
            InteractableObject interactable = hit.collider.GetComponent<InteractableObject>();

            if (interactable != null)
            {
                currentInteractable = interactable;
                interactText.gameObject.SetActive(true);
                interactText.text = "Press E to interact with " + interactable.interactName;
            }
        }
    }
}