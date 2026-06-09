using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CestaHuevos : MonoBehaviour
{
    public Sarten Sarten;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    private void OnMouseDown()
    {
       if(Sarten.frieClara==false)
        {
            Sarten.FrieHuevo();
        }
      

    }

}
