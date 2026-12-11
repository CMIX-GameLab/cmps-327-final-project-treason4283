using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerLook : MonoBehaviour
{
    private InputAction lookAction;
    private float xRotation = 0f;
    public float camSensitivity = 1f;

    [SerializeField] public Transform playerTransform;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lookAction = InputSystem.actions.FindAction("Look");
    }

    // Update is called once per frame
    void LateUpdate()
    {
        Vector2 lookTemp = lookAction.ReadValue<Vector2>();
        Vector2 lookInput = new Vector2(lookTemp.x * camSensitivity, lookTemp.y * camSensitivity);

        xRotation -= lookInput.y;
        xRotation = Mathf.Clamp(xRotation, -100f, 90f);
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        playerTransform.Rotate(Vector3.up * lookInput.x);
    }
}
