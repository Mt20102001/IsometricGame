using TunDeThuong;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private IInputController inputController;
    private IMovementController movementController;
    private ICombatController combatController;
    private BaseController[] controllers;
    private bool _isInitialized;

    void Start()
    {
        controllers = GetComponents<BaseController>();

        if (controllers != null && controllers.Length > 0)
        {
            foreach (var controller in controllers)
            {
                controller.Initialize();
            }
        }

        inputController = GetComponent<IInputController>();
        movementController = GetComponent<IMovementController>();
        combatController = GetComponent<ICombatController>();

        _isInitialized = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (!_isInitialized)
            return;

        if (controllers != null && controllers.Length > 0)
        {
            foreach (var controller in controllers)
            {
                controller.CustomUpdate(Time.deltaTime);
            }
        }

        if (inputController == null)
        {
            Debug.LogError("inputController player is NULL.");
            return;
        }

        if (movementController == null)
        {
            Debug.LogError("movementController player is NULL.");
            return;
        }

        if (combatController == null)
        {
            Debug.LogError("combatController player is NULL.");
            return;
        }

        Vector3 camForward = Camera.main.transform.forward;
        Vector3 camRight = Camera.main.transform.right;

        camForward.y = 0f;
        camRight.y = 0f;

        camForward.Normalize();
        camRight.Normalize();

        Vector3 moveDirection = (camForward * inputController.Vertical +
                                 camRight * inputController.Horizontal).normalized;

        movementController.Move(moveDirection, Time.deltaTime);
    }
}
