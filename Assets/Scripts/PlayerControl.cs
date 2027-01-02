
   using UnityEngine;
using TMPro;

public class PlayerControl : MonoBehaviour
{
    [Header("Forklift Settings")]
    public float speed = 30f;
    public float loadedSpeed = 15f; // Slower than empty, but strong enough to drive
    public float rotateSpeed = 45f;
    public float forkMoveSpeed = 0.5f;
    public float forkliftwieght;
    public float brakeForce = 25f;

    [Header("State")]
    public bool canMoveUp = true;
    public bool canMoveDown = true;
    public bool isCratePickUp;

    [Header("Components")]
    private Rigidbody rb;
    public GameObject Lift;
    public Rigidbody crateRB;
    public TextMeshProUGUI weightText;

    [Header("Crate Load Slide")]
    public Transform crate;
    public float crateSlideSpeed = 0.25f;
    public float maxForwardSlide = 0.08f;

    private float startCrateX;
    private bool crateInitialized = false;

    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (crateRB == null)
            crateRB = GameObject.Find("Crate").GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        float MoveX = Input.GetAxis("Horizontal");
        float MoveInput = Input.GetAxis("Vertical");
        bool isBraking = Input.GetKey(KeyCode.Space);

        // 1. Steering
        float turn = MoveX * rotateSpeed * Time.fixedDeltaTime;
        rb.MoveRotation(rb.rotation * Quaternion.Euler(0f, turn, 0f));

        // 2. Check if carrying crate
        bool hasCrate = crateRB != null && crateRB.transform.position.y > 0.09f;

        if (hasCrate)
        {
            forkliftwieght = rb.mass + crateRB.mass;
            if (!crateInitialized && crate != null)
            {
                startCrateX = crate.localPosition.x;
                crateInitialized = true;
            }
        }
        else
        {
            forkliftwieght = rb.mass;
            crateInitialized = false;
        }

        if (weightText != null)
            weightText.text = "Forklift Weight: " + forkliftwieght.ToString();

        // 3. Braking & Crate Slide (along local X because forward is transform.right)
        if (isBraking)
        {
            Vector3 horizontalVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

            if (horizontalVel.magnitude > 0.1f)
            {
                rb.AddForce(-horizontalVel.normalized * brakeForce, ForceMode.Acceleration);

                float forwardSpeed = transform.InverseTransformDirection(rb.linearVelocity).x;
                if (hasCrate && crate != null && forwardSpeed > 0.5f)
                {
                    Vector3 pos = crate.localPosition;
                    pos.x = Mathf.Min(pos.x + crateSlideSpeed * Time.fixedDeltaTime, startCrateX + maxForwardSlide);
                    crate.localPosition = pos;
                }
            }
            else
            {
                rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
            }
        }
        else
        {
            // 4. Driving (only when NOT braking so brake and gas don't fight)
            float currentMoveForce = hasCrate ? loadedSpeed : speed;
            rb.AddForce(transform.right * MoveInput * currentMoveForce, ForceMode.Acceleration);
        }

        // 5. Fork Lift Controls (L = Up, K = Down)
        if (Input.GetKey(KeyCode.L) && canMoveUp)
        {
            Lift.transform.Translate(Vector3.up * forkMoveSpeed * Time.fixedDeltaTime);
            SetParentGameObject();
            crateRB.isKinematic = true;
            crateRB.constraints = RigidbodyConstraints.FreezeRotation;
        }

        if (Input.GetKey(KeyCode.K) && canMoveDown)
        {
            Lift.transform.Translate(Vector3.down * forkMoveSpeed * Time.fixedDeltaTime);
            crateRB.transform.SetParent(null);
            crateRB.isKinematic = false;
        }
    }

    void SetParentGameObject()
    {
        if (crateRB.transform.parent != Lift.transform)
            crateRB.transform.SetParent(Lift.transform);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("UpperLimit"))
        {
            canMoveUp = false;
            canMoveDown = true;
        }
        else if (other.CompareTag("LowerLimit"))
        {
            canMoveUp = true;
            canMoveDown = false;
        }
    }
}

    

