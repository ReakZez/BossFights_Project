using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // Movement
    float dir = 0f;
    public float speed = 5f;
    float playerScale;
    
    public Animator anim;
    public bool isDead = false;


    private Rigidbody2D rb2d;
    private GroundCheck groundCheck;
    public LayerMask groundMask;

    void Start()
    {
        playerScale = transform.localScale.x;
        rb2d = GetComponent<Rigidbody2D>();
        groundCheck = GetComponentInChildren<GroundCheck>();
        anim = GetComponent<Animator>();


       
    }

    void Update()
    {
        HandleMovement();

        bool grounded = groundCheck.IsGrounded();
        anim.SetBool("Grounded", grounded);

        float speedX = Mathf.Abs(rb2d.linearVelocity.x); 
        anim.SetFloat("Speed", speedX / speed);
        if (anim.GetBool("Dead")) return;

    }

    // Movement and Jump
    void HandleMovement()
    {
        dir = Input.GetAxis("Horizontal") * speed;

        // Flip sprite
        if (dir < 0)
            transform.localScale = new Vector2(-playerScale, transform.localScale.y);
        else if (dir > 0)
            transform.localScale = new Vector2(playerScale, transform.localScale.y);

        // Move
        rb2d.linearVelocity = new Vector2(dir, rb2d.linearVelocity.y);
        float speedX = Mathf.Abs(rb2d.linearVelocity.x);
        anim.SetFloat("Speed", speedX);

        // Jump
        if (groundCheck.IsGrounded() && Input.GetKeyDown(KeyCode.Space))
            rb2d.AddForce(new Vector2(0, 450));
    }

 
}
