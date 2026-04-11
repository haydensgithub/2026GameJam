using UnityEngine;

public class Projectile : MonoBehaviour
{
  public float speed = 20f;
  public float lifetime = 5f;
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
    if (other.CompareTag(targetTag))
    {
      Debug.Log("Projectile hit " + other.name);
      Destroy(gameObject);
      return;
    }

    // Destroy on hitting anything that isnt another projectile
    if (!other.CompareTag("Projectile"))
    {
      Destroy(gameObject);
    }
  }
}