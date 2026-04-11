using UnityEngine;

public class DroneBrain : EnemyBrain
{
    public float ShootingRange = 5;
    public float ScaredRange = 3;
    public float HoverFloor = 4;
    public float HoverCeiling = 6;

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
        print("test");

        // Movement
        if (DistanceToPlayer() > ShootingRange) WalkToPlayer();
        else if (DistanceToPlayer() < ScaredRange) RunFromPlayer();
        else LookAtPlayer();

        if (DistanceToGround() < HoverFloor) Body.verticalVelocity = transform.up;
        else if (DistanceToGround() > HoverCeiling) Body.verticalVelocity = transform.up;
        else Body.verticalVelocity = new Vector3(0f, 0f, 0f);
        print(DistanceToGround());

        // Shooting
        ShootTimer -= Time.deltaTime;
        if (ShootTimer <= 0)
        {
            shootingComponent.TryShoot(true, Body.transform.rotation);
            ShootTimer = ShootCooldown;
        }
    }
}
