using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5;
    public float jumpForce = 7;
    private int jumpCount = 0;
    public int maxJumps = 2;
    public float glideGravityScale = 0.5f;
    public float normalGravityScale = 2;
    public float maxFallSpeed = -2;
    public float dashSpeed = 15;
    public float dashDuration = 0.2f;
    private bool isDashing = false;
    private float dashTime;
    private float lastDashTime = -5;
    public float dashCooldown = 3;
    private Rigidbody2D rb;
    public bool isFacingRight = true;
    public bool isMovingRight = true;
    private Animator animator;
    public bool isAttacking;
    private bool isRunning;
    private readonly float attackCooldown = 1;
    private float attackTime;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = normalGravityScale;
        animator = GetComponent<Animator>();

    }

    void Update()
    {
        if (!isDashing && !isAttacking)
        {
            Move();
            Jump();
            Glide();

        }

        Dash();
        RotateTowardsMouse();

        if (Input.GetMouseButtonDown(0) && attackTime > attackCooldown)
        {
            Attack();

        }

        if (attackTime > attackCooldown)
        {
            isAttacking = false;

        }

        attackTime += Time.deltaTime;
        float velocityThreshold = 0.1f;

        if (rb.linearVelocity.y > velocityThreshold)
        {
            animator.SetBool("jump", true);
            animator.SetBool("fall", false);

        }
        else if (rb.linearVelocity.y < -velocityThreshold)
        {
            animator.SetBool("jump", false);
            animator.SetBool("fall", true);

        }
        else
        {
            animator.SetBool("jump", false);
            animator.SetBool("fall", false);

        }

    }

    private void Move()
    {
        float move = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(move * speed, rb.linearVelocity.y);

        if (Mathf.Abs(rb.linearVelocity.x) > 0.1f)
        {
            if (!isRunning)
            {
                animator.SetBool("run", true);
                isRunning = true;

            }

        }
        else
        {
            animator.SetBool("run", false);
            isRunning = false;

        }

        if (move > 0)
        {
            isMovingRight = true;
            transform.localScale = new Vector2(Mathf.Abs(transform.localScale.x), transform.localScale.y);

        }
        else if (move < 0)
        {
            isMovingRight = false;
            transform.localScale = new Vector2(-Mathf.Abs(transform.localScale.x), transform.localScale.y);

        }

        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        if ((mousePosition.x < transform.position.x && isFacingRight) || (mousePosition.x > transform.position.x && !isFacingRight))
        {

        }

    }

    private void RotateTowardsMouse()
    {
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        if (mousePosition.x > transform.position.x)
        {
            isFacingRight = true;
            transform.localScale = new Vector2(Mathf.Abs(transform.localScale.x), transform.localScale.y);

        }
        else if (mousePosition.x < transform.position.x)
        {
            isFacingRight = false;
            transform.localScale = new Vector2(-Mathf.Abs(transform.localScale.x), transform.localScale.y);

        }

    }

    private void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && jumpCount < maxJumps)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpCount++;

        }

    }

    void Glide()
    {
        if (jumpCount > 0 && rb.linearVelocity.y < 0 && Input.GetKey(KeyCode.Space))
        {
            rb.gravityScale = glideGravityScale;

            if (rb.linearVelocity.y < maxFallSpeed)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, maxFallSpeed);

            }

        }
        else
        {
            rb.gravityScale = normalGravityScale;

        }

    }

    void Dash()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift) && !isDashing && Time.time >= lastDashTime + dashCooldown)
        {
            isDashing = true;
            dashTime = dashDuration;
            lastDashTime = Time.time;
            float dashDirection = isMovingRight ? 1 : -1;
            rb.linearVelocity = new Vector2(dashDirection * dashSpeed, 0);

        }

        if (isDashing)
        {
            dashTime -= Time.deltaTime;

            if (dashTime <= 0)
            {
                isDashing = false;

            }

        }

    }

    private void Attack()
    {
        isAttacking = true;
        animator.SetTrigger("attack");
        GetComponent<AudioSource>().Play();
        attackTime = 0;

    }

    void OnCollisionEnter2D(Collision2D collision) 
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Light") || collision.gameObject.CompareTag("Dark") || collision.gameObject.CompareTag("Enemy"))
        {
            jumpCount = 0;
            rb.gravityScale = normalGravityScale;

        }

    }

}
