using TunDeThuong;
using UnityEngine;

public class InputPlayerController : BaseController, IInputController
{
    public override bool IsInitialized => _isInitialized;

    public float Horizontal => _horizontal;
    public float Vertical => _vertical;


    [Range(-1, 1)] private float _horizontal = 0;
    [Range(-1, 1)] private float _vertical = 0;
    private bool _isInitialized;


    public override void Initialize()
    {
        this._horizontal = 0f;
        this._vertical = 0f;
        _isInitialized = true;
    }


    public override void CustomUpdate(float tick)
    {
        if (!_isInitialized)
            return;

        if (InputController.Instance == null)
            return;

        if (!InputController.Instance.IsInitialized)
            return;

        this._horizontal = InputController.Instance.CurrentInput.Horizontal;
        this._vertical = InputController.Instance.CurrentInput.Vertical;
    }
}
