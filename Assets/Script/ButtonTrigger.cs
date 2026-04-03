using UnityEngine;

public class ButtonTrigger : MonoBehaviour
{
    public GameObject door;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            Destroy(collision.gameObject);
            GetComponent<Animator>().SetTrigger("hitTarget");
            door.GetComponent<Animator>().SetTrigger("openDoor");
            door.GetComponent<BoxCollider2D>().enabled = false;
            door.GetComponent<AudioSource>().Play();

        }

    }

}
