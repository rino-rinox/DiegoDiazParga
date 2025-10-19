using UnityEngine;

public class Number : MonoBehaviour
{
    //Variable global
    public int NumberOne;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Llamada al método utilizando una variable
        NumberMinusOne (NumberOne);
    }

    //Método con parametro local para disminuir el valor de la variable en 1
    public void NumberMinusOne ( int Numb) {

        //Se disminuye en 1 el valor de parametro
        Numb--;

        Debug.Log (Numb);
    
    }
}
