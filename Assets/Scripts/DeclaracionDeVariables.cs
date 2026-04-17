using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeclaracionDeVariables : MonoBehaviour
{
    public int numero = 324;
    public string palabra = "Gero aprobame porfa";
    public float name = 1.1f;
    public bool verdadero = true;
    // Start is called before the first frame update
    void Start()
    {
    Debug.Log(numero);
    Debug.Log(palabra);
    Debug.Log(name);
    Debug.Log(verdadero);    
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
