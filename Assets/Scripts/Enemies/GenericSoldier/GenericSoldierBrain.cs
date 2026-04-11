using UnityEngine;

public class GenericSoldierBrain : EnemyBrain
{
    public float ShootingRange = 5;
    public float ScaredRange = 3;

    public float ShootCooldown = 1;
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
        base.BrainUpdate();

        // Movement
        if (DistanceToPlayer() > ShootingRange) WalkToPlayer();
        else if (DistanceToPlayer() < ScaredRange) RunFromPlayer();
        else LookAtPlayer();

        // Shooting
        ShootTimer -= Time.deltaTime;
        if(ShootTimer <= 0)
        {
            shootingComponent.TryShoot(true, Body.transform.rotation);
            ShootTimer = ShootCooldown;
        }
    }
}
