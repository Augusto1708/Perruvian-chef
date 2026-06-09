using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Vaso : MonoBehaviour
{
    public GameObject vasoVacio, vasoLleno;
    public bool estaLleno;
    public float tiempoLlenadoTotal;
    public float tiempoLlenado;
    [Header("MiniCronometro")]

    public GameObject BaseCronometro;
    public Image cronometro;
    [Header("pan puede entregarse")]
    public PedidosTotales pTotales;
    public int numeroMenu;
    public bool puedeEntregarse;
    // Start is called before the first frame update
    void Start()
    {   
        estaLleno = true;
        vasoVacio.SetActive(false);
        vasoLleno.SetActive(true);
    }

    private void Update()
    {
        if (!estaLleno) 
        {
            
            tiempoLlenado += Time.deltaTime;
            cronometro.fillAmount = tiempoLlenado / tiempoLlenadoTotal;
           
        }
    }
    private void OnMouseDown()
    {
        if(estaLleno)
        {
          
            puedeEntregarse=pTotales.BuscaMenu(numeroMenu);
            if(puedeEntregarse)
            {
                Desaparece();
            }
        }
    }
    public void Desaparece()
    {
        vasoVacio.SetActive(true);
        vasoLleno.SetActive(false);
        estaLleno = false;
        tiempoLlenado = 0;
        BaseCronometro.SetActive(true);
        Invoke("SeLlena", tiempoLlenadoTotal);
    }
    private void SeLlena()
    {
        estaLleno = true;
        vasoVacio.SetActive(false);
        vasoLleno.SetActive(true);
        BaseCronometro.SetActive(false);
    }


}
