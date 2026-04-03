using UnityEngine;

public class Shuriken : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Light") || collision.gameObject.CompareTag("Dark") || collision.gameObject.CompareTag("Untagged"))
        {
            Destroy(gameObject);

        }

    }

}
