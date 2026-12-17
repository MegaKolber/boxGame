using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;

    [Header("Normal Camera")]
    public float mouseSensitivity = 3f;
    public float distance = 4f;
    public Vector3 targetOffset = new Vector3(0f, 0.8f, 0f);

    [Header("Menu Camera")]
    public bool isGameStarted = false;
    public float menuDistance = 0.5f;
    public Vector3 menuOffset = new Vector3(0f, 0.5f, 0.5f);

    [Header("Transition")]
    public bool isTransitioning = false;
    public float transitionDuration = 1.5f;
    public float transitionSpeed = 3f;

    private float transitionTimer = 0f;
    private Vector3 transitionStartPos;
    private Quaternion transitionStartRot;

    private float yaw = 0f;
    private float pitch = 15f;

    void Start()
    {
        Quaternion rotation = Quaternion.Euler(0, target.eulerAngles.y, 0);
        Vector3 targetPosition = target.position + menuOffset;
        Vector3 menuPosition = targetPosition - (rotation * Vector3.forward * menuDistance);

        // Starts the camera farther away so it flies in without clipping
        transform.position = menuPosition - (transform.forward * 2f) + Vector3.up * 1f;
        transform.LookAt(targetPosition);
    }
    void LateUpdate()
    {
        if (!isGameStarted)
        {
            MoveToMenuCamera();
            return;
        }

        if (isTransitioning)
        {
            MoveToGameCameraSmooth();

            float distanceToTarget = Vector3.Distance(transform.position, GetGameCameraPosition());

            if (distanceToTarget < 0.05f)
            {
                isTransitioning = false;
            }

            return;
        }

        NormalGameCamera();
    }

    public void StartCameraTransition()
    {
        ResetCameraRotation();

        isGameStarted = true;
        isTransitioning = true;

        transitionTimer = 0f;
        transitionStartPos = transform.position;
        transitionStartRot = transform.rotation;
    }

    void MoveToMenuCamera()
    {
        Quaternion rotation = Quaternion.Euler(0, target.eulerAngles.y, 0);
        Vector3 targetPosition = target.position + menuOffset;
        Vector3 desiredPosition = targetPosition - (rotation * Vector3.forward * menuDistance);

        transform.position = Vector3.Lerp(transform.position, desiredPosition, Time.deltaTime * transitionSpeed);
        transform.LookAt(targetPosition);
    }

    void MoveToGameCameraSmooth()
    {
        transitionTimer += Time.deltaTime;

        float t = transitionTimer / transitionDuration;
        t = Mathf.Clamp01(t);

        Vector3 desiredPosition = GetGameCameraPosition();
        Vector3 lookTarget = target.position + targetOffset;
        Quaternion desiredRotation = Quaternion.LookRotation(lookTarget - desiredPosition);

        transform.position = Vector3.Lerp(transitionStartPos, desiredPosition, t);
        transform.rotation = Quaternion.Slerp(transitionStartRot, desiredRotation, t);

        if (t >= 1f)
        {
            isTransitioning = false;
        }
    }

    void NormalGameCamera()
    {
        yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
        pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, -5f, 75f);

        Vector3 desiredPosition = GetGameCameraPosition();

        transform.position = desiredPosition;
        transform.LookAt(target.position + targetOffset);
    }
    public void ResetCameraRotation()
    {
        yaw = target.eulerAngles.y;
        pitch = 15f;
    }

    Vector3 GetGameCameraPosition()
    {
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        Vector3 targetPosition = target.position + targetOffset;

        return targetPosition - (rotation * Vector3.forward * distance);
    }
}