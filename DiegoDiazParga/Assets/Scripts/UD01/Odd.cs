using UnityEngine;

public class Odd : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Llamada al método
        GetOddNumbers0To100 ();
    }

    //Método para sacar los números inpares del 0 al 100
    private void GetOddNumbers0To100 () {

        //Variable local inicializada a 1
        int i = 1;

        //Mientras i sea menor que 100...
        while (i < 100) {

            Debug.Log (i);

            //i es igual a i más 2
            i = i + 2;
        }
    }
}
