using UnityEngine;

public class DescendingOrder : MonoBehaviour
{
    //Variables globales
    public int FirstNumber;
    public int SecondNumber;
    public int ThirdNumber;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start () 
    {
        //Llamada al método
        GetDescendingOrder ();
    }

    //Método para saber si los números se colocaron en orden descendente
    private void GetDescendingOrder () {

        if ( FirstNumber > SecondNumber && SecondNumber > ThirdNumber ) {

            Debug.Log ("Los números: " + FirstNumber + ", " + SecondNumber + ", " + ThirdNumber + "; se colocaron de manera decreciente.");

        } else {

            Debug.Log ("Los números: " + FirstNumber + ", " + SecondNumber + ", " + ThirdNumber + "; no se colocaron de manera decreciente.");

        }
    }
}
