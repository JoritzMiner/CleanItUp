using UnityEngine;

public class WaterDetection : MonoBehaviour
{
    [Header("Detección")]
    public float alturaOrigen = 0.5f;    
    public float distancia = 2f;          
    public LayerMask capas = ~0;          

    [Header("Estado (solo lectura)")]
    public bool sobreAgua;                
    public bool enPeligro;                

    private PlayerGondola playerGondola;

    private void Awake()
    {
        playerGondola = GetComponent<PlayerGondola>();
    }

    private void Update()
    {
        sobreAgua = HayAguaDebajo();
        bool enGondola = playerGondola != null && playerGondola.EnGondola;
        enPeligro = sobreAgua && !enGondola;

        if (enPeligro)
        {
            
        }
    }

    private bool HayAguaDebajo()
    {
        Vector3 origen = transform.position + Vector3.up * alturaOrigen;

        RaycastHit[] hits = Physics.RaycastAll(
            origen, Vector3.down, distancia, capas, QueryTriggerInteraction.Ignore);

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.GetComponentInParent<WaterTile>() != null)
                return true;
        }
        return false;
    }
}