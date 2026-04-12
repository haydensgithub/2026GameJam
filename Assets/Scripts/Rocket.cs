using Unity.VisualScripting;
using UnityEngine;

public class Rocket : MonoBehaviour
{
    public float speed = 20f;
    public float lifetime = 5f;
    public int Damage = 1;
    public float groundCheckDistance = 1;
    public float explosionRadius = 3;
    public LayerMask bodyMask;
    public LayerMask groundMask;

    // Sets which tag this projectile can hit, called when projectile is spawned
    public void Start()
    {
        print("rocket start");
    }

    // Moves the projectile forward every frame
    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
        //if (Physics.Raycast(transform.position, transform.forward, groundCheckDistance, groundMask)) Explode();
    }

    void OnTriggerEnter(Collider other)
    {
        Explode();
    }
    
    private void Explode()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, explosionRadius, bodyMask);

        for (int i = 0; i < hits.Length; i++)
        {
            ControllableBody body = hits[i].GetComponentInParent<ControllableBody>();

            if (body != null)
            {
                Vector3 LaunchVector = (body.transform.position - transform.position).normalized;
                // Do something with the body
                body.TryHitBody(Damage);
                if (body.IsPossessed()) body.LaunchBody(LaunchVector);
            }
        }

        Destroy(gameObject);
    }
}