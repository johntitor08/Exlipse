using UnityEngine;

public class ThrowObject : MonoBehaviour
{
    public float throwForce = 10;
    public GameObject projectilePrefab;
    public Transform throwPoint;
    private readonly float throwCooldown = 1;
    private float throwTimer = 0;
    private Camera mainCamera;
    public GameObject player;
    public string aggressor;

    void Start()
    {
        throwTimer = throwCooldown;
        mainCamera = Camera.main;

    }

    void Update()
    {
        throwTimer += Time.deltaTime;

        if (gameObject.CompareTag("Enemy") && throwTimer >= throwCooldown)
        {
            ThrowAtPlayer();
            throwTimer = 0f;

        }

        if (Input.GetKeyDown(KeyCode.F) && throwTimer >= throwCooldown && gameObject.CompareTag("Player"))
        {
            Throw();
            throwTimer = 0f;

        }

    }

    private void Throw()
    {
        GameObject projectile = Instantiate(projectilePrefab, throwPoint.position, Quaternion.identity);
        Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();
        Vector3 mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0f;
        Vector2 throwDirection = (mousePosition - throwPoint.position).normalized;
        float angle = Mathf.Atan2(throwDirection.y, throwDirection.x) * Mathf.Rad2Deg;
        projectile.transform.rotation = Quaternion.Euler(0, 0, angle);
        rb.AddForce(throwDirection * throwForce, ForceMode2D.Impulse);
        Destroy(projectile, 2f);
        aggressor = "Player";

    }

    private void ThrowAtPlayer()
    {
        GameObject projectile = Instantiate(projectilePrefab, throwPoint.position, Quaternion.identity);
        Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();
        Vector3 playerPosition = player.transform.position;
        Vector2 throwDirection = (playerPosition - throwPoint.position).normalized;
        float angle = Mathf.Atan2(throwDirection.y, throwDirection.x) * Mathf.Rad2Deg;
        projectile.transform.rotation = Quaternion.Euler(0, 0, angle);
        rb.AddForce(throwDirection * throwForce, ForceMode2D.Impulse);
        Destroy(projectile, 2f);
        aggressor = "Enemy";

    }

}
