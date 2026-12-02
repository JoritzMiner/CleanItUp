using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class WaterTile : Tiles
{
    public GameObject gondola;
    public float valorAleatorio;
    public GameObject player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Awake()
    {
        base.Awake();
    }

    protected override void Update()
    {
       base.Update();
    }



    public override void Spawnear()
    {
        valorAleatorio = Random.Range(2, 5);

        GameObject obj = Instantiate(gondola, transform);
    }

}
