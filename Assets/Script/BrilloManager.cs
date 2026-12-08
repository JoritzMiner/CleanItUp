using UnityEngine;

public class BrilloManager : MonoBehaviour
{
    public static BrilloManager instance;
    public GameObject panel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetBrillo(float brillo)
    {
        panel.GetComponent<UnityEngine.UI.Image>().color = new Color(0, 0, 0, 1 - brillo);
    }
}
