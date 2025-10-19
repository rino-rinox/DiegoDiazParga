using System;
using UnityEngine;

public class Change : MonoBehaviour
{
    //Array inicializada con todos los elementos en 1
    private int[] _changeArray = {1, 1, 1, 1, 1};

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Se cambia el valor de los elementos en la posición 0 y 4 del array por 42
        _changeArray[0] = 42;
        _changeArray[4] = 42;

        Debug.Log (_changeArray.Length);

        //Llamada al método
        GetArrayValues();

    }

    //Método para imprimir todos los elementos del array
    private void GetArrayValues() {

        for (int i = 0 ; i < _changeArray.Length ; i++) {

            Debug.Log (i + ": " + _changeArray[i]);

        }

    }
}
