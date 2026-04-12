using UnityEngine;

public class ShootingComponent : MonoBehaviour
{
    public GameObject enemyProjectilePrefab;
    public GameObject playerProjectilePrefab;
    public Transform firePoint;
    public float cooldown = 0.3f;
    public float projectileSpeed = 20f;
    public string targetTag;

    private float lastShotTime = 0f;

    // Called by other scripts to attempt a shot, respects cooldown
    public bool TryShoot(bool EnemyShoot, Quaternion SpecialRotation)
    {
        if (Time.time - lastShotTime >= cooldown)
        {
            Shoot(EnemyShoot, SpecialRotation);
            lastShotTime = Time.time;
            return true;
        }
        return false;
    }

    // Spawns the projectile at the fire point and initializes it
    private void Shoot(bool EnemyShoot, Quaternion SpecialRotation)
    {
        if (enemyProjectilePrefab == null || firePoint == null || playerProjectilePrefab == null)
        {
            Debug.Log("ShootingComponent on " + gameObject.name + " is missing projectile or firepoint!");
            return;
        }
        GameObject proj;
        if (EnemyShoot) proj = Instantiate(enemyProjectilePrefab, firePoint.position, SpecialRotation);
        else proj = Instantiate(playerProjectilePrefab, firePoint.position, SpecialRotation);
        Projectile projectile = proj.GetComponent<Projectile>();

        if (projectile != null)
        {
            projectile.speed = projectileSpeed;
            projectile.Initialize(targetTag);
        }
        else
        {
            print("blah blah");
        }
    }
}