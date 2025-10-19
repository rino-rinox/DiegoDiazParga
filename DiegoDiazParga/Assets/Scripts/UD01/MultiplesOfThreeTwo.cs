using UnityEngine;

public class MultiplesOfThreeTwo : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //LLamada al método
        GetMultiplesOfThreeTwo();
    }

    //Método para sacar los múltiplos de tres y dos del 0 al 100
    private void GetMultiplesOfThreeTwo () {

        //Variable local
        int i = 0;

        //Bucle mientras i menor que 100
        while ( i < 100 ) {

            //Estructura de control selectiva: condicional simple
            if ( i % 3 == 0 && i % 2 == 0) {

                Debug.Log (i);

            }

            //Aumenta en 1 el número de i
            i++;
        }

    }
}
