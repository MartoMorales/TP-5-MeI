    using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeclaracionDeVariables : MonoBehaviour
{
   public int numero;
    public string texto;
    public float otracosa;
    public bool vof;
    // Start is called before the first frame update
    void Start()
    {
       Debug.Log(numero);
       Debug.Log(texto);
       Debug.Log(otracosa);
       Debug.Log(vof);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
