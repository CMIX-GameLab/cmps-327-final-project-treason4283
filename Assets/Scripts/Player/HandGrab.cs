using UnityEngine;
using UnityEngine.InputSystem;

public class HandGrab : MonoBehaviour
{
    public float grabRange = 2f;
    public bool isGrabbing = false;
    private bool isHolding = false;
    private bool inRange = false;
    public enum Side { Left, Right }
    public Side handSide;
    private InputAction click;
    private Renderer tempRender;
    

    public float activeSpringForce = 10f;
    public float activeSpringDamper = 1f;
    private Vector3 hitPos;
    private Vector3 ogLocalPos;
    [SerializeField] public Transform playerTransform;
    private Rigidbody playerRb;
    private Rigidbody handRb;

    [SerializeField] public PlayerMovement playerMovement;

    [SerializeField] public MasterUI mui;

    void Start()
    {
        tempRender = GetComponent<Renderer>();
        ogLocalPos = transform.localPosition;

        // Setup input
        if (handSide == Side.Left)
        {
            click = InputSystem.actions.FindAction("LeftClick");
        }
        else
        {
            click = InputSystem.actions.FindAction("RightClick");
        }
        click.started += OnActionStarted;
        click.canceled += context => { isGrabbing = false; };

        // Get player's Rigidbody
        if (playerTransform != null)
            playerRb = playerTransform.GetComponent<Rigidbody>();

        // Set hand Rigidbody to kinematic if present
        handRb = GetComponent<Rigidbody>();
        if (handRb != null)
            handRb.isKinematic = true;
    }

    void Update()
    {
        Physics.Raycast(Camera.main.transform.position, transform.forward, out RaycastHit hit, grabRange);
        inRange = hit.collider != null && (hit.collider.CompareTag("Grabable") || hit.collider.CompareTag("computa")) && hit.distance <= grabRange;
    }

    void OnActionStarted(InputAction.CallbackContext context)
    {
        if (inRange && !isHolding && playerMovement.stamina > 0)
        {
            Physics.Raycast(Camera.main.transform.position, transform.forward, out RaycastHit hit, grabRange);

            if (hit.collider != null && hit.collider.CompareTag("computa"))
            {
                mui.openComputer();
            }

            isGrabbing = true;
            hitPos = hit.point; // Use the exact point looked at
        }
    }


    void FixedUpdate()
    {
        if (isGrabbing)
        {
            // Keep hand at the grabbed point
            transform.position = hitPos;
            if (playerRb != null)
            {
                Vector3 displacement = transform.position - playerTransform.position;
                float distance = displacement.magnitude;

                // Always apply spring force, but optionally clamp its magnitude
                Vector3 direction = displacement.normalized;
                Vector3 springForce = direction * (distance * activeSpringForce);

                // Optionally clamp the force
                float maxSpringForce = 0.8f * playerRb.mass * activeSpringForce; // adjust as needed
                if (springForce.magnitude > maxSpringForce)
                    springForce = springForce.normalized * maxSpringForce;

                Vector3 dampingForce = -playerRb.linearVelocity * activeSpringDamper;
                playerRb.AddForce(springForce + dampingForce, ForceMode.Force);
            }
        }
        else
        {
            // Return hand to its original local position relative to the player
            if (playerTransform != null)
                transform.localPosition = ogLocalPos;
        }
        
        if(playerMovement.stamina <= 0)
        {
            isGrabbing = false;
        }

        if(playerMovement.stamina >= 100) { tempRender.material.color = Color.green; }
        else if (playerMovement.stamina >= 80) { tempRender.material.color = Color.greenYellow; }
        else if (playerMovement.stamina >= 60) { tempRender.material.color = Color.yellow; }
        else if (playerMovement.stamina >= 40) { tempRender.material.color = Color.orange; }
        else if (playerMovement.stamina >= 20) { tempRender.material.color = Color.orangeRed; }
        else if (playerMovement.stamina <= 20) { tempRender.material.color = Color.red; }
        else if (playerMovement.stamina <= 1) { tempRender.material.color = Color.darkRed; }
    }

}
