    using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PedidoIndividual : MonoBehaviour
{
    public GameObject[] menuIndividual;// solo un pan o una bebida
    public int menuElegido;


  public void EscogeMenu()
    {
        menuIndividual[menuElegido].SetActive(true);
    }

    public void QuitarImagenMenu()
    {
        for(int i = 1;i<menuIndividual.Length;i++ )
        {
            if (menuIndividual[i] != null)
            {
                menuIndividual[i].SetActive(false);
            }
            else if (menuIndividual[i] == null)
            {
                break;
            }

        }

    }

   
}
