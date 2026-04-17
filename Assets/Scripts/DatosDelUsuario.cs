using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DatosDelUsuario : MonoBehaviour
{
    public string nombre;
    public int edad;
    public float estatura;
    public bool donante;
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("Mi nombre es " + nombre + " tengo " + edad + " años, mido " + estatura + "m y es " + donante + " que dono organos.");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
