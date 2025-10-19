using UnityEngine;

public class Even : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Llamada la método
        GetEvenNumbers0to100();
    }

    //Método para conseguir los números pares entre 0 y 100
    private void GetEvenNumbers0to100() {

        //Bucle
        for ( int i = 0 ; i < 101 ; i = i + 2 ) {
            Debug.Log (i);
        }
    }
}
