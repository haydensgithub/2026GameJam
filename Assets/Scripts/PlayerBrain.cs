using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class PlayerBrain : MonoBehaviour
{

    public ControllableBody firstBody;
    public CameraFollowTarget cameraTarget;
    public float mouseSensitivity = 1;


    private InputSystem_Actions inputActions;
    private ControllableBody currentBody;
    private void Awake()
    {
        inputActions = new InputSystem_Actions();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inputActions.Enable();
        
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
            if (inputActions.Player.Jump.WasPressedThisFrame()) currentBody.PressJump();
        }
        if (inputActions.Player.Attack.WasPressedThisFrame())
        {
          if (currentBody != null) currentBody.PressPrimary();
        }
  }

    void PossessBody(ControllableBody Newbody)
    {
        if (Newbody == null) return;

        if (currentBody != null) currentBody.OnUnpossessed();

        currentBody = Newbody;
        currentBody.OnPossessed(this);

        cameraTarget.transform.SetParent(currentBody.CameraLocation.transform);
    }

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
