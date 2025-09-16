using UnityEngine;

namespace TunDeThuong
{
    public abstract class BaseManager : MonoBehaviour
    {
        public abstract bool IsInitialized { get; }
        public abstract void Initialize();
        public abstract void CustomUpdate(float tick);
    }


    public abstract class BaseController : MonoBehaviour
    {
        public abstract bool IsInitialized { get; }
        public abstract void Initialize();
        public abstract void CustomUpdate(float tick);
    }


    public interface IInputController
    {
        public float Horizontal { get; }
        public float Vertical { get; }
    }


    public interface IMovementController
    {
        public Vector3 LookDirection { get; }
        public void Move(Vector3 dirMovement, float tick);
        public void Jump();
        public void Stop();
    }


    public interface ICombatController
    {

    }
}