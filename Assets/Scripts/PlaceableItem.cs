using Unity.VisualScripting;
using UnityEngine;

public class PlaceableItem : MonoBehaviour
{
    [SerializeField]
    private GameObject pickupPrefab;
    [SerializeField]
    private float placeOffset = 5f;
    private Inventory inventory;

    private void Awake()
    {
        inventory = GetComponentInParent<Inventory>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            placeItem();
        }
    }

    private void placeItem()
    {
        Vector3 spawnPosition = transform.position - (transform.up * placeOffset);

        Instantiate(pickupPrefab, spawnPosition, Quaternion.identity);

        inventory.consumeItem();
    }
}
