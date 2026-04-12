using UnityEngine;
using UnityEngine.UIElements;

public class Brute : ControllableBody, IControllableBody
{
    // Dash stuff
    public float DashDistance;
    public float DashTime;
    public float DashCooldown;

    public float ShootInterval;
    private float ShootCooldown;

    private float DashTimer;
    private float DashSpeed;
    private bool CanDash;
    private bool IsDashing;
    private float DashTimeRemaining;
    private Vector3 DashDirection;
    
    private CharacterController charController;
    private ShootingComponent shootingComponent;

    // Sound stuff
    private AudioSource audioSource;
    public AudioClip footstepClip;
    public float footstepInterval = 0.5f;
    private float footstepTimer = 0f;


  // Start is called once before the first execution of Update after the MonoBehaviour is created

  private void Awake()
    {
        charController = GetComponent<CharacterController>();
        shootingComponent = GetComponent<ShootingComponent>();
    }
    void Start()
    {
        BodyStart();
        DashSpeed = DashDistance / DashTime;
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.spatialBlend = 1f;
  }

    // Update is called once per frame
    void FixedUpdate()
    {
        BodyUpdate();
        if (FreeThinker)
        {
            footstepTimer += Time.deltaTime;
            if (footstepTimer >= footstepInterval)
            {
                if (footstepClip != null) audioSource.PlayOneShot(footstepClip);
                footstepTimer = 0f;
            }
        }
        if (!CanDash)
        {
            DashCooldown -= Time.deltaTime;
            if(DashCooldown <= 0)
            {
                CanDash = true;
                DashCooldown = 0;
            }
        }
        if (IsDashing)
        {
            transform.position += DashDirection * DashSpeed * Time.deltaTime;
            DashTimeRemaining -= Time.deltaTime;
            if(DashTimeRemaining <= 0)
            {
                IsDashing = false;
            }
        }
        ShootCooldown -= Time.deltaTime;
    }


    override public void SetMoveInput(Vector2 move)
    {
        Vector3 moveVector = GetMoveDirection(move);
        charController.Move(moveVector * walkSpeed * Time.deltaTime);
    }

    override public void SetAimInput(Vector2 aim, float mouseSensitivity)
    {
        cameraYaw += aim.x * mouseSensitivity;
        cameraPitch -=aim.y * mouseSensitivity;

        cameraPitch = Mathf.Clamp(cameraPitch, -80, 80);

        transform.rotation = Quaternion.Euler(0, cameraYaw, 0);

        if(CameraLocation != null)
        {
            CameraLocation.transform.localRotation = Quaternion.Euler(cameraPitch, 0, 0);
        }
    }

    override public void PressJump()
    {
        if (CheckIsGrounded())
        {
            verticalVelocity.y = jumpStrength;
        }
        
    }

    public override void OnPossessed(PlayerBrain brain)
    {
        base.OnPossessed(brain);
    }

    public override void OnUnpossessed()
    {
        base.OnUnpossessed();
    }
    public override void PressPrimary()
    {
        if (ShootCooldown > 0) return;
        if (shootingComponent != null) shootingComponent.ShootBomb(false, playerBrain.myCamera.transform.rotation, gameObject);
        ShootCooldown = ShootInterval;
    }

    public override void PressSecondary()
    {
        if (cuurentSecondaryCharges <= 0) return;
        SoundManager.Instance.PlayBruteSecondary();
        Health += 2;
        Health = Mathf.Min(Health, MaxHealth);

        if (playerBrain) playerBrain.UpdateHealth();

        cuurentSecondaryCharges--;
        if(playerBrain) playerBrain.UpdateSecondaries();
    }

    public override void PressSprint(Vector2 Move)
    {
        if (CanDash)
        {
            DashDirection = GetMoveDirection(Move);
            IsDashing = true;
            DashTimeRemaining = DashTime;
            CanDash = false;
        }
    }

    protected override void Die()
    {
        Score.Instance.RegisterKill();
        Gem.SpawnGem(gemPrefab, transform.position, 100);
        base.Die();
  }
}
