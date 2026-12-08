using UnityEngine;
using UnityEngine.SceneManagement;

public class ControllerMenu : MonoBehaviour
{
    private AudioManager audioManager;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioManager = GameObject.FindObjectOfType<AudioManager>();

    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void Salir()
    {
        Application.Quit();
    }

    public void PlayGame()
    {
        audioManager.BotonInicio();
        audioManager.StopMenuMusic();
        audioManager.PlayNivelMusic();
        SceneManager.LoadScene(1);
        
    }

    public void Creditos()
    {
        audioManager.BotonDemas();

        Time.timeScale = 1f;
        SceneManager.LoadScene("Creditos");
    }

    public void Opciones()
    {
        audioManager.BotonDemas();

        Time.timeScale = 1f;
        SceneManager.LoadScene("Opciones");
    }

}
