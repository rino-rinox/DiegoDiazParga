using UnityEngine;

public class Logic : MonoBehaviour
{
    //Array
    private bool[] _logicArray = new bool [3] {false, false, false };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start ()
    {
        //Se cambia el valor del primer elemento del array
        _logicArray[0] = true;

        //Se imprime por consola los valores del array
        Debug.Log (_logicArray[0] + ", " + _logicArray[1] + ", " + _logicArray[2]);
    }
    
}
