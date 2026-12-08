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

    private BrilloManager brilloManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        brilloManager = BrilloManager.instance;
        brilloManager.SetBrillo(1);

    }

    public void changeSlider(float valor)
    {
        sliderValue = valor;
        brilloManager.SetBrillo(sliderValue);
    }
}
