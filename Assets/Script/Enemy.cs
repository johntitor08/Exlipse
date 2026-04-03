using UnityEngine;

public class Enemy : MonoBehaviour
{
    public Transform player;
    public Transform healthBar;
    public float moveSpeed = 2;
    public float attackRange = 5;
    public float attackCooldown = 3;
    public int maxHealth = 5;
    public int currentHealth;
    public float jumpForce = 5;
    public float jumpCooldown = 3;
    private float lastJumpTime = 0;
    private float lastAttackTime = 0;
    private Rigidbody2D rb;
    private bool isFacingRight = true;
    private Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();

    }

    void Update()
    {
        if (player == null) return;

        float distance = Mathf.Abs(transform.position.x - player.position.x);

        if (distance < attackRange && Time.time >= lastAttackTime + attackCooldown)
        {
            rb.linearVelocity = Vector2.zero;
            animator.SetBool("run", false);
            Attack();
            lastAttackTime = Time.time;

        }
        else if (distance >= attackRange)
        {
            MoveTowardsPlayer();

        }

        if (Time.time >= lastJumpTime + jumpCooldown)
        {
            Jump();
            lastJumpTime = Time.time;

        }

        if (currentHealth <= 0)
        {
            Destroy(gameObject);

        }

    }


    private void MoveTowardsPlayer()
    {
        Vector2 direction = (player.position - transform.position).normalized;
        rb.linearVelocity = new Vector2(direction.x * moveSpeed, rb.linearVelocity.y);

        if ((direction.x > 0 && !isFacingRight) || (direction.x < 0 && isFacingRight))
        {
            Flip();

        }

        animator.SetBool("run", true);

    }

    private void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

    }

    private void Flip()
    {
        isFacingRight = !isFacingRight;
        transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);

    }

    private void Attack()
    {
        animator.SetTrigger("attack");

        if (player != null)
        {
            player.GetComponent<Player>().TakeDamage(1);

        }

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            Destroy(collision.gameObject);
            currentHealth--;

        }
        else if (collision.gameObject.CompareTag("Player") && player.GetComponent<PlayerMovement>().isAttacking)
        {
            currentHealth--;
            player.GetComponent<PlayerMovement>().isAttacking = false;

        }

    }

}
