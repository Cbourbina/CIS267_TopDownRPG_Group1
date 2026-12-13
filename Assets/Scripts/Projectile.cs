using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField]
    private float projectileSpeed = 10f;
    //The amount of time before the projectile is destroyed
    private float projectileDuration = 3f;

    //Damage the projectile will do
    private int projectileDamage;

    //The GameObject responsible for firing the projectile
    private GameObject projectileShooter;
    string shooterTag;

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.up * projectileSpeed * Time.deltaTime);
    }

    public void initializeProjectile(int damage, GameObject shooter)
    {
        projectileDamage = damage;
        projectileShooter = shooter;
        if (projectileShooter != null)
        {
            shooterTag = shooter.tag;
        }
        //Destroys the projectile after its duration is up
        Destroy(this.gameObject, projectileDuration);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!string.IsNullOrEmpty(shooterTag) && collision.CompareTag(shooterTag))
        {
            return;
        }

        Health health = collision.GetComponent<Health>();
        if (health != null)
        {
            health.decreaseHealth(projectileDamage);
            Destroy(this.gameObject);
        }
        else if (!collision.isTrigger)
        {
            Destroy(this.gameObject);
        }
    }
}
