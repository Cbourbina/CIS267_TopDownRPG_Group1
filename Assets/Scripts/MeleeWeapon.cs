using System.Collections;
using UnityEngine;

public class MeleeWeapon : MonoBehaviour
{
    //WeaponData contains all the stats about the specific weapon
    [SerializeField]
    WeaponData weaponData;
    [SerializeField]
    private GameObject hitbox;
    private Inventory inventory;

    private bool canAttack = true;

    private void Awake()
    {
        inventory = GetComponentInParent<Inventory>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0) && canAttack)
        {
            StartCoroutine(attack());
        }
    }

    private IEnumerator attack()
    {
        canAttack = false;
        hitbox.SetActive(true);
        //Pauses code here until hitbox duration is over
        yield return new WaitForSeconds(weaponData.hitboxDuration);

        hitbox.SetActive(false);
        if (inventory != null)
        {
            inventory.useDurability();
        }

        //Reenables player attack after cooldown window is open
        float remainingCooldown = Mathf.Max(0f, weaponData.cooldown - weaponData.hitboxDuration);
        yield return new WaitForSeconds(remainingCooldown);
        canAttack = true;
    }

    public void collisionHandler(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            collision.GetComponent<Health>().decreaseHealth(weaponData.damage);
            //Do damage
        }
    }
}
