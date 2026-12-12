using System.Collections;
using UnityEngine;

public class MeleeWeapon : MonoBehaviour
{
    //WeaponData contains all the stats about the specific weapon
    [SerializeField]
    WeaponData weaponData;
    [SerializeField]
    private GameObject hitbox;

    private bool canAttack = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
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

        //Reenables player attack after cooldown window is open
        yield return new WaitForSeconds(weaponData.cooldown - weaponData.hitboxDuration);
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
