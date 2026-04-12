using UnityEngine;

public class BruteBrain : EnemyBrain
{
    public float ShootingRange = 5;
    public float ScaredRange = 3;

    public float ShootCooldown = 1;

    public Animator animator;
    private float ShootTimer;
    private ShootingComponent shootingComponent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ParentStart();

        ShootTimer = ShootCooldown;
        shootingComponent = GetComponent<ShootingComponent>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public override void BrainUpdate()
    {
        print("brute brain update");
        base.BrainUpdate();

        // Movement
        if (DistanceToPlayer() > ShootingRange)
        {
            if(animator) animator.SetInteger("AnimState", 1);
            WalkToPlayer();
        }
        else if (DistanceToPlayer() < ScaredRange)
        {
            if (animator) animator.SetInteger("AnimState", 2);
            RunFromPlayer();
        }
        else
        {
            if (animator) animator.SetInteger("AnimState", 0);
            LookAtPlayer();
        }

        // Shooting
        ShootTimer -= Time.deltaTime;
        if(ShootTimer <= 0)
        {
            Vector3 direction = (Player.currentBody.transform.position - shootingComponent.firePoint.transform.position).normalized;
            Quaternion aimRotation = Quaternion.LookRotation(direction);
            aimRotation *= Quaternion.Euler(-45f, 0f, 0f);
            shootingComponent.ShootBomb(true, aimRotation, gameObject);
            ShootTimer = ShootCooldown;
        }
    }
}
