using System;
using TunDeThuong;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputController : BaseManager
{
    [Serializable]
    public class ProfileInput
    {
        [Range(-1, 1)] public float Horizontal;
        [Range(-1, 1)] public float Vertical;
        [Range(0, 1)] public float Sprin;
        public bool Attack;
        public bool HoldingAttack;
        public Vector2 MousePosition;
    }

    public static InputController Instance { get; private set; }
    public override bool IsInitialized => flagInitialized;
    public ProfileInput CurrentInput { get; private set; }


    private bool flagInitialized;
    private InputSystem inputActions;


    void OnEnable()
    {
        if (inputActions != null)
            inputActions.Enable();
    }


    void OnDisable()
    {
        if (inputActions != null)
            inputActions.Disable();
    }


    public override void Initialize()
    {

        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            if (Instance != this)
            {
                Destroy(this);
            }
        }

        inputActions = new InputSystem();
        CurrentInput = new ProfileInput();
        InputsRegister();
        flagInitialized = true;
    }


    public override void CustomUpdate(float tick)
    {
        if (!flagInitialized)
            return;

        Vector2 input = inputActions.Player.Move.ReadValue<Vector2>();
        CurrentInput.Horizontal = input.x;
        CurrentInput.Vertical = input.y;
    }


    private void InputsRegister()
    {
        if (inputActions == null)
            return;

        inputActions.Enable();
        inputActions.Player.Attack.started += OnAttack;
        inputActions.Player.Attack.performed += OnAttack;
        inputActions.Player.Attack.canceled += OnAttack;
    }


    private void InputsUnregister()
    {
        if (inputActions == null)
            return;

        inputActions.Disable();
        inputActions.Player.Attack.started -= OnAttack;
        inputActions.Player.Attack.performed -= OnAttack;
        inputActions.Player.Attack.canceled -= OnAttack;
    }


    void OnDestroy()
    {
        InputsUnregister();
    }


    #region CALLBACKs

    private void OnAttack(InputAction.CallbackContext context)
    {
        switch (context.phase)
        {
            case InputActionPhase.Started:
                CurrentInput.HoldingAttack = true;
                break;
            case InputActionPhase.Canceled:
                CurrentInput.Attack = false;
                CurrentInput.HoldingAttack = false;
                break;
            case InputActionPhase.Performed:
                CurrentInput.Attack = true;
                break;
        }
    }

    #endregion
}
