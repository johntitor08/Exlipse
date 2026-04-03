using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public GameObject[] darkness;
    public GameObject[] lightness;
    private bool toggle = false;
    private GameObject[] lightObjects;
    private GameObject[] darkObjects;
    public GameObject globalLight;
    public TMP_Text[] texts;
    public float fadeDuration = 1;
    public float displayDuration = 5;
    public AudioSource lightnessAudio;
    public AudioSource darknessAudio;
    private readonly int transitionDuration = 5;
    private float transitionTime = 5;

    void Start()
    {
        if (SceneManager.GetActiveScene().buildIndex == 1)
        {
            StartCoroutine(ShowTextsSequentially());

        }

        foreach (GameObject obj in darkness)
        {
            obj.SetActive(false);

        }

        foreach (GameObject obj in lightness)
        {
            obj.SetActive(true);

        }

        lightObjects = GameObject.FindGameObjectsWithTag("Light");
        darkObjects = GameObject.FindGameObjectsWithTag("Dark");
        ChangeDimension("Lightness", true);

        if (SceneManager.GetActiveScene().buildIndex == 1)
        {
            globalLight.SetActive(true);

        }
        else if (SceneManager.GetActiveScene().buildIndex == 2)
        {
            globalLight.SetActive(false);

        }

    }

    void Update()
    {
        //if (lightObjects == null || darkObjects == null)
        //{
        //    return;
            
        //}

        if (Input.GetKeyUp(KeyCode.E) && transitionDuration < transitionTime)
        {
            toggle = !toggle;
            transitionTime = 0;

            foreach (GameObject obj in darkness)
            {
                obj.SetActive(toggle);
                darknessAudio.Play();

                if (obj.activeInHierarchy)
                {
                    ChangeDimension("Darkness", true);

                }

            }

            foreach (GameObject obj in lightness)
            {
                obj.SetActive(!toggle);
                lightnessAudio.Play();

                if (obj.activeInHierarchy)
                {
                    ChangeDimension("Lightness", true);

                }

            }

            if (SceneManager.GetActiveScene().buildIndex == 1)
            {
                globalLight.SetActive(!toggle);

            }
            else if (SceneManager.GetActiveScene().buildIndex == 2)
            {
                globalLight.SetActive(toggle);

            }

        }

        transitionTime += Time.deltaTime;

    }

    private IEnumerator ShowTextsSequentially()
    {
        foreach (TMP_Text text in texts)
        {
            text.gameObject.SetActive(true);
            yield return StartCoroutine(FadeText(text, 0f, 1f, fadeDuration));
            yield return new WaitForSeconds(displayDuration);
            yield return StartCoroutine(FadeText(text, 1f, 0f, fadeDuration));
            Destroy(text.gameObject);

        }

    }

    private IEnumerator FadeText(TMP_Text text, float startAlpha, float endAlpha, float duration)
    {
        float elapsedTime = 0f;
        Color color = text.color;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float newAlpha = Mathf.Lerp(startAlpha, endAlpha, elapsedTime / duration);
            text.color = new Color(color.r, color.g, color.b, newAlpha);
            yield return null;

        }

        text.color = new Color(color.r, color.g, color.b, endAlpha);

    }

    private void ChangeDimension(string dimension, bool isActive)
    {
        if (dimension == "Lightness")
        {
            foreach (GameObject obj in lightObjects)
            {
                if (obj == null) return;

                obj.SetActive(isActive);

            }

            foreach (GameObject obj in darkObjects)
            {
                if (obj == null) return;

                obj.SetActive(!isActive);

            }

        }
        else if (dimension == "Darkness")
        {
            foreach (GameObject obj in darkObjects)
            {
                if (obj == null) return;

                obj.SetActive(isActive);

            }

            foreach (GameObject obj in lightObjects)
            {
                if (obj == null) return;

                obj.SetActive(!isActive);

            }

        }

    }

}
