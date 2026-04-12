using UnityEngine;

public class Drone : ControllableBody, IControllableBody
{
    public float flySpeed = 2;
    public float playerFlySpeed = 6;

    private CharacterController charController;
    private ShootingComponent shootingComponent;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        BodyStart();
        charController = GetComponent<CharacterController>();
        shootingComponent = GetComponent<ShootingComponent>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        BodyUpdate();
    }


    override public void SetMoveInput(Vector2 move)
    {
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
    }

    public override void OnUnpossessed()
    {
        base.OnUnpossessed();
    }
    public override void PressPrimary()
    {
        if (shootingComponent != null) shootingComponent.TryShoot(false, playerBrain.myCamera.transform.rotation);
    }

    override protected void Die()
    {
        Score.Instance.OnDroneKilled();
        base.Die();
    }
}
