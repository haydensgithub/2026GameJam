using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class ShootingComponent : MonoBehaviour
{
    public GameObject enemyProjectilePrefab;
    public GameObject playerProjectilePrefab;
    public GameObject rocketPrefab;
    public GameObject bombPrefab;
    public Transform firePoint;
    public Transform playerFirePoint;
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
        if (EnemyShoot) SoundManager.Instance.PlayEnemyShoot(firePoint.position);
        else SoundManager.Instance.PlayPlayerShoot();

        GameObject proj;
        Vector3 position;
        if (EnemyShoot) position = firePoint.position;
        else position = playerFirePoint.position;
        if (EnemyShoot) proj = Instantiate(enemyProjectilePrefab, position, SpecialRotation);
        else proj = Instantiate(playerProjectilePrefab, position, SpecialRotation);
        Projectile projectile = proj.GetComponent<Projectile>();

        if (projectile != null)
        {
            projectile.speed = projectileSpeed;
            projectile.Initialize(targetTag);
        }
    }

    // Spawns a rocket from the player fire point
    public void ShootRocket(Quaternion SpecialRotation)
    {
        if (rocketPrefab == null || playerFirePoint == null)
        {
            Debug.Log("ShootingComponent on " + gameObject.name + " is missing rocket or firepoint!");
            return;
        }
        SoundManager.Instance.PlayPlayerShoot();
        GameObject proj;
        Vector3 position = playerFirePoint.position;
        proj = Instantiate(rocketPrefab, position, SpecialRotation);
        Projectile projectile = proj.GetComponent<Projectile>();

        if (projectile != null)
        {
            projectile.speed = projectileSpeed;
            projectile.Initialize(targetTag);
        }
    }

    public void ShootBomb(bool EnemyShoot, Quaternion SpecialRotation, GameObject Creator)
    {
        if (bombPrefab == null || firePoint == null)
        {
            return;
        }

        if (EnemyShoot) SoundManager.Instance.PlayEnemyShootBomb(firePoint.position);
        else SoundManager.Instance.PlayEnemyShootBomb(playerFirePoint.position);

        GameObject proj;
        Vector3 position;
        if (EnemyShoot) position = firePoint.position;
        else position = playerFirePoint.position;
        if (EnemyShoot) proj = Instantiate(bombPrefab, position, SpecialRotation);
        else proj = Instantiate(bombPrefab, position, SpecialRotation);
        Projectile projectile = proj.GetComponent<Projectile>();

        if (projectile != null)
        {
            projectile.speed = projectileSpeed;
            projectile.Initialize(targetTag);

            Bomb bomb;
            if(bomb = proj.GetComponent<Bomb>()){
                bomb.creator = Creator;
            }
        }
    }
}