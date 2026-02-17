using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class KeyCombo : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputActions; 
    private InputAction anyKeyAction;

    void OnEnable()
    {
        anyKeyAction = inputActions.FindAction("KeyBoard", true);
        anyKeyAction.performed += OnAnyKeyPressed;
        anyKeyAction.Enable();
    }

    void OnDisable()
    {
        anyKeyAction.performed -= OnAnyKeyPressed;
        anyKeyAction.Disable();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnAnyKeyPressed(InputAction.CallbackContext context)
    {
        print(context.control.GetType());
        if (context.control is KeyControl keyControl)
        {
           // Key key = keyControl.keyCode.GetType();
            Debug.Log("Pressed key: " + key);
        }


    }


}
