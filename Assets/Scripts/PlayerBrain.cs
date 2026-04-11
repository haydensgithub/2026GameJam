using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class PlayerBrain : MonoBehaviour
{

    public ControllableBody firstBody;
    public CameraFollowTarget cameraTarget;
    public float mouseSensitivity = 1;
    public float possessRange = 100;
    public LayerMask possessLayer;
    public GameObject LossPanel;

    private InputSystem_Actions inputActions;
    public ControllableBody currentBody;
    public Camera myCamera;

    private void Awake()
    {
        inputActions = new InputSystem_Actions();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        inputActions.Enable();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Call the possessed function if we start with a body
        if (firstBody != null) PossessBody(firstBody);
    }

    // Update is called once per frame
    void Update()
    {
        //CurrentBody.SetMoveInput(moveInput);
        Vector2 Look = GetBrainLook();
        Vector2 Move = GetBrainMove();

        if (currentBody)
        {
            currentBody.SetMoveInput(Move);
            currentBody.SetAimInput(Look, mouseSensitivity);
            if (inputActions.Player.BodyHop.WasPressedThisFrame()) TryBodyHop();
            if (inputActions.Player.Jump.WasPressedThisFrame()) currentBody.PressJump();
            if (inputActions.Player.Jump.IsPressed()) currentBody.PressJump();
            if (inputActions.Player.Crouch.IsPressed()) currentBody.PressCrouch();
        }
        if (inputActions.Player.Attack.WasPressedThisFrame())
        {
          if (currentBody != null) currentBody.PressPrimary();
        }
  }

    // Gameplay actions
    void TryBodyHop()
    {
        Ray ray = new Ray(myCamera.transform.position, myCamera.transform.forward);

        RaycastHit[] hits = Physics.RaycastAll(ray, possessRange, possessLayer);

        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        foreach (var hit in hits)
        {
            ControllableBody body = hit.collider.GetComponentInParent<ControllableBody>();

            if (body == null)
                continue;

            if (body == currentBody)
                continue;

            PossessBody(body);
            return;
        }
    }
    void PossessBody(ControllableBody Newbody)
    {
        if (Newbody == null) return;

        if (currentBody != null) currentBody.OnUnpossessed();

        currentBody = Newbody;
        currentBody.OnPossessed(this);

        cameraTarget.transform.SetParent(currentBody.CameraLocation.transform);
        cameraTarget.transform.localPosition = new Vector3(0, 0, 0);
        cameraTarget.transform.localRotation = new Quaternion(0,0,0,0);
    }

    public void LoseGame()
    {
        inputActions.Disable();
        LossPanel.gameObject.SetActive(true);
        gameObject.SetActive(false);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Base input handling
    Vector2 GetBrainLook()
    {
        Vector2 MouseLook = inputActions.Player.Look.ReadValue<Vector2>();
        return MouseLook;
    }

    Vector2 GetBrainMove()
    {
        Vector2 Move = inputActions.Player.Move.ReadValue<Vector2>();
        return Move;
    }
}
