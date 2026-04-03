using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Chest : MonoBehaviour
{
    public Animator animator;
    public Image parsomen;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (parsomen && collision.gameObject.CompareTag("Player") && !animator.GetBool("openChest"))
        {
            animator.SetBool("openChest", true);
            GetComponent<AudioSource>().Play();
            StartCoroutine(FadeIn(1));
            Destroy(parsomen.gameObject, 5);

        }

    }

    private IEnumerator FadeIn(float duration)
    {
        if (parsomen == null)
            yield break;

        parsomen.gameObject.SetActive(true);
        Color color = parsomen.color;
        float startAlpha = 0;
        float endAlpha = 1;
        float elapsedTime = 0;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float newAlpha = Mathf.Lerp(startAlpha, endAlpha, elapsedTime / duration);
            parsomen.color = new Color(color.r, color.g, color.b, newAlpha);
            yield return null;

        }

        parsomen.color = new Color(color.r, color.g, color.b, endAlpha);

    }

}
