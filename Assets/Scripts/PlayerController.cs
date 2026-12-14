using UnityEngine;

public class PlayerController : MonoBehaviour
{
    Rigidbody2D rb;
    [SerializeField]
    private float moveSpeed;
    private Camera cam;
    private Vector2 mousePosition;
    //the speed the player normally moves at, so a speed boost can go back to it
    private float baseSpeed;
    private float speedBoostTimeLeft;
    [SerializeField]
    private Transform hand;
    private Animator animator;
    [SerializeField]
    private AudioSource walkAudio;


    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        cam = Camera.main;
        baseSpeed = moveSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        //count the speed boost down and go back to normal speed when it ends
        if (speedBoostTimeLeft > 0)
        {
            speedBoostTimeLeft -= Time.deltaTime;

            if (speedBoostTimeLeft <= 0)
            {
                moveSpeed = baseSpeed;
                Debug.Log("Speed boost ended");
            }
        }


        movePlayer();
        mousePosition = cam.ScreenToWorldPoint(Input.mousePosition);
        if (animator != null)
        {
            bool isMoving = rb.linearVelocity.sqrMagnitude > 0.01f;
            animator.SetBool("isMoving", isMoving);
        }

        if (walkAudio != null)
        {
            bool isMoving = rb.linearVelocity.sqrMagnitude > 0.01f;
            if (isMoving && !walkAudio.isPlaying)
            {
                walkAudio.Play();
            }
            else if (!isMoving && walkAudio.isPlaying)
            {
                walkAudio.Stop();
            }
        }
    }

    private void FixedUpdate()
    {
        directPlayer();
    }

    private void movePlayer()
    {
        float inputHorizontal = Input.GetAxisRaw("Horizontal");
        float inputVertical = Input.GetAxisRaw("Vertical");
        rb.linearVelocity = new Vector2 (inputHorizontal * moveSpeed, inputVertical * moveSpeed);
    }

    private void directPlayer()
    {
        //Default angle the player is facing
        float offset = -90;
        //X and Y lines from player to cursor
        Vector2 distance = mousePosition - rb.position;
        //Calculates angle from arc tan of lines from player to cursor while taking into account starting rotation
        float angle = Mathf.Atan2(distance.y, distance.x) * Mathf.Rad2Deg + offset;
        
        if (hand != null)
        {
            hand.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        if (animator != null && distance.sqrMagnitude > 0.001f)
        {
            Vector2 direction = distance.normalized;
            animator.SetFloat("MoveX", direction.x);
            animator.SetFloat("MoveY", direction.y);
        }

        //Rotates player direction
        //rb.rotation = angle;
    }

    //the gold crystal calls this to speed the player up for a few seconds
    public void SpeedBoost(float multiplier, float seconds)
    {
        //always multiply the normal speed so a second crystal resets the boost instead of stacking
        moveSpeed = baseSpeed * multiplier;
        speedBoostTimeLeft = seconds;
        Debug.Log("Speed boost started, speed is now " + moveSpeed);
    }
}
