using UnityEngine;

public class Gondola : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float speed = 1f;

  
    public Vector3 Delta { get; private set; }

    private Vector3 target;

    void Start()
    {
        target = pointB.position;
    }
    public void VelocidadInicial(float s)
    {
        speed = s;
    }

    void Update()
    {
        Vector3 previa = transform.position;

        transform.position = Vector3.MoveTowards(previa, target, speed * Time.deltaTime);
        Delta = transform.position - previa;

        if (transform.position == target)
        {
            target = (target == pointB.position) ? pointA.position : pointB.position;
        }
    }
}