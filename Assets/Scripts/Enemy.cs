using UnityEngine;

public class Enemy : ControllableBody, IControllableBody
{
  public enum EnemyType { Generic, Drone, Brute }
  public EnemyType enemyType;

  private CharacterController charController;
  private Transform playerTransform;
  private bool isPossessed = false;
  private ShootingComponent shootingComponent;

  // Type specific settings
  private float stoppingDistance;
  private float hoverHeight;

  void Start()
  {
    BodyStart();
    charController = GetComponent<CharacterController>();
    shootingComponent = GetComponent<ShootingComponent>();
    FindPlayer();
    ApplyEnemyTypeSettings();
  }

  // Sets stats and behavior values based on which enemy type is selected in the Inspector
  void ApplyEnemyTypeSettings()
  {
    switch (enemyType)
    {
      case EnemyType.Generic:
        walkSpeed = 3f;
        stoppingDistance = 10f;
        hoverHeight = 0f;
        if (shootingComponent != null)
        {
          shootingComponent.cooldown = 1.5f;
          shootingComponent.targetTag = "Player";
        }
        break;

      case EnemyType.Drone:
        walkSpeed = 4f;
        stoppingDistance = 12f;
        hoverHeight = 5f;
        if (shootingComponent != null)
        {
          shootingComponent.cooldown = 2f;
          shootingComponent.targetTag = "Player";
        }
        break;

      case EnemyType.Brute:
        walkSpeed = 2f;
        stoppingDistance = 0f;
        hoverHeight = 0f;
        break;
    }
  }

  // Each frame runs the correct behavior based on enemy type if not possessed
  void Update()
  {
    BodyUpdate();

    if (!isPossessed && playerTransform != null)
    {
      switch (enemyType)
      {
        case EnemyType.Generic:
          HandleGeneric();
          break;
        case EnemyType.Drone:
          HandleDrone();
          break;
        case EnemyType.Brute:
          HandleBrute();
          break;
      }
    }
  }

  // Generic enemy faces the player, moves toward them until within stopping distance then shoots
  void HandleGeneric()
  {
    float distance = Vector3.Distance(transform.position, playerTransform.position);
    FacePlayer();

    if (distance > stoppingDistance)
    {
      SetMoveInput(new Vector2(0, 1));
    }
   // else
   // {
      //if (shootingComponent != null) shootingComponent.TryShoot();
    //}
  }

  // Drone enemy maintains hover height, moves toward player until in range then shoots
  void HandleDrone()
  {
    float distance = Vector3.Distance(transform.position, playerTransform.position);

    Vector3 targetPosition = new Vector3(
        transform.position.x,
        hoverHeight,
        transform.position.z
    );
    transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * 2f);

    FacePlayer();

    if (distance > stoppingDistance)
    {
      SetMoveInput(new Vector2(0, 1));
    }
    //else
    //{
    //  if (shootingComponent != null) shootingComponent.TryShoot(true);
    //}
  }

  // Brute enemy always chases the player with no stopping distance
  void HandleBrute()
  {
    FacePlayer();
    SetMoveInput(new Vector2(0, 1));
  }

  // Rotates the enemy to look toward the player on the horizontal plane only
  void FacePlayer()
  {
    Vector3 direction = (playerTransform.position - transform.position).normalized;
    direction.y = 0f;
    if (direction != Vector3.zero)
    {
      transform.rotation = Quaternion.LookRotation(direction);
    }
  }

  // Moves the enemy in the direction they are facing using the CharacterController
  override public void SetMoveInput(Vector2 move)
  {
    Vector3 moveVector = GetMoveDirection(move);
    charController.Move(moveVector * walkSpeed * Time.deltaTime);
  }

  // Searches the scene for the GenericSoldier to use as the chase target
  void FindPlayer()
  {
    GenericSoldier soldier = FindFirstObjectByType<GenericSoldier>();
    if (soldier != null)
    {
      playerTransform = soldier.transform;
      Debug.Log("Enemy found player: " + playerTransform.name);
    }
    else
    {
      Debug.Log("Enemy could NOT find player!");
    }
  }

  // Called when the player possesses this enemy, disables AI behavior
  override public void OnPossessed(PlayerBrain brain)
  {
    isPossessed = true;
  }

  // Called when the player leaves this enemy, re-enables AI and re-finds the player
  override public void OnUnpossessed()
  {
    isPossessed = false;
    FindPlayer();
  }
}