using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Dinero : MonoBehaviour
{
    public TextMeshProUGUI dineroText;
    public int dinero;
    void Start()
    {
        
    }

    public void AumentaDinero(int dineroEntrante)
    {
        dinero += dineroEntrante;
        dineroText.text = "Dinero:"+ dinero.ToString();
    }
}
