using System.Collections;
using UnityEngine;

public class PlayerGondola : MonoBehaviour
{
    public string gondolaTag = "Gondola";

    [Header("Rejilla de reajuste")]
    public float gridX = 1f;   
    public float gridZ = 1f;
    public float snapDuration = 0.15f;

    private Transform gondola;        
    private Vector3 gondolaLastPos;
    private Vector3 lastPos;          
    private Vector3 carry;            
    private bool pendingSnap;
    private bool snapping;

    private bool inGondola=false;

    private void Start()
    {
        lastPos = transform.position;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(gondolaTag))
        {
            inGondola = true; return;
        }

        gondola = other.transform;
        gondolaLastPos = gondola.position;
        pendingSnap = false;
    }

    private void OnTriggerExit(Collider other)
    {
        if (gondola != null && other.transform == gondola)
        {
            inGondola = false;
            gondola = null;
            pendingSnap = true;
        }
    }

    public bool CheckInGondola()
    {
        return inGondola;
    }

    
    private void LateUpdate()
    {
        if (snapping)
        {
            lastPos = transform.position;
            return;
        }

        
        bool controllerMoved = !transform.position.Equals(lastPos);

        if (!controllerMoved)
            carry = Vector3.zero;
        else
            transform.position += carry;   

        if (gondola != null)
        {
            Vector3 delta = gondola.position - gondolaLastPos;
            gondolaLastPos = gondola.position;

            transform.position += delta;
            carry += delta;
        }

        
        if (pendingSnap && gondola == null && !controllerMoved)
        {
            pendingSnap = false;
            StartCoroutine(AjustarARejilla());
        }

        lastPos = transform.position;
    }

    private IEnumerator AjustarARejilla()
    {
        snapping = true;

        Vector3 inicio = transform.position;
        Vector3 destino = new Vector3(
            Mathf.Round(inicio.x / gridX) * gridX,
            inicio.y,
            Mathf.Round(inicio.z / gridZ) * gridZ
        );

        float elapsed = 0f;
        while (elapsed < snapDuration)
        {
            elapsed += Time.deltaTime;
            transform.position = Vector3.Lerp(inicio, destino, Mathf.Clamp01(elapsed / snapDuration));
            yield return null;
        }

        transform.position = destino;
        lastPos = destino;
        snapping = false;
    }
}