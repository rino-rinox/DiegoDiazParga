using UnityEngine;

public class Substraction : MonoBehaviour
{
    //Variable global
    public int Number;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Llamada al método
        GetSubstraction ();
    }

    //Método
    private void GetSubstraction () {

        //Bucle variable local igual a Number, se hace mientras i mayor o igual que 1, por cada vuelta se resta 1 a i
        for (int i = Number ; i >= 1 ; i-- ) {

            Debug.Log (i);
            
        }

    }
}
