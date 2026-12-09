using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputController : MonoBehaviour
{
    public event Action ScanAsked;

    private PlayerInput _input;

    private void Awake()
    {
        _input = new PlayerInput();
    }

    private void OnEnable()
    {
        _input.Enable();
        _input.Player.Scan.performed += OnScan;
    }

    private void OnDisable()
    {
        _input.Disable();
        _input.Player.Scan.performed -= OnScan;
    }

    private void OnScan(InputAction.CallbackContext _) 
        => ScanAsked?.Invoke();
}
