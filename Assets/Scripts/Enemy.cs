using UnityEngine;

public class Enemy : ControllableBody, IControllableBody
{
  public float moveSpeed = 2f;
  private Transform playerTransform;
  private bool isPossessed = false;

  private CharacterController charController;

  void Start()
  {
    BodyStart();
    charController = GetComponent<CharacterController>();
    PlayerBrain brain = FindFirstObjectByType<PlayerBrain>();
    if (brain != null) playerTransform = brain.transform;
  }

  override public void SetMoveInput(Vector2 move)
  {
    Vector3 moveVector = GetMoveDirection(move);
    charController.Move(moveVector * walkSpeed * Time.deltaTime);
  }

  void Update()
  {
    BodyUpdate();

    if (!isPossessed && playerTransform != null)
    {
      ChasePlayer();
    }
  }

  void ChasePlayer()
  {
    Vector3 direction = (playerTransform.position - transform.position).normalized;
    direction.y = 0f;
    transform.rotation = Quaternion.LookRotation(direction);

    Vector2 moveInput = new Vector2(0, 1); 
    SetMoveInput(moveInput);
  }

  public override void OnPossessed(PlayerBrain brain)
  {
    isPossessed = true;
  }

  // Find player to chase after unpossession
  public void OnUnpossessed()
  {
    isPossessed = false;
    PlayerBrain brain = FindFirstObjectByType<PlayerBrain>();
    if (brain != null) playerTransform = brain.transform;
  }
}