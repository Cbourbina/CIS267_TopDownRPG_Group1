using UnityEngine;

public class PlayerController : MonoBehaviour
{
    Rigidbody2D rb;
    [SerializeField]
    private float moveSpeed;
    private Camera cam;
    private Vector2 mousePosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        cam = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        movePlayer();
        mousePosition = cam.ScreenToWorldPoint(Input.mousePosition);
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
        //Rotates player direction
        rb.rotation = angle;
    }
}
