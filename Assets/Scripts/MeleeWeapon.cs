using System.Collections;
using UnityEngine;

public class MeleeWeapon : MonoBehaviour, IWeapon
{
    [SerializeField]
    private bool isPlayerControlled = true;

    //WeaponData contains all the stats about the specific weapon
    [SerializeField]
    WeaponData weaponData;
    [SerializeField]
    private GameObject hitbox;
    private Inventory inventory;

    private Animator animator;

    private bool canAttack = true;
    private float enemyAttackDelay = 1f;
    private AudioSource audioSource;

    private void Awake()
    {
        inventory = GetComponentInParent<Inventory>();
        animator = GetComponentInParent<Animator>();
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
            StartCoroutine(attack());
        }
    }

    private IEnumerator attack()
    {
        canAttack = false;

        if (!isPlayerControlled)
        {
            yield return new WaitForSeconds(enemyAttackDelay);
        }

        if (animator != null)
        {
            animator.SetTrigger("Attack");
        }

        if (audioSource != null && weaponData.attackSound != null)
        {
            audioSource.PlayOneShot(weaponData.attackSound, weaponData.volume);
        }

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
        if (isPlayerControlled)
        {
            if (collision.CompareTag("Enemy"))
            {
                //powered up means the hit kills the enemy outright
                if (GetComponentInParent<Health>().IsPoweredUp())
                {
                    collision.GetComponent<Health>().Kill();
                }
                else
                {
                    collision.GetComponent<Health>().decreaseHealth(weaponData.damage);
                }
            }
        }
        else
        {
            if (collision.CompareTag("Player"))
            {
                collision.GetComponent<Health>().decreaseHealth(weaponData.damage);
            }
        }

    }
}
