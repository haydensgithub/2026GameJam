using UnityEngine;

public class ShootingComponent : MonoBehaviour
{
  public GameObject projectilePrefab;
  public Transform firePoint;
  public float cooldown = 0.3f;
  public float projectileSpeed = 20f;
  public string targetTag;

  private float lastShotTime = 0f;

  // Called by other scripts to attempt a shot, respects cooldown
  public bool TryShoot()
  {
    if (Time.time - lastShotTime >= cooldown)
    {
      Shoot();
      lastShotTime = Time.time;
      return true;
    }
    return false;
  }

  // Spawns the projectile at the fire point and initializes it
  private void Shoot()
  {
    if (projectilePrefab == null || firePoint == null)
    {
      Debug.Log("ShootingComponent on " + gameObject.name + " is missing projectile or firepoint!");
      return;
    }

    GameObject proj = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
    Projectile projectile = proj.GetComponent<Projectile>();

    if (projectile != null)
    {
      projectile.speed = projectileSpeed;
      projectile.Initialize(targetTag);
    }
  }
}