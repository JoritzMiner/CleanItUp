using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
public class Volumen : MonoBehaviour
{
    public Slider slider;
    public float sliderValue;
    public Image imagenMute;

    private AudioManager audioManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        slider.value = PlayerPrefs.GetFloat("volumenAudio", 0.5f);

        RevisarSiEstoyMute();
    }
    
    void FixedUpdate()
    {
        audioManager = GameObject.FindObjectOfType<AudioManager>();
        audioManager.SetVolumen(sliderValue);
    }

    public void changeSlider(float valor)
    {
        sliderValue = valor;
        PlayerPrefs.SetFloat("volumenAudio", sliderValue);
        audioManager.SetVolumen(sliderValue);

        RevisarSiEstoyMute();

    }

    public void RevisarSiEstoyMute()
    {
        if(sliderValue == 0)
        {
            imagenMute.enabled = true;
        }

        else
        {
            imagenMute.enabled= false;
        }
    }
}
