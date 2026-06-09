using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;

public class Pan : MonoBehaviour
{
    public GameObject panVacio, panHuevo;
    public bool panTieneHuevo;
    [Header("pan puede entregarse")]
    public int numeroMenu;
    public PedidosTotales pTotales;
    public bool puedeEntregarse;
    // Start is called before the first frame update
    void Start()
    {
        panVacio.SetActive(true);
        panHuevo.SetActive(false);
    }
    public void  SeLlenaPan()
    {

        if(!panTieneHuevo)
        {
            panTieneHuevo = true;
            panVacio.SetActive(false);
            panHuevo.SetActive(true);
        }
     
    }
    void OnMouseDown()
    {
        if(panTieneHuevo)
        {
           
            puedeEntregarse=pTotales.BuscaMenu(numeroMenu);
            if(puedeEntregarse ) 
            {
                Desaparece();
            }
        }
       
    }

     public void Desaparece()
    {
        panTieneHuevo = false;
        panVacio.SetActive(true);
        panHuevo.SetActive(false);
    }

}
