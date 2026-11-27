using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Collider))]
public class ColliderToUI : MonoBehaviour
{
    [SerializeField] private InputActionReference point;
    [SerializeField] public UnityEvent onMouseRayHitSuccess;
    [SerializeField] public UnityEvent onMouseRayHitFail;
    [SerializeField] public bool isPierceAllColliders = true;
    [SerializeField] private new Camera camera;
    private new Collider collider;

    private void Awake()
    {
        if(camera == null) { camera = Camera.main; }
        collider = GetComponent<Collider>();
    }

    public void SendMouseRay()
    {
        Ray ray = camera.ScreenPointToRay(point.action.ReadValue<Vector2>());
        RaycastHit[] hits;
        
        if (!isPierceAllColliders)
        {
            hits = new RaycastHit[1];
            Physics.Raycast(ray, out hits[0]);
        }
        else
        {
            hits = Physics.RaycastAll(ray);
        }

        if (IsCurrentColliderHit(hits))
        {
            onMouseRayHitSuccess.Invoke();
        }
        else
        {
            onMouseRayHitFail.Invoke();
        }
    }

    private bool IsCurrentColliderHit(RaycastHit[] hitArr)
    {
        foreach (RaycastHit hit in hitArr)
        {
            if (hit.collider.Equals(collider))
            {
                return true;
            }
        }
        return false;
    }

    private void OnEnable()
    {
        point.action.Enable();
    }

    private void OnDisable()
    {
        point.action.Disable();
    }
}
