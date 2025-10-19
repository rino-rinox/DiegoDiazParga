using UnityEngine;

public class FromLargestToSmallest : MonoBehaviour
{
    //Variables globales
    public int FirstNumber;
    public int SecondNumber;
    public int ThirdNumber;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start () 
    {
        //Llamada al método
        GetNumberLargestToSmallest ();
    }

    //Método para ordenar el valor de las variables de mayor a menor
    private void GetNumberLargestToSmallest () {

        //Condicional doble
        if ( FirstNumber > SecondNumber && SecondNumber > ThirdNumber ) {

            Debug.Log (FirstNumber + "," + SecondNumber + "," + ThirdNumber);

        } else if ( FirstNumber < SecondNumber && SecondNumber < ThirdNumber ) {

            Debug.Log (ThirdNumber + "," + SecondNumber + "," + FirstNumber);

        } else if ( FirstNumber > ThirdNumber && ThirdNumber > SecondNumber ) {

            Debug.Log (FirstNumber + "," + ThirdNumber + "," + SecondNumber);

        } else if ( SecondNumber > ThirdNumber && ThirdNumber > FirstNumber ) {

            Debug.Log (SecondNumber + "," + ThirdNumber + "," + FirstNumber);

        } else if ( ThirdNumber > FirstNumber && FirstNumber > SecondNumber ) {

            Debug.Log (ThirdNumber + "," + FirstNumber + "," + SecondNumber);

        } else if ( SecondNumber > FirstNumber && FirstNumber > ThirdNumber ) {

            Debug.Log (SecondNumber + "," + FirstNumber + "," + ThirdNumber);

            //Dos números iguales
        } else if ( SecondNumber == FirstNumber && FirstNumber > ThirdNumber ) {

            Debug.Log (FirstNumber + "," + ThirdNumber);

        } else if ( SecondNumber == FirstNumber && FirstNumber < ThirdNumber ) {

            Debug.Log (ThirdNumber + "," + FirstNumber);

        } else if ( ThirdNumber == FirstNumber && FirstNumber > SecondNumber ) {

            Debug.Log (ThirdNumber + "," + SecondNumber);

        } else if ( ThirdNumber == FirstNumber && FirstNumber < SecondNumber ) {

            Debug.Log (SecondNumber + "," + FirstNumber);

        } else if ( SecondNumber == ThirdNumber && ThirdNumber > FirstNumber ) {

            Debug.Log (ThirdNumber + "," + FirstNumber);

        } else if ( SecondNumber == ThirdNumber && ThirdNumber < FirstNumber ) {

            Debug.Log (FirstNumber + "," + ThirdNumber);

            //Tres números iguales
        } else if ( SecondNumber == FirstNumber && FirstNumber == ThirdNumber ) {
            Debug.Log (SecondNumber);
        }
    }
}