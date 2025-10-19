using UnityEngine;

public class RandomNumber : MonoBehaviour
{
    //Array
    private string[] _futurePredictions = {"Seré famoso.", "Tendré mucho dinero.", "Acabaré en un manicomio.", "La IA me va a quitar el trabajo.", "Adoptaré un gato."};

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Llamada al método utilizando la clase Random.Range que saca un valor al azar de entre un rango indicado
        GetRandomPrediction (Random.Range(0, _futurePredictions.Length));

    }
      
    //Método utilizando una variable local (parámetro) para imprimir un valor del array
    private void GetRandomPrediction(int i) {

        Debug.Log (_futurePredictions[i]);


    }

}
