using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Lane Navigation Setup")]
    public int currentLane = 1; // 0 = Left, 1 = Center, 2 = Right
    public float laneWidth = 3.0f;
    public float laneSwitchSpeed = 10f;

    [Header("3D Physics & Movement Vectors")]
    public float jumpForce = 8.0f;
    public float gravityMultiplier = 2.5f;
    
    [Header("Safety Dead-Zone Height")]
    public float fallDeathThreshold = -5.0f; 

    private Rigidbody rb;
    private bool isGrounded;
    private float targetXPosition;
    private bool hasCrashed = false; // 🚨 LOCAL CRASH STATE ANCHOR

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        targetXPosition = 0f;
    }

    private void Update()
    {
        // 🚨 CRITICAL FIX: If marked dead or crashed, freeze physics forces and drop loop execution
       if (hasCrashed || (GameManager.instance != null && !GameManager.instance.isAlive))
        {
            // If it's already kinematic, don't try setting linearVelocity!
            if (rb != null && !rb.isKinematic)
            {
                rb.linearVelocity = Vector3.zero;
            }
            return;
        }

        // Void Falling Loss Lifecycle Check
        if (transform.position.y < fallDeathThreshold)
        {
            if (GameManager.instance != null && GameManager.instance.isAlive)
            {
                if (AudioManager.instance != null && AudioManager.instance.voidFallSFX != null)
                {
                    AudioManager.instance.PlaySFX(AudioManager.instance.voidFallSFX);
                }
                GameManager.instance.PlayerDied();
            }
            return;
        }

        // Lane Switching Input Handling
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
        {
            if (currentLane > 0) currentLane--;
        }
        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            if (currentLane < 2) currentLane++;
        }

        targetXPosition = (currentLane - 1) * laneWidth;

        Vector3 position = transform.position;
        position.x = Mathf.Lerp(position.x, targetXPosition, Time.deltaTime * laneSwitchSpeed);
        transform.position = position;

        // Jump Input Handler
        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow)) && isGrounded)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
            isGrounded = false;
        }
    }

    private void FixedUpdate()
    {
        // Guard checklist: Don't pull down a crashed character mesh
        if (hasCrashed || (GameManager.instance != null && !GameManager.instance.isAlive)) return;

        if (rb.linearVelocity.y < 0)
        {
            rb.linearVelocity += Vector3.up * Physics.gravity.y * (gravityMultiplier - 1) * Time.fixedDeltaTime;
        }
    }

    // 🚨 PUBLIC HELPER METHOD: Called instantly by collision triggers
    public void FreezeOnCrash()
    {
        hasCrashed = true;
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.useGravity = false; // Turn off engine gravity entirely
            rb.isKinematic = true;  // Lock component transforms completely in place
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
}