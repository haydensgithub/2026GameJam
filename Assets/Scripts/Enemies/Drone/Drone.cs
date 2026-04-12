using UnityEngine;

public class Drone : ControllableBody, IControllableBody
{
    public float flySpeed = 2;
    public float playerFlySpeed = 6;

    // Ramming
    public float RammingTime;
    public float RammingDistance;
    public float RammingCooldownMax;
    public LayerMask bodyMask;

    public float RammingCooldown;
    private float RammingSpeed;
    private float RammingTimeRemaining;
    private bool CanRam = true;
    private bool IsRamming;
    private Vector3 RammingDirection;


    private CharacterController charController;
    private ShootingComponent shootingComponent;

    private AudioSource audioSource;
    public AudioClip humClip;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        BodyStart();
        charController = GetComponent<CharacterController>();
        shootingComponent = GetComponent<ShootingComponent>();
        RammingSpeed = RammingDistance / RammingTime;
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.spatialBlend = 1f;
        audioSource.clip = humClip;
        audioSource.loop = true;
        audioSource.Play();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        BodyUpdate();

        if (!CanRam)
        {
            RammingCooldown -= Time.deltaTime;
            if(RammingCooldown <= 0)
            {
                CanRam = true;
            }
        }

        if (IsRamming)
        {
            RammingTimeRemaining -= Time.deltaTime;
            transform.position += RammingDirection * RammingSpeed * Time.deltaTime;
            RamUpdate();
            if(RammingTimeRemaining <= 0)
            {
                IsRamming = false;
                RammingCooldown = RammingCooldownMax;
            }
        }
    }

    // This isn't great coding practice but I cannot for the life of me get this to work through collisions
    void RamUpdate()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, 2, bodyMask);

        for (int i = 0; i < hits.Length; i++)
        {
            ControllableBody body = hits[i].GetComponentInParent<ControllableBody>();

            if (body != null)
            {
                // Do something with the body
                if(!body.IsPossessed()) body.TryHitBody(2);
            }
        }
    }


    override public void SetMoveInput(Vector2 move)
    {
        if (IsRamming) return;
        Vector3 moveVector = GetMoveDirection(move);
        charController.Move(moveVector * walkSpeed * Time.deltaTime);
    }

    override public void SetAimInput(Vector2 aim, float mouseSensitivity)
    {
        cameraYaw += aim.x * mouseSensitivity;
        cameraPitch -= aim.y * mouseSensitivity;

        cameraPitch = Mathf.Clamp(cameraPitch, -80, 80);

        transform.rotation = Quaternion.Euler(0, cameraYaw, 0);

        if (CameraLocation != null)
        {
            CameraLocation.transform.localRotation = Quaternion.Euler(cameraPitch, 0, 0);
        }
    }

    override public void PressJump()
    {
        float tempFlySpeed;
        if (FreeThinker) tempFlySpeed = flySpeed;
        else tempFlySpeed = playerFlySpeed;
        charController.Move(transform.up * Time.deltaTime * tempFlySpeed);
    }

    override public void PressCrouch()
    {
        float tempFlySpeed;
        if (FreeThinker) tempFlySpeed = flySpeed;
        else tempFlySpeed = playerFlySpeed;
        charController.Move(-transform.up * Time.deltaTime * tempFlySpeed);
    }

    public override void OnPossessed(PlayerBrain brain)
    {
        base.OnPossessed(brain);
        verticalVelocity = new Vector3(0, 0, 0);
        if (audioSource != null) audioSource.Stop();
    }

    public override void OnUnpossessed()
    {
        base.OnUnpossessed();
        if (audioSource != null) audioSource.Play();
    }
    public override void PressPrimary()
    {
        if (shootingComponent != null) shootingComponent.TryShoot(false, playerBrain.myCamera.transform.rotation);
    }

    public override void PressSprint(Vector2 Move)
    {
        flySpeed *= 2;
        walkSpeed *= 2;
    }

    public override void ReleaseSprint()
    {
        flySpeed /= 2;
        walkSpeed /= 2;
    }

    public override void PressSecondary()
    {
        if (cuurentSecondaryCharges <= 0) return;
        SoundManager.Instance.PlayDroneSecondary(transform.position);
        IsRamming = true;
        RammingDirection = transform.forward;
        RammingTimeRemaining = RammingTime;
        CanRam = false;


        cuurentSecondaryCharges--;
        if (playerBrain) playerBrain.UpdateSecondaries();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Controllablebod")) {
            ControllableBody body = collision.gameObject.GetComponent<ControllableBody>();
            if (body) body.TryHitBody(2);
        }
    }
    void OnTriggerEnter(Collider other)
    {
        ControllableBody body = other.GetComponentInParent<ControllableBody>();
        if (body != null)
        {
            body.TryHitBody(2);
        }
    }

    override protected void Die()
    {
        Score.Instance.RegisterKill();
        Gem.SpawnGem(gemPrefab, transform.position, 70);
        base.Die();
  }
}
