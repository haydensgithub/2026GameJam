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

        // Movement
        if (DistanceToPlayer() > ShootingRange) WalkToPlayer();
        else if (DistanceToPlayer() < ScaredRange) RunFromPlayer();
        else LookAtPlayer();

        if (DistanceAbovePlayer() < HoverFloor) Body.verticalVelocity = transform.up;
        else if (DistanceAbovePlayer() > HoverCeiling) Body.verticalVelocity = -transform.up;
        else Body.verticalVelocity = new Vector3(0f, 0f, 0f);

        // Shooting
        ShootTimer -= Time.deltaTime;
        if (ShootTimer <= 0)
        {
            Vector3 direction = (Player.currentBody.transform.position - shootingComponent.firePoint.transform.position).normalized;
            Quaternion aimRotation = Quaternion.LookRotation(direction);
            shootingComponent.TryShoot(true, aimRotation);
            ShootTimer = ShootCooldown;
        }
    }
}
