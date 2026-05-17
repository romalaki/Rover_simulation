using UnityEngine;
using Zenject;

public class RoverController
{
    [Inject] private Rigidbody _rb;

    private readonly RoverSettings _settings;
    private Vector2 _inputDir;

    [Inject]
    public RoverController(RoverSettings settings)
    {
        _settings = settings;
    }

    public void Move(Vector2 input)
    {
        _inputDir = input;
    }

    public void Tick()
    {
        float forward = _inputDir.y;
        float turn    = _inputDir.x;

        _rb.transform.Rotate(0f, turn * _settings.rotationSpeed * Time.fixedDeltaTime, 0f);

        if (Mathf.Abs(forward) > 0.01f)
        {
            Vector3 moveDir = _rb.transform.forward * forward;
            _rb.MovePosition(_rb.position + moveDir * _settings.moveSpeed * Time.fixedDeltaTime);
        }
    }
}