using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClientesController : MonoBehaviour
{
    public Transform[] posiciones;
    public bool[] clienteEnPosicion;
    [Header("LlamaClientes")]
    public Transform clientesSpawn;
   // public bool todoLleno;
    public GameObject cliente;
    public int timeSpawn;
   
    void Start()
    {
        Invoke("Creador", 15);
    }
    public void Creador()
    {
        for(int i = 0;i < clienteEnPosicion.Length;i++)
        {
            if (clienteEnPosicion[i]==false) 
            {
                Instantiate(cliente, clientesSpawn.position, clientesSpawn.rotation);
                break;
            }
        }
        Invoke("Creador", timeSpawn);
     

    }

    public void TomaUnLugar()
    {

    }
    public void DejaUnLugar()
    {

    }

}
