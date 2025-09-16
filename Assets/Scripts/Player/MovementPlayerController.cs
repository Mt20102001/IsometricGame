using TunDeThuong;
using UnityEngine;

public class MovementPlayerController : BaseController, IMovementController
{
    public override bool IsInitialized => _isInitialized;

    public Vector3 LookDirection { get; private set; }

    private bool _isInitialized;

    [SerializeField] private CharacterController charController;
    [SerializeField] private float turnSpeed;
    [SerializeField] private float moveSpeed;
    [SerializeField] private float gravity;

    public override void Initialize()
    {
        this.LookDirection = this.transform.forward;
        _isInitialized = true;
    }


    public override void CustomUpdate(float tick)
    {
        if (!_isInitialized)
            return;

        this.transform.forward = this.LookDirection;

        // gravity
        charController.Move(-this.transform.up * gravity * tick);
    }


    public void Move(Vector3 dirMovement, float tick)
    {
        if (dirMovement.sqrMagnitude > 0.001f)
        {
            Vector3 normalized = new Vector3(dirMovement.x, 0, dirMovement.z).normalized;

            LookDirection = Vector3.Slerp(LookDirection, normalized, tick * turnSpeed);
            charController.Move(normalized * moveSpeed * tick);
        }
    }


    public void Jump()
    {
        throw new System.NotImplementedException();
    }


    public void Stop()
    {
        throw new System.NotImplementedException();
    }
}
