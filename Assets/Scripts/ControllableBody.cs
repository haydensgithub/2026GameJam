using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.XR;

public interface IControllableBody
{
    public void OnPossessed(PlayerBrain brain);
    public void OnUnpossessed();
    public void SetMoveInput(Vector2 move);
    public void SetAimInput(Vector2 aim, float mouseSensitivity);
    public void PressPrimary();
    public void PressSprint();
    public void PressJump();
    public void ReleaseJump();
    public void PressCrouch();
    public void ReleaseCrouch();

    public Transform GetCameraTarget();
    public bool IsDead { get; }
}

public class ControllableBody : MonoBehaviour, IControllableBody
{
    public bool IsDead => false;
    public EnemyBrain Brain;
    public CameraLocation CameraLocation;

    public int MaxHealth = 4;
    private int Health = 4;
    public float playerWalkSpeed = 8.0f;
    public float enemyWalkSpeed = 4.0f;
    public float jumpStrength = 8.0f;
    public float gravity = -9.81f;
    public bool bGravityEnabled = true;

    // don't change in editor
    // sidenote wtf is happening with the indentation here
    public float cameraYaw;
    public float cameraPitch;

    public LayerMask groundMask;
    public float groundCheckDistance = 0.2f;

    public Vector3 verticalVelocity;
    protected float walkSpeed;
    private CharacterController bodyCharController;
    protected PlayerBrain playerBrain;

    // Used as a switch to see if the enemybrain should control this body
    public bool FreeThinker = true;

    public void BodyStart()
    {
        bodyCharController = GetComponent<CharacterController>();
        walkSpeed = enemyWalkSpeed;
        Health = MaxHealth;
    }

    public void BodyUpdate()
    {
        GravityUpdate();
        if (FreeThinker) Brain.BrainUpdate();
    }

    public void GravityUpdate()
    {
        bool Grounded = CheckIsGrounded();
        if(bGravityEnabled && !Grounded) verticalVelocity.y += gravity * Time.deltaTime;
        bodyCharController.Move(verticalVelocity * Time.deltaTime);
    }

    public void TryHitBody(int Damage)
    {
        Health -= Damage;

        if (Health <= 0) Die();
    }

    virtual protected void Die()
    {
        if (FreeThinker) Destroy(gameObject);
        else if (playerBrain) playerBrain.LoseGame();
    }

    public Vector3 GetMoveDirection(Vector2 move)
    {
        Vector3 forward = transform.forward;
        Vector3 right = transform.right;
        forward.y = 0f;
        right.y = 0f;
        forward = forward.normalized;
        right = right.normalized;
        Vector3 moveVector = (forward * move.y + right * move.x).normalized;
        return moveVector;
    }

    public bool CheckIsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, groundCheckDistance, groundMask);
    }

    ///
    // Interface implementation ///
    ///
    virtual public void OnPossessed(PlayerBrain brain)
    {
        FreeThinker = false;
        walkSpeed = playerWalkSpeed;
        playerBrain = brain;
    }

    virtual public void OnUnpossessed()
    {
        FreeThinker = true;
        walkSpeed = enemyWalkSpeed;
        playerBrain = null;
    }

    virtual public void SetMoveInput(Vector2 move)
    {
        throw new System.NotImplementedException();
    }

    virtual public void SetAimInput(Vector2 aim, float mouseSensitivity)
    {
        throw new System.NotImplementedException();
    }

    virtual public void PressPrimary()
    {
        throw new System.NotImplementedException();
    }

    public Transform GetCameraTarget()
    {
        throw new System.NotImplementedException();
    }

    public void PressSprint()
    {
        throw new System.NotImplementedException();
    }

    virtual public void PressJump()
    {
        throw new System.NotImplementedException();
    }

    public void ReleaseJump()
    {
        throw new System.NotImplementedException();
    }

    virtual public void PressCrouch()
    {
        throw new System.NotImplementedException();
    }

    virtual public void ReleaseCrouch()
    {
        throw new System.NotImplementedException();
    }
}
