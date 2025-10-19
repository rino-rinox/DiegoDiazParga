using UnityEngine;

public class IncreasingOrder : MonoBehaviour
{
    //Variables globales
    public int FirstNumber;
    public int SecondNumber;
    public int ThirdNumber;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Llamada al método
        GetIncreasingOrder ();
    }

    //Método para saber si los números de colcaron de manera creciente
    private void GetIncreasingOrder() {
        if ( FirstNumber < SecondNumber && SecondNumber < ThirdNumber ) {

            Debug.Log ("Los números: " + FirstNumber + ", " + SecondNumber + ", " + ThirdNumber + "; se colocaron de manera creciente.");

        } else {

            Debug.Log ("Los números: " + FirstNumber + ", " + SecondNumber + ", " + ThirdNumber + "; no se colocaron de manera creciente.");

        }
    }
}
