using UnityEngine;
using TMPro;

public class PlayerBrain : MonoBehaviour
{

    public ControllableBody firstBody;
    public CameraFollowTarget cameraTarget;
    public float mouseSensitivity = 1;
    public float possessRange = 100;

    public float DecayInterval = 4;
    public DecayBar decayBar;

    private float DecayTimer;

    public LayerMask possessLayer;
    public GameObject LossPanel;
    public TMP_Text FinalScore;
    public TMP_Text healthText;
    public TMP_Text secondaryText;
    public TMP_Text scoreText;
    public TMP_Text timerText;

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

        UpdateScore(0);
        UpdateTime(0);
        Time.timeScale = 1;

        DecayTimer = DecayInterval;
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

            if (inputActions.Player.Sprint.WasPressedThisFrame()) currentBody.PressSprint(Move);
            if (inputActions.Player.Sprint.WasReleasedThisFrame()) currentBody.ReleaseSprint();

            if (inputActions.Player.Secondary.WasPressedThisFrame()) currentBody.PressSecondary();

        }
        if (inputActions.Player.Attack.WasPressedThisFrame())
        {
            if (currentBody != null) currentBody.PressPrimary();
        }

        DecayTimer -= Time.deltaTime;
        if(DecayTimer <= 0)
        {
            if (currentBody)
            {
                currentBody.TryHitBody(1);
                UpdateHealth();
                DecayTimer = DecayInterval;
            }
        }
        if (decayBar) decayBar.UpdateBar(DecayTimer, DecayInterval);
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

            SoundManager.Instance.PlayPossess();
            PossessBody(body);
            return;
        }
        SoundManager.Instance.PlayCantPossess();
    }

    void PossessBody(ControllableBody Newbody)
    {
        if (Newbody == null) return;

        if (currentBody != null) currentBody.OnUnpossessed();

        currentBody = Newbody;
        currentBody.OnPossessed(this);

        cameraTarget.transform.SetParent(currentBody.CameraLocation.transform);
        cameraTarget.transform.localPosition = new Vector3(0, 0, 0);
        cameraTarget.transform.localRotation = new Quaternion(0, 0, 0, 0);

        UpdateHealth();
        UpdateSecondaries();
        DecayTimer = DecayInterval;
    }

    public void UpdateHealth()
    {
        healthText.text = "Health: " +currentBody.Health + "/" + currentBody.MaxHealth;
    }
    public void UpdateSecondaries()
    {
        secondaryText.text = "Charges: " + currentBody.cuurentSecondaryCharges + "/" + currentBody.maxSecondaryCharges;
    }

    public void UpdateScore(int Score)
    {
        scoreText.text = "Score: "+ Score;
    }

    public void UpdateTime(int Time)
    {
        timerText.text = "" + Time;
    }

    public void LoseGame()
    {
        SoundManager.Instance.PlayPlayerDeath();
        inputActions.Disable();
        LossPanel.gameObject.SetActive(true);
        gameObject.SetActive(false);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        FinalScore.text = scoreText.text;
        Time.timeScale = 0;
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
