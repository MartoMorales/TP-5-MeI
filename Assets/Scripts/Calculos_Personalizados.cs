using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Calculos_Personalizados : MonoBehaviour
{
    public float numero1;
    public float numero2;
    float resultadosuma;
    float resultadoresta;
    float resultadomult;
    float resultadodiv;
    // Start is called before the first frame update
    void Start()
    {
        resultadosuma = numero1 + numero2;
        resultadoresta = numero1 - numero2;
        resultadomult = numero1 * numero2;
        resultadodiv = numero1 / numero2;
        Debug.Log("El resultado de la suma es " + resultadosuma);
        Debug.Log("El resultado de la resta es " + resultadoresta);
        Debug.Log("El resultado de la multiplicacion es " + resultadomult);
        Debug.Log("El resultado de la division es " + resultadodiv);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
