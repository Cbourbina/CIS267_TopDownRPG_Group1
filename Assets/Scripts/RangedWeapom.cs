using System.Collections;
using UnityEngine;

public class RangedWeapom : MonoBehaviour, IWeapon
{
    [SerializeField]
    private bool isPlayerControlled = true;
    [SerializeField]
    private WeaponData weaponData;
    [SerializeField]
    private GameObject projectilePrefab;
    [SerializeField]
    private Transform projectileSpawnLocation;
    [SerializeField]
    private bool canAttack = true;
    private Inventory inventory;
    private AudioSource audioSource;

    private void Awake()
    {
        inventory = GetComponentInParent<Inventory>();
        audioSource = GetComponentInParent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isPlayerControlled && Input.GetMouseButtonDown(0))
        {
            tryAttack();
        }
    }

    public void tryAttack()
    {
        if (canAttack)
        {
            StartCoroutine(fireProjectile());
        }
    }

    private IEnumerator fireProjectile()
    {
        canAttack = false;

        if (audioSource != null && weaponData.attackSound != null)
        {
            audioSource.PlayOneShot(weaponData.attackSound, weaponData.volume);
        }

        GameObject projectileToFire = Instantiate(projectilePrefab, projectileSpawnLocation.position, projectileSpawnLocation.rotation);
        Projectile projectile = projectileToFire.GetComponent<Projectile>();
        
        if (projectile != null)
        {
            GameObject shooter;
            if (transform.parent != null && transform.parent.parent != null)
            {
                shooter = transform.parent.parent.gameObject;
            }
            else
            {
                shooter = transform.root.gameObject;
            }

            //powered up shots do 9999 damage so the enemy dies in one hit
            int damage = weaponData.damage;
            if (isPlayerControlled)
            {
                Health shooterHealth = shooter.GetComponent<Health>();
                if (shooterHealth != null && shooterHealth.IsPoweredUp())
                {
                    damage = 9999;
                }
            }

            projectile.initializeProjectile(damage, shooter);
        }
        
        if (inventory != null)
        {
            inventory.useDurability();
        }
        yield return new WaitForSeconds(weaponData.cooldown);
        canAttack = true;
    }
}
