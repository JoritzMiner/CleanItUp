using TMPro;
using UnityEngine;

public class Coin : MonoBehaviour
{
    //public GameObject Player;
    public float pointsMoneda = 0;
    public GameObject gameManager;
    //public float newPointsMoneda = 0;

    private void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>().gameObject;

    }

    private void Update()
    {

    }

    public void OnTriggerEnter(Collider other) // Usa OnTriggerEnter si trabajas en 3D
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Debug.Log("¡Moneda recogida!");
            this.gameObject.SetActive(false);
            gameManager.GetComponent<GameManager>().sumarMonedas();
        }
    }

}