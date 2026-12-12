using UnityEditorInternal.Profiling.Memory.Experimental;
using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    [SerializeField]
    //This will allow any item to become the item that is picked up
    private ItemData itemData;
    private SpriteRenderer spriteRenderer;
    private bool isCollected = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = itemData.icon;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !isCollected)
        {
            isCollected = true;
            Inventory playerInventory = collision.GetComponent<Inventory>();
            playerInventory.addItem(itemData);
            Debug.Log(itemData.itemName + " has been picked up;");
            Destroy(this.gameObject);
        }
    }
}
