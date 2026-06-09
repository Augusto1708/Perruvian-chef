using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PedidoClientes : MonoBehaviour
{
    [Header("Cuantos platillos Pide")]
    public GameObject[] platillos;
    public int numeroDePlatillos;
    public int numeroMaxPlatillos;
    [Header("Que platillo pide")]
    // tabla de menu:0 Vacio 1 pan con huevo 2 bebida;
    public PedidoIndividual[] pedidoindividual;
    public int[] pedido;
    public int menusExistentes;//cuantos platillos distintos hay

    [Header("Pedidos de todos")]
    public PedidosTotales pedidosTotales;//de toda el restaurante
    public int numCliente;
    [Header("MenuEntregado")]
    public int menusAEntregar;
    public ClienteVisual clienteVisual;
    [Header("Precio")]
    public int precioPanHuevo;
    public int PrecioQuinoa;
    public int precioTotal=0;
    public Dinero dinero;
    //poner el text que dara el precio
   
    void Start()
    {

        dinero=FindObjectOfType<Dinero>();
        pedidosTotales = FindObjectOfType<PedidosTotales>();
        numCliente = pedidosTotales.AsignaNumeroCliente(this);
    }
    public void LlegaASuSitio()
    {
        numeroDePlatillos = Random.Range(0, numeroMaxPlatillos);
        menusAEntregar = numeroDePlatillos + 1; //usamos un numero similar para saber la cantidad de pedios sin tener que modificar datos delicados que pueden atrofiar un sistema
        for (int i = 0; i <= numeroDePlatillos; i++)
        {
            platillos[i].gameObject.SetActive(true);
            pedido[i] = Random.Range(1, menusExistentes + 1);//empieza de 1 porque 0 es no hay platillo y menu existente +1  por la misma razon este es el numero magico y lo mandamos al pedidos controller de todos
            pedidoindividual[i].menuElegido = pedido[i];//escohe entre bebida o patatas
            pedidoindividual[i].EscogeMenu();//manda a que aparezcan una de las imagens
            pedidosTotales.AgregaPedidos(pedido[i]);
          

        }
        CalculaPrecio();//cuando tengamos todo lo que pedira calculamos lo que nos debe pagar
    }
    public void EntregaComida( int posicionMenu)
    {
        pedido[posicionMenu] = 0;
        pedidoindividual[posicionMenu].QuitarImagenMenu();
        
        ComidaEntregada();


    }
    public void ComidaEntregada()
        
     {
        menusAEntregar-=1;//significa que si ya no hay menus que pide se marcha
        Debug.Log("DebeReducirEntrega");
        if(menusAEntregar <= 0 )
        {
            clienteVisual.PosePedidoEntregado();
            clienteVisual.SeVa();
            Pagar();
        }
     }
    public  void CalculaPrecio()
    {
        for (int i = 0; i < pedido.Length; i++)
        {
            if (pedido[i] == 1)
            {
                precioTotal += precioPanHuevo;
            }
            else if (pedido[i] == 2)
            {
                precioTotal += PrecioQuinoa;
            }

        }
    }
    public void Pagar()
    {
        dinero.AumentaDinero(precioTotal);
    }

  

    
}
