using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ClienteVisual : MonoBehaviour
{
    public GameObject[] expresiones;
    
    [Header("BarraPaciencia")]
    public GameObject pedido;
    public Image barraPaciencia;
    public float pacienciaMaxima;
    public float pacienciaActual;
    [Header("Controlador de CLientes")]
    public bool llegoAPosicion;
    public ClientesController clientesController;
    public Transform posicionMeta;
    public float velocidad;
    public int lugarQueOcupa;
    public bool seVa=false;
    public PedidoClientes pedidoC;
    // Start is called before the first frame update
    private void Awake()
    {
        clientesController=FindObjectOfType<ClientesController>();
    }
    void Start()
    {
       
        llegoAPosicion = false;
        posicionMeta = null;
        for(int i = 0; i < clientesController.clienteEnPosicion.Length; i++)
        {
           
            if (clientesController.clienteEnPosicion[i]==false&&posicionMeta==null)// si hay alguien ya no puede ocupar su sitio    
            {
             
                posicionMeta =clientesController.posiciones[i];
                clientesController.clienteEnPosicion[i] = true;
                lugarQueOcupa = i;
            }
        }
    
    }

    // Update is called once per frame
    void Update()
    {
        
        if (llegoAPosicion)
        {
            pacienciaActual -= Time.deltaTime;
            barraPaciencia.fillAmount = pacienciaActual / pacienciaMaxima;
        }
        else//antes de llegar
        {
            transform.Translate(Vector2.right * velocidad * Time.deltaTime);
            if(transform.position.x>=posicionMeta.transform.position.x)
            {
                transform.position = posicionMeta.transform.position;
                LlegaASuLugar();
            }
        }
        if(seVa)
        {
            transform.Translate(Vector2.right * velocidad * Time.deltaTime);
            pedido.SetActive(false);
        }
      

    }
    public void LlegaASuLugar()
    {
        llegoAPosicion = true;
        pedido.SetActive(true);
        pacienciaActual = pacienciaMaxima;
        for (int i = 0; i < expresiones.Length; i++)
        {
            expresiones[i].SetActive(false);
        }
        expresiones[0].SetActive(true);

        Invoke("PoseNeutral", pacienciaMaxima / 3);
        pedidoC.LlegaASuSitio();
    }
    public void PoseNeutral()
    {
        for (int i = 0; i < expresiones.Length; i++)
        {
            expresiones[i].SetActive(false);
        }
        expresiones[1].SetActive(true);
        Invoke("PoseEnfadada", pacienciaMaxima / 3);
    }
    public void PoseEnfadada()
    {
        for (int i = 0; i < expresiones.Length; i++)
        {
            expresiones[i].SetActive(false);
        }
        expresiones[2].SetActive(true);
        Invoke("SeVa", pacienciaMaxima / 3);
    }
    public void PosePedidoEntregado()
    {
        for (int i = 0; i < expresiones.Length; i++)
        {
            expresiones[i].SetActive(false);
        }
        expresiones[3].SetActive(true);
    }
    public void SeVa()
    {   for(int i = 0; i< pedidoC.pedido.Length;i++)
        {
            pedidoC.pedido[i] = 0;
        }//quita todos los pedidos 
        
        CancelInvoke();//para que no se llame a los demas cambios de imagen
       
        pedido.SetActive(false);
        clientesController.clienteEnPosicion[lugarQueOcupa] = false;
        seVa = true;//permite que se vaya en el update
        Destroy(gameObject, 15);
        
    }
}
