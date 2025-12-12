using UnityEngine;

public class RTSCameraController : MonoBehaviour
{
  
    public float zoomSpeed = 10f;
    public float minZoom = 10f;
    public float maxZoom = 100f;

   
    public float moveSpeed = 50f;

    
    public float rotationSpeed = 100f;

  
    public float panSpeed = 1f;

    private Camera cam;
    private Vector3 targetPosition;
    private float targetZoom;
    private Quaternion targetRotation;

    private Vector3 lastMousePosition;

    void Start()
    {
        cam = Camera.main;
        if (!cam.orthographic)
        {
            cam.orthographic = true;
        }

        targetPosition = transform.position;
        targetZoom = cam.orthographicSize;
        targetRotation = transform.rotation;
    }

    void Update()
    {
        HandleKeyboardMovement();
        HandleZoom();
        HandleRotation();
        HandleMousePan();

        
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * 10f);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * 10f);
        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetZoom, Time.deltaTime * 10f);
    }

    void HandleKeyboardMovement()
    {
        Vector3 direction = Vector3.zero;

        if (Input.GetKey(KeyCode.W)) direction += transform.forward;
        if (Input.GetKey(KeyCode.S)) direction -= transform.forward;
        if (Input.GetKey(KeyCode.D)) direction += transform.right;
        if (Input.GetKey(KeyCode.A)) direction -= transform.right;

        direction.y = 0f;
        targetPosition += direction.normalized * moveSpeed * Time.deltaTime;
    }

    void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.01f)
        {
            targetZoom -= scroll * zoomSpeed;
            targetZoom = Mathf.Clamp(targetZoom, minZoom, maxZoom);
        }
    }

    void HandleRotation()
    {
        if (Input.GetMouseButton(1))
        {
            float mouseX = Input.GetAxis("Mouse X");
            targetRotation *= Quaternion.Euler(0f, mouseX * rotationSpeed * Time.deltaTime, 0f);
        }
    }

    void HandleMousePan()
    {
        if (Input.GetMouseButtonDown(2))
        {
            lastMousePosition = Input.mousePosition;
        }

        if (Input.GetMouseButton(2))
        {
            Vector3 delta = Input.mousePosition - lastMousePosition;

            
            Vector3 right = -transform.right * delta.x * panSpeed * Time.deltaTime;
            Vector3 forward = -transform.forward * delta.y * panSpeed * Time.deltaTime;
            forward.y = 0f;
            right.y = 0f;

            targetPosition += right + forward;

            lastMousePosition = Input.mousePosition;
        }
    }
}
