using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Audio Clips botones")]
    public AudioClip Boton_Inicio;
    public AudioClip Demas_Botones;

    [Header("Audio Gaviota")]
    public AudioClip Gaviota_Aparece;
    public AudioClip Gaviota_Ataca;

    [Header("Audio Mosca")]
    public AudioClip Mosca_Aparece;
    public AudioClip Mosca_Ataca;

    [Header("Audio pared")]
    public AudioClip Golpe_flojo;
    public AudioClip Golpe_fuerte;

    [Header("Audio Derrota")]
    public AudioClip Derrota;
    public AudioClip Grito;

    [Header("Audio Musica")]
    public AudioClip Menu_principal;
    public AudioClip Nivel_pricipal;

    [Header("Acciones")]
    public AudioClip Saltar;
    public AudioClip Saltar_gondola;

    [Header("Audio Moneda")]
    public AudioClip Moneda;

    [Header("Audio Source")]
    public AudioSource MusicaFondo;
    public AudioSource SonidosPuntuales;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            PlayMenuMusic();
        }
        else
        {
            Destroy(gameObject);
        }   
    }

    public void SetVolumen(float volumen)
    {
        MusicaFondo.volume = volumen;
        SonidosPuntuales.volume = volumen;
    }

    public void PlayMenuMusic()
    {
        MusicaFondo.clip = Menu_principal;
        MusicaFondo.Play();
    }
    public void StopMenuMusic()
    {
        MusicaFondo.Stop();
    }
    public void PlayNivelMusic()
    {
        MusicaFondo.clip = Nivel_pricipal;
        MusicaFondo.Play();
    }
    public void StopNivelMusic()
    {
        MusicaFondo.Stop();
    }

    public void StopSonidosPuntuales()
    {
        SonidosPuntuales.Stop();
    }

    public void GaviotaSpawn()
    {
        SonidosPuntuales.PlayOneShot(Gaviota_Aparece);
    }

    public void GaviotaAttack()
    {
        SonidosPuntuales.PlayOneShot(Gaviota_Ataca);
    }

    public void MoscaSpawn()
    {
        SonidosPuntuales.PlayOneShot(Mosca_Aparece);
    }

    public void MoscaAttack()
    {
        SonidosPuntuales.PlayOneShot(Mosca_Ataca);
    }

    public void GolpeParedFuerte()
    {
        SonidosPuntuales.PlayOneShot(Golpe_fuerte);
    }

    public void GolpeParedFlojo()
    {
        SonidosPuntuales.PlayOneShot(Golpe_flojo);
    }

    public void DerrotaSonido()
    {
        SonidosPuntuales.PlayOneShot(Derrota);
        SonidosPuntuales.PlayOneShot(Grito);
    }

    public void BotonInicio()
    {
        SonidosPuntuales.PlayOneShot(Boton_Inicio);
    }

    public void BotonDemas()
    {
        SonidosPuntuales.PlayOneShot(Demas_Botones);
    }

    public void SaltarSonido()
    {
        SonidosPuntuales.PlayOneShot(Saltar);
    }

    public void MonedaSonido()
    {
        SonidosPuntuales.PlayOneShot(Moneda);
    }
}
