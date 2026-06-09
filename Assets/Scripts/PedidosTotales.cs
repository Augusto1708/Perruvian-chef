using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PedidosTotales : MonoBehaviour
{
    public PedidoClientes[] pedidoClientes;
    public int[] pedidosDeTodos;
    public int[] numClientes;
    public int clienteActual=0;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void AgregaPedidos(int menu)
    {
        for(int i = 0;i<pedidosDeTodos.Length;i++)
        {
            if (pedidosDeTodos[i] == 0)
            {
                pedidosDeTodos[i] = menu; break;//para que salgod el for
            }
        }
    }
    public int  AsignaNumeroCliente( PedidoClientes pd)
    {
        Debug.Log("numero de cliente es: " +clienteActual);

        clienteActual++;
        pedidoClientes[clienteActual]=pd ;
        return clienteActual;
    }
    public bool BuscaMenu(int i) // i es el numero del menu que se lo pasara el pan o el emoliente
    {
        bool puedeEntregarse = false;//solo se puede entregar si alguien lo esta pidiend
        for (int a=1;a<pedidoClientes.Length;a++)
        {
            if (pedidoClientes[a]!=null)
            {
                for (int b = 0; b < pedidoClientes[a].pedido.Length; b++)
                {
                    if (pedidoClientes[a].pedido[b] != 0)

                    {
                        if (pedidoClientes[a].pedido[b] == i)
                        {
                            pedidoClientes[a].EntregaComida(b);  
                            puedeEntregarse = true;
                           
                            goto salir;

                        }
                    }

                }
            }

           
        }
    salir: return puedeEntregarse;
    }
 
}
