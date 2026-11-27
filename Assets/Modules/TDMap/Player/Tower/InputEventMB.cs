using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class InputEventMB : MonoBehaviour
{
    [SerializeField] private InputActionReference clickAction;
    public UnityEvent onClick;

    private void OnEnable()
    {
        clickAction.action.performed += OnClick;
    }

    private void OnDisable()
    {
        clickAction.action.performed -= OnClick;
    }

    void OnClick(InputAction.CallbackContext context)
    {
        Debug.Log("OnClick");
        onClick.Invoke();
    }

}
