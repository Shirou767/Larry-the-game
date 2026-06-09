using UnityEngine;

public class VendingMachineInteraction : InteractableObject
{
    [Header("Vending Machine Info")]
    public string machineName = "Vending Machine";

    [Header("Prices")]
    public int waterPrice = 10;
    public int colaPrice = 15;

    [Header("Item Prefabs")]
    public GameObject waterBottlePrefab;
    public GameObject colaPrefab;

    [Header("Spawn")]
    public Transform itemSpawnPoint;
    public float dropForce = 1.5f;

    [Header("Player")]
    public PlayerWallet playerWallet;

    private void Start()
    {
        interactName = machineName;

        if (playerWallet == null)
        {
            GameObject player = GameObject.Find("Player");

            if (player != null)
            {
                playerWallet = player.GetComponent<PlayerWallet>();
            }
        }
    }

    public override void Interact()
    {
        ShowVendingChoices();
    }

    private void ShowVendingChoices()
    {
        if (InteractionChoiceManager.Instance == null)
        {
            Debug.LogWarning("InteractionChoiceManager not found.");
            return;
        }

        InteractionChoiceManager.Instance.ShowChoice(
            machineName,
            "Water $" + waterPrice,
            "Cola $" + colaPrice,
            BuyWater,
            BuyCola
        );
    }

    private void BuyWater()
    {
        BuyItem(waterBottlePrefab, waterPrice, "Water Bottle");
    }

    private void BuyCola()
    {
        BuyItem(colaPrefab, colaPrice, "Cola");
    }

    private void BuyItem(GameObject itemPrefab, int price, string itemName)
    {
        if (playerWallet == null)
        {
            Debug.LogWarning("PlayerWallet not found.");
            return;
        }

        if (itemPrefab == null)
        {
            Debug.LogWarning(itemName + " prefab is missing.");
            return;
        }

        if (itemSpawnPoint == null)
        {
            Debug.LogWarning("Item Spawn Point is missing.");
            return;
        }

        if (!playerWallet.SpendMoney(price))
        {
            Debug.Log("James does not have enough money to buy " + itemName + ".");
            return;
        }

        GameObject spawnedItem = Instantiate(
            itemPrefab,
            itemSpawnPoint.position,
            itemSpawnPoint.rotation
        );

        Rigidbody rb = spawnedItem.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.useGravity = true;
            rb.isKinematic = false;
            rb.AddForce(itemSpawnPoint.forward * dropForce, ForceMode.Impulse);
        }

        Debug.Log("Bought " + itemName + " for $" + price + ".");
    }
}