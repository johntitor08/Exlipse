using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;
    public int damage = 5;
    public HealthBar healthBar;
    public bool isFacingRight = true;
    public bool isMovingRight = true;

    void Start()
    {
        currentHealth = maxHealth;
        healthBar.SetMaxHealth(maxHealth);

    }

    public void TakeDamage(int damage)
    {
        healthBar.GetComponent<HealthBar>().TakeDamage(damage);

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("EnemyBullet"))
        {
            Destroy(collision.gameObject);
            healthBar.GetComponent<HealthBar>().TakeDamage(damage);

        }
        else if (collision.gameObject.CompareTag("Enemy") && !GetComponent<PlayerMovement>().isAttacking)
        {
            healthBar.GetComponent<HealthBar>().TakeDamage(damage);
            GetComponent<PlayerMovement>().isAttacking = true;

        }

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("TP"))
        {
            SceneManager.LoadScene(2);

        }
        else if (collision.gameObject.CompareTag("Spawner"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        }

    }

}
