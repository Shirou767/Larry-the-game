using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class CatInteraction : InteractableObject
{
    [Header("Cat Info")]
    public string catName = "Miguel";

    [Header("Movement")]
    public float chairSearchRadius = 50f;
    public float stopDistanceFromChair = 0.6f;

    [Header("Jump Settings")]
    public float jumpDuration = 0.45f;
    public float jumpHeight = 0.5f;

    [Header("Shoo Away")]
    public string treeTag = "Tree";
    public float treeJumpHeightOffset = 2f;
    public float delayBeforeTreeJump = 0.35f;
    public float delayBeforeDisappear = 0.5f;

    [Header("Player")]
    public Transform playerTransform;

    private NavMeshAgent agent;
    private bool isBusy = false;
    private bool hasBeenPet = false;
    private bool hasRunAway = false;

    private void Start()
    {
        interactName = catName;

        agent = GetComponent<NavMeshAgent>();

        if (agent == null)
        {
            Debug.LogWarning("Miguel needs a NavMeshAgent.");
        }

        if (playerTransform == null)
        {
            GameObject playerObject = GameObject.Find("Player");

            if (playerObject != null)
            {
                playerTransform = playerObject.transform;
            }
        }
    }

    public override void Interact()
    {
        if (isBusy) return;

        if (hasBeenPet || hasRunAway)
        {
            Debug.Log(catName + " has already reacted.");
            return;
        }

        ShowCatChoices();
    }

    private void ShowCatChoices()
    {
        if (InteractionChoiceManager.Instance == null)
        {
            Debug.LogWarning("InteractionChoiceManager not found.");
            return;
        }

        InteractionChoiceManager.Instance.ShowChoice(
            catName,
            "Pet",
            "Shoo Away",
            PetCat,
            ShooAway
        );
    }

    private void PetCat()
    {
        if (agent == null) return;

        ChairInteraction nearestChair = FindNearestChair();

        if (nearestChair == null)
        {
            Debug.LogWarning("No nearest ChairInteraction found near Miguel.");
            return;
        }

        if (nearestChair.sitPoint == null)
        {
            Debug.LogWarning("Nearest chair does not have a SitPoint.");
            return;
        }

        hasBeenPet = true;

        StartCoroutine(PetSequence(nearestChair));
    }

    private void ShooAway()
    {
        if (agent == null) return;

        ChairInteraction farthestChair = FindFarthestChair();

        if (farthestChair == null)
        {
            Debug.LogWarning("No farthest ChairInteraction found near Miguel.");
            return;
        }

        if (farthestChair.sitPoint == null)
        {
            Debug.LogWarning("Farthest chair does not have a SitPoint.");
            return;
        }

        hasRunAway = true;

        StartCoroutine(ShooAwaySequence(farthestChair));
    }

    private IEnumerator PetSequence(ChairInteraction nearestChair)
    {
        isBusy = true;

        yield return StartCoroutine(MoveToChairAndJump(nearestChair));

        Debug.Log(catName + " jumped onto the nearest chair sit point.");
        Debug.Log("Ready for dream sequence.");

        isBusy = false;
    }

    private IEnumerator ShooAwaySequence(ChairInteraction farthestChair)
    {
        isBusy = true;

        yield return StartCoroutine(MoveToChairAndJump(farthestChair));

        yield return new WaitForSeconds(delayBeforeTreeJump);

        Transform tree = FindNearestTree();

        if (tree == null)
        {
            Debug.LogWarning("No tree found. Please set Tag = Tree for at least one tree.");
            isBusy = false;
            yield break;
        }

        Vector3 treeJumpPosition = tree.position + new Vector3(0f, treeJumpHeightOffset, 0f);

        yield return StartCoroutine(JumpToPoint(treeJumpPosition, tree.rotation));

        yield return new WaitForSeconds(delayBeforeDisappear);

        Debug.Log(catName + " jumped onto the tree and disappeared.");

        isBusy = false;
        gameObject.SetActive(false);
    }

    private ChairInteraction FindNearestChair()
    {
        ChairInteraction[] chairs = FindObjectsOfType<ChairInteraction>();

        ChairInteraction nearestChair = null;
        float nearestDistance = Mathf.Infinity;

        foreach (ChairInteraction chair in chairs)
        {
            if (chair == null || chair.sitPoint == null) continue;

            float distance = Vector3.Distance(transform.position, chair.sitPoint.position);

            if (distance < nearestDistance && distance <= chairSearchRadius)
            {
                nearestDistance = distance;
                nearestChair = chair;
            }
        }

        return nearestChair;
    }

    private ChairInteraction FindFarthestChair()
    {
        ChairInteraction[] chairs = FindObjectsOfType<ChairInteraction>();

        ChairInteraction farthestChair = null;
        float farthestDistance = -1f;

        foreach (ChairInteraction chair in chairs)
        {
            if (chair == null || chair.sitPoint == null) continue;

            float distance = Vector3.Distance(transform.position, chair.sitPoint.position);

            if (distance > farthestDistance && distance <= chairSearchRadius)
            {
                farthestDistance = distance;
                farthestChair = chair;
            }
        }

        return farthestChair;
    }

    private Transform FindNearestTree()
    {
        GameObject[] trees = GameObject.FindGameObjectsWithTag(treeTag);

        Transform nearestTree = null;
        float nearestDistance = Mathf.Infinity;

        foreach (GameObject tree in trees)
        {
            float distance = Vector3.Distance(transform.position, tree.transform.position);

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestTree = tree.transform;
            }
        }

        return nearestTree;
    }

    private IEnumerator MoveToChairAndJump(ChairInteraction chair)
    {
        Transform sitPoint = chair.sitPoint;

        Vector3 directionToChair = (transform.position - chair.transform.position).normalized;

        if (directionToChair == Vector3.zero)
        {
            directionToChair = -chair.transform.forward;
        }

        Vector3 approachPosition = chair.transform.position + directionToChair * stopDistanceFromChair;

        NavMeshHit navHit;

        if (!NavMesh.SamplePosition(approachPosition, out navHit, 2f, NavMesh.AllAreas))
        {
            if (!NavMesh.SamplePosition(chair.transform.position, out navHit, 2f, NavMesh.AllAreas))
            {
                Debug.LogWarning("Could not find valid NavMesh position near chair.");
                yield break;
            }
        }

        agent.enabled = true;
        agent.isStopped = false;
        agent.SetDestination(navHit.position);

        while (agent.pathPending)
        {
            yield return null;
        }

        while (agent.remainingDistance > agent.stoppingDistance + 0.05f)
        {
            yield return null;
        }

        agent.isStopped = true;
        agent.enabled = false;

        yield return StartCoroutine(JumpToPoint(sitPoint.position, sitPoint.rotation));
    }

    private IEnumerator JumpToPoint(Vector3 targetPosition, Quaternion targetRotation)
    {
        Vector3 startPosition = transform.position;
        Quaternion startRotation = transform.rotation;

        float elapsed = 0f;

        while (elapsed < jumpDuration)
        {
            elapsed += Time.deltaTime;

            float t = elapsed / jumpDuration;
            t = Mathf.Clamp01(t);

            Vector3 horizontalPosition = Vector3.Lerp(startPosition, targetPosition, t);
            float arc = Mathf.Sin(t * Mathf.PI) * jumpHeight;

            transform.position = new Vector3(
                horizontalPosition.x,
                horizontalPosition.y + arc,
                horizontalPosition.z
            );

            transform.rotation = Quaternion.Slerp(startRotation, targetRotation, t);

            yield return null;
        }

        transform.position = targetPosition;
        transform.rotation = targetRotation;
    }
}