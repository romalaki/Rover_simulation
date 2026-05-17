using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Zenject;

public class InputSystem : MonoBehaviour
{
    [Inject] private RoverController _controll;

    private InputSys _input;

    private void Awake()
    {
        _input = new InputSys();
        _input.Enable();
    }

    private void Update()
    {
        var inputDir = _input.Rover.Movement.ReadValue<Vector2>();
        _controll.Move(inputDir);
    }

    private void OnEnable()
    {
        _input.Rover.Restart.performed += Restart;
    }
    
    private void OnDisable()
    {
        _input.Rover.Restart.performed -= Restart;
    }

    public void Restart(InputAction.CallbackContext ctx)
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void FixedUpdate()
    {
        _controll.Tick();
    }

    private void OnDestroy()
    {
        _input.Disable();
    }
}