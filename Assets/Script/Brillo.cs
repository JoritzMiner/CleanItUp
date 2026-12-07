using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class Brillo : MonoBehaviour
{
    public Slider slider;
    public float sliderValue;
    public Image brilloPanel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        slider.value = PlayerPrefs.GetFloat("brillo", 0.5f);

        brilloPanel.color = new Color(brilloPanel.color.r, brilloPanel.color.g, brilloPanel.color.b, sliderValue);
    }

    public void changeSlider(float valor)
    {
        sliderValue = valor;
        PlayerPrefs.SetFloat("brillo", sliderValue);
        brilloPanel.color = new Color(brilloPanel.color.r, brilloPanel.color.g, brilloPanel.color.b, sliderValue);
    }
}
