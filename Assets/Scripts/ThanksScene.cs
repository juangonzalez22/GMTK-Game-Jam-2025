using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.SceneManagement;
public class ThanksScene : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip lineClip1;
    public AudioClip lineClip2;


    public GameObject line1;
    public GameObject line2;
    public GameObject line3;
    public GameObject line4;
    public GameObject line5;
    public GameObject line6;
    public GameObject line7;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(ShowThanks());
    }

    // Update is called once per frame
    void Update()
    {

    }

    public IEnumerator ShowThanks()
    {
        yield return new WaitForSeconds(1f);


        audioSource.PlayOneShot(lineClip1);
        line1.SetActive(true);
        yield return new WaitForSeconds(2f);


        audioSource.PlayOneShot(lineClip2);
        line2.SetActive(true);
        yield return new WaitForSeconds(2f);


        audioSource.PlayOneShot(lineClip1);
        line3.SetActive(true);
        yield return new WaitForSeconds(2f);

        audioSource.PlayOneShot(lineClip2);
        line4.SetActive(true);
        yield return new WaitForSeconds(2f);

        audioSource.PlayOneShot(lineClip1);
        line5.SetActive(true);
        yield return new WaitForSeconds(2f);

        audioSource.PlayOneShot(lineClip2);
        line6.SetActive(true);
        yield return new WaitForSeconds(2f);

        audioSource.PlayOneShot(lineClip1);
        line7.SetActive(true);
        yield return new WaitForSeconds(5f);

        //Desactivar todas las líneas
        line1.SetActive(false);
        line2.SetActive(false);
        line3.SetActive(false);
        line4.SetActive(false);
        line5.SetActive(false);
        line6.SetActive(false);
        line7.SetActive(false);

        //Cargar la escena del menú principal
        audioSource.PlayOneShot(lineClip1);
        SceneManager.LoadScene("MainMenu");


    }



}
