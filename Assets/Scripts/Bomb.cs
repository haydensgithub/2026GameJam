using Mono.Cecil;
using UnityEngine;

public class Bomb : MonoBehaviour
{
    public float forwardSpeed = 10f;
    public float upwardSpeed = 6f;
    public float gravity = 20f;
    public float groundCheckDistance = 0.35f;
    public float bodyCheckRadius = 0.4f;
    public GameObject creator;
    public LayerMask groundMask;
    public LayerMask controllablebodMask;

    private Vector3 velocity;
    private bool initialized;
    private int SafteyFrames = 8;

    void Start()
    {
        velocity = transform.forward * forwardSpeed + Vector3.up * upwardSpeed;
        initialized = true;
    }

    void Update()
    {
        if (!initialized) return;

        velocity.y -= gravity * Time.deltaTime;

        Vector3 moveDelta = velocity * Time.deltaTime;
        transform.position += moveDelta;

        if (moveDelta.sqrMagnitude > 0.000001f)
        {
            transform.rotation = Quaternion.LookRotation(moveDelta.normalized);
        }

        if (CheckGroundNearby() || CheckBodyNearby())
        {
            Explode();
        }
        SafteyFrames--;
    }

    public void InitializeLob(Vector3 launchVelocity)
    {
        velocity = launchVelocity;
        initialized = true;
    }

    bool CheckGroundNearby()
    {
        return Physics.Raycast(transform.position, Vector3.down, groundCheckDistance, groundMask);
    }

    bool CheckBodyNearby()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, bodyCheckRadius, controllablebodMask);

        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i].gameObject != gameObject && hits[i].gameObject != creator)
            {
                return true;
            }
        }

        return false;
    }

    void Explode()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, 4, controllablebodMask);
        

        for (int i = 0; i < hits.Length; i++)
        {
            ControllableBody body = hits[i].GetComponentInParent<ControllableBody>();

            if (body != null)
            {
                Vector3 LaunchVector = (body.transform.position - transform.position).normalized;
                // Do something with the body
                body.TryHitBody(2);
                if (body.IsPossessed()) body.LaunchBody(LaunchVector);
            }
        }
        SoundManager.Instance.PlayBombDestroy(transform.position);
        Destroy(gameObject);
    }
}