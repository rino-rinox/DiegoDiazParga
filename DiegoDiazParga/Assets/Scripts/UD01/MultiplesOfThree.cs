using UnityEngine;

public class MultiplesOfThree : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Llamada al método
        GetMultiplesOfThree();
    }

    //Método para sacar los múltiplos de tres del 0 al 100
    private void GetMultiplesOfThree () {

        //Variable local
        int i = 0;

        //Bucle mientras i menor que 100
        while ( i < 100 ) {

            //Si el resto de i / 3 es igual a 0
            if ( i % 3 == 0 ) {
                Debug.Log (i);
            }

            //Aumenta en 1 el número de i
            i++;
        }

    }
}
