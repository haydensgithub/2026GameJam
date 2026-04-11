using UnityEngine;

public class Projectile : MonoBehaviour
{
  public float speed = 20f;
  public float lifetime = 5f;
    public int Damage = 1;
    public bool EnemyProjectile = true;
  private string targetTag;

  // Sets which tag this projectile can hit, called when projectile is spawned
  public void Initialize(string tag)
  {
    targetTag = tag;
    Destroy(gameObject, lifetime);
  }

  // Moves the projectile forward every frame
  void Update()
  {
    transform.Translate(Vector3.forward * speed * Time.deltaTime);
  }

  // On collision checks if the hit object has the correct tag then logs hit and destroys
  void OnTriggerEnter(Collider other)
  {
        ControllableBody body;
        if(body = other.gameObject.GetComponent<ControllableBody>())
        {
            // Case for enemy hitting a player
            if(!body.FreeThinker && EnemyProjectile)
            {
                body.TryHitBody(Damage);
                Destroy(gameObject);
            }
            // Case for player hitting an enemy
            else if(body.FreeThinker && !EnemyProjectile)
            {
                body.TryHitBody(Damage);
                Destroy(gameObject);
            }
        }
  }
}