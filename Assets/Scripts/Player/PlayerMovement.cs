using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private InputAction moveAction;
    private InputAction jumpAction;
    private Rigidbody rb;

    public float stamina = 120f;

    public float moveMult = 10f;
    public float jumpMult = 1f;
    public float maxSpeed = 10f;

    private HandGrab[] handGrabs;
    private bool jumpQueued = false;

    private Transform cameraTransform;
    public float groundCheckDistance = 1.1f;

    [SerializeField] public MasterUI mui;
    [SerializeField] public MasterAudio maud;
    [SerializeField] public AudioSource gruntPlayer;
    private AudioSource[] grunts;

    private PhysicsMaterial playerMat;
    public Transform storePos;

    public bool scored = false;
    public bool isRunning = false;

    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");
        rb = GetComponent<Rigidbody>();
        cameraTransform = Camera.main.transform;

        playerMat = GetComponent<Collider>().material;
        handGrabs = GetComponentsInChildren<HandGrab>();

        if (jumpAction != null)
            jumpAction.performed += OnJump;

        grunts = gruntPlayer.GetComponents<AudioSource>();
    }

    private void OnDestroy()
    {
        if (jumpAction != null)
            jumpAction.performed -= OnJump;
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        jumpQueued = true;
    }

    private void FixedUpdate()
    {
        if(!isRunning) { stamina = 120f; }

        if(!scored && stamina <= 0) {
            scored = true;
            mui.addPoints((int)(transform.position.y / 10f));
            transform.position = storePos.position;
            maud.inStore = true;
            isRunning = false;
        }

        Vector2 moveTemp = moveAction.ReadValue<Vector2>();
        Vector3 moveInput;

        bool isAnyHandGrabbing = false;
        foreach (var hand in handGrabs)
        {
            if (hand != null && hand.isGrabbing)
            {
                isAnyHandGrabbing = true;
                break;
            }
        }
        
        bool grounded = IsGrounded();
        bool skipClamp = !grounded && !isAnyHandGrabbing;
        if (grounded) { playerMat.staticFriction = 0.2f; playerMat.dynamicFriction = 0.2f; }
        else { playerMat.staticFriction = 0; playerMat.dynamicFriction = 0; }

        if (isAnyHandGrabbing)
        {
            moveInput = (transform.right * moveTemp.x + transform.up * moveTemp.y) * moveMult;
            stamina -= Time.deltaTime;
        }
        else if (!grounded)
        {
            moveInput = (transform.right * moveTemp.x + transform.forward * moveTemp.y) * (moveMult * 0.2f);
        }
        else
        {
            moveInput = (transform.right * moveTemp.x + transform.forward * moveTemp.y) * moveMult;
        }

        rb.AddForce(moveInput);
        if (!skipClamp)
        {
            rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, maxSpeed);
        }

        if (jumpQueued && stamina > 0)
        {
            jumpQueued = false;
            if (isAnyHandGrabbing)
            {
                if (cameraTransform != null)
                {
                    rb.AddForce(cameraTransform.forward.normalized * jumpMult, ForceMode.Impulse);
                }
                foreach (var hand in handGrabs) { if (hand != null) hand.isGrabbing = false; }
                int rand = Random.Range(0, 10);
                grunts[rand].Play();
                stamina -= 5f;
            }
            else if (grounded)
            {
                rb.AddForce(Vector3.up * jumpMult, ForceMode.Impulse);
                int rand = Random.Range(0, 10);
                grunts[rand].Play();
                stamina -= 5f;
            }
        }
    }

    private bool IsGrounded()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, Vector3.down, out hit, groundCheckDistance + 0.1f))
        { return true; }
        return false;
    }
}
