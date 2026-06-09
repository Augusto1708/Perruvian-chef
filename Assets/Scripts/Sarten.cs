using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Sarten : MonoBehaviour
{
    [Header("HuevoFrito")]
    public GameObject yema;
    public SpriteRenderer clara;
    public bool frieClara;//la clara se estáfriendo
    public bool huevoEstaFrito;//terminó de freir el huevo y se esta sobrecocinandose
    Color colorClara;// crei variable llamado colorclara de tipo color que es igual al color de la clara
    public Pan pan;

    [Header("SobreCocinado")]
    public GameObject cronoQuemado;
    public Image cronoQuemadoFill;
    public float tiempoDeQuemado;// tiempo total para quemarse
    public float tiempoSobrecocinandose;//tiempo en el que seva quemando
    [Header("Cronometro")]
    public GameObject cronoNormal;
    public Image cronoNormalFill;
    public float tiempoFreirHuevo;//tiempoTotal para que se fria el huevo 
    public float tiempoFriendo;//cuanto tiempo pasó desde que se empezó a freir

    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        //tiempofriendo;
        if (frieClara)
        {
            tiempoFriendo += Time.deltaTime;// va del 0 al infinitp o hasta el numero total que fria, 6 en este caso
            cronoNormalFill.fillAmount = tiempoFriendo/tiempoFreirHuevo;// solo va del 0 al 1

            colorClara.a =tiempoFriendo/tiempoFreirHuevo;
            clara.color = colorClara;
        }
        //tiempoquemandose
        else if(huevoEstaFrito)
        {
            tiempoSobrecocinandose += Time.deltaTime;
            cronoQuemadoFill.fillAmount = tiempoSobrecocinandose / tiempoDeQuemado;
        }
    }

    public void FrieHuevo()
    {
        frieClara = true;
        tiempoFriendo = 0;
        yema.SetActive(true);    
        //color de la clara
        colorClara = clara.color;// mi variable toma el valor que tiene el color
        colorClara.a = 0f;// convierte el alpha a 0
        clara.color = colorClara;// el color toma el valor de mi variable y se muestra en pantalla
       //minicronometro
        cronoNormal.SetActive(true);
        cronoNormalFill.fillAmount=0f;

        Invoke("HuevoFritoTotal", tiempoFreirHuevo);
      
    }


     void HuevoFritoTotal()
    {
        colorClara.a = 1f;
        clara.color = colorClara;
        huevoEstaFrito = true;
        tiempoSobrecocinandose = 0;
        frieClara = false;//ya no se está cocinando
        //  minicronometroCocinancose
        cronoNormal.SetActive(false);
        cronoQuemado.SetActive(true);
        cronoQuemadoFill.fillAmount = 0f;
       
    }

     void OnMouseDown()
    {
        if (huevoEstaFrito) 
        {
            if(!pan.panTieneHuevo)
            {
                
                pan.SeLlenaPan();
                yema.SetActive(false);
                huevoEstaFrito = false;// ya no hay huevofrito y no se esta cocinando              
                cronoQuemado.SetActive(false) ;
            }
            
                
        }
       
    }
}
