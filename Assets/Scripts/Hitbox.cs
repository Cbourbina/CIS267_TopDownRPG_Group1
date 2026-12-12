using UnityEngine;

public class Hitbox : MonoBehaviour
{
    private MeleeWeapon weapon;

    //Sets the script to the actual weapons script as soon as this game object is spawned
    private void Awake()
    {
        weapon = GetComponentInParent<MeleeWeapon>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //Passes collision to parent
    private void OnTriggerEnter2D(Collider2D collision)
    {
        weapon.collisionHandler(collision);
    }
}
