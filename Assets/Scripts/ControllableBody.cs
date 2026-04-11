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

  public CameraLocation CameraLocation;
  public float walkSpeed = 8.0f;
  public float jumpStrength = 8.0f;
  public float gravity = -9.81f;
  public bool bGravityEnabled = true;

  public LayerMask groundMask;
  public float groundCheckDistance = 0.2f;

  public Vector3 verticalVelocity;
  private CharacterController bodyCharController;

  public void BodyStart()
  {
    bodyCharController = GetComponent<CharacterController>();
  }

  public void BodyUpdate()
  {
    if (bGravityEnabled) GravityUpdate();
  }

  public void GravityUpdate()
  {
    bool Grounded = CheckIsGrounded();
    if (!Grounded)
    {
      verticalVelocity.y += gravity * Time.deltaTime;
    }
    bodyCharController.Move(verticalVelocity * Time.deltaTime);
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

  virtual public void OnPossessed(PlayerBrain brain) { }
  virtual public void OnUnpossessed() { }
  virtual public void SetMoveInput(Vector2 move) { }
  virtual public void SetAimInput(Vector2 aim, float mouseSensitivity) { }
  virtual public void PressPrimary() { }
  virtual public void PressSprint() { }
  virtual public void PressJump() { }
  virtual public void ReleaseJump() { }
  virtual public void PressCrouch() { }
  virtual public void ReleaseCrouch() { }

    public void GravityUpdate()
    {
        bool Grounded = CheckIsGrounded();
        // This should keep us glued to mild slopes or bumps instead of launching upwards
        //if (Grounded && verticalVelocity.y < 0) verticalVelocity.y = -2;

        if (!Grounded)
        {
            verticalVelocity.y += gravity * Time.deltaTime;
        }

        bodyCharController.Move(verticalVelocity * Time.deltaTime);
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
        print("on possessed called");
    }

    virtual public void OnUnpossessed()
    {
        throw new System.NotImplementedException();
    }

    virtual public void SetMoveInput(Vector2 move)
    {
        throw new System.NotImplementedException();
    }

    virtual public void SetAimInput(Vector2 aim, float mouseSensitivity)
    {
        throw new System.NotImplementedException();
    }

    public void PressPrimary()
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

    public void PressCrouch()
    {
        throw new System.NotImplementedException();
    }

    public void ReleaseCrouch()
    {
        throw new System.NotImplementedException();
    }
}
