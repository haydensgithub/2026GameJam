using System.Collections.Generic;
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
    public void PressSecondary();
    public void PressSprint(Vector2 move);
    public void ReleaseSprint();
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
    public SkinnedMeshRenderer SkinnedMesh;
    public List<MeshRenderer> Meshes = new List<MeshRenderer>();

    public int MaxHealth = 4;
    public int Health = 4;
    public int maxSecondaryCharges;
    public int cuurentSecondaryCharges;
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
    public Vector3 launchVelocity;
    public float launchStrength = 10f;
    public float launchUpwardVelocity = 6f;
    public float launchDrag = 20f;
    protected float walkSpeed;
    private CharacterController bodyCharController;
    protected PlayerBrain playerBrain;

    // Used as a switch to see if the enemybrain should control this body
    public bool FreeThinker = true;

    // Gem for credit system
    public GameObject gemPrefab;

  public void BodyStart()
    {
        bodyCharController = GetComponent<CharacterController>();
        walkSpeed = enemyWalkSpeed;
        Health = MaxHealth;
        cuurentSecondaryCharges = maxSecondaryCharges;
    }

    public void BodyUpdate()
    {
        GravityUpdate();
        if (FreeThinker) Brain.BrainUpdate();
    }

    public void GravityUpdate()
    {
        bool grounded = CheckIsGrounded();

        if (grounded && verticalVelocity.y < 0f)
        {
            verticalVelocity.y = -2f;
        }

        if (bGravityEnabled)
        {
            verticalVelocity.y += gravity * Time.deltaTime;
        }

        launchVelocity = Vector3.MoveTowards(launchVelocity, Vector3.zero, launchDrag * Time.deltaTime);

        Vector3 totalVelocity = launchVelocity + verticalVelocity;
        bodyCharController.Move(totalVelocity * Time.deltaTime);
    }

    public void TryHitBody(int Damage)
    {
        Health -= Damage;
        if (IsPossessed()) SoundManager.Instance.PlayPlayerTakeDamage();
        else SoundManager.Instance.PlayEnemyTakeDamage(transform.position);
        if (Health <= 0) Die();
        if (playerBrain) playerBrain.UpdateHealth();
    }

    virtual protected void Die()
    {
        if (FreeThinker) Destroy(gameObject);
        else if (playerBrain) playerBrain.LoseGame();
    }

    public void LaunchBody(Vector3 launchVector)
    {
        if (launchVector.sqrMagnitude < 0.0001f) return;

        Vector3 flatLaunch = launchVector;
        flatLaunch.y = 0f;

        if (flatLaunch.sqrMagnitude > 0.0001f)
        {
            flatLaunch.Normalize();
            launchVelocity += flatLaunch * launchStrength;
        }

        if (verticalVelocity.y < launchUpwardVelocity)
        {
            verticalVelocity.y = launchUpwardVelocity;
        }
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

    public bool IsPossessed()
    {
        if (playerBrain) return true;
        return false;
    }

    ///
    // Interface implementation ///
    ///
    virtual public void OnPossessed(PlayerBrain brain)
    {
        FreeThinker = false;
        walkSpeed = playerWalkSpeed;
        playerBrain = brain;
        foreach(MeshRenderer Mesh in Meshes)
        {
            Mesh.enabled = false;
        }
        if(SkinnedMesh) SkinnedMesh.enabled = false;
    }

    virtual public void OnUnpossessed()
    {
        FreeThinker = true;
        walkSpeed = enemyWalkSpeed;
        playerBrain = null;
        foreach (MeshRenderer Mesh in Meshes)
        {
            Mesh.enabled = true;
        }
        if (SkinnedMesh) SkinnedMesh.enabled = true;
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

    virtual public void PressSecondary()
    {
        throw new System.NotImplementedException();
    }

    public Transform GetCameraTarget()
    {
        throw new System.NotImplementedException();
    }

    virtual public void PressSprint(Vector2 Move)
    {
        throw new System.NotImplementedException();
    }

    virtual public void ReleaseSprint()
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
