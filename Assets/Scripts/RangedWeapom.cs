using System.Collections;
using UnityEngine;

public class RangedWeapom : MonoBehaviour
{
    [SerializeField]
    private WeaponData weaponData;
    [SerializeField]
    private GameObject projectilePrefab;
    [SerializeField]
    private Transform projectileSpawnLocation;
    [SerializeField]
    private bool canAttack = true;
    private Inventory inventory;

    private void Awake()
    {
        inventory = GetComponentInParent<Inventory>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0) && canAttack)
        {
            StartCoroutine(fireProjectile());
        }
    }

    private IEnumerator fireProjectile()
    {
        canAttack = false;
        GameObject projectileToFire = Instantiate(projectilePrefab, projectileSpawnLocation.position, projectileSpawnLocation.rotation);
        projectileToFire.GetComponent<Projectile>().initializeProjectile(weaponData.damage, transform.root.gameObject);
        if (inventory != null)
        {
            inventory.useDurability();
        }
        yield return new WaitForSeconds(weaponData.cooldown);
        canAttack = true;
    }
}
