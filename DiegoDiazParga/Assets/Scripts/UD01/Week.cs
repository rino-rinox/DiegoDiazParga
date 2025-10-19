using UnityEngine;

public class Week : MonoBehaviour {

    //Variables goblales
    public byte NumberOfDay;

    void Start() 
    {
        //Llamada al método
        GetWeekDay();
    }

    //Método de estructura de control selectivo para sacar el día de la semana a la que corresponde el valor de la variable
    private void GetWeekDay() {

        //Condicional múltiple, si el valor de la variable es igual al de uno de estos casos se ejecuta la acción 
        switch ( NumberOfDay ) {

            case 1: 
                Debug.Log ("Este número se corresponde al Lunes.");
                break;

            case 2: Debug.Log ("Este número se corresponde al Martes.");
                break;

            case 3:
                Debug.Log ("Este número se corresponde al Miércoles.");
                break;

            case 4:
                Debug.Log ("Este número se corresponde al Jueves.");
                break;

            case 5:
                Debug.Log ("Este número se corresponde al Viernes.");
                break;

            case 6:
                Debug.Log ("Este número se corresponde al Sábado.");
                break;

            case 7:
                Debug.Log ("Este número se corresponde al Domingo.");
                break;

            //En caso de que el valor de la variable no coincida con ningún caso
            default:
                Debug.Log ("Este número no se corresponde a ningún dia de la semana.");
                break;
        }

    }
    
}
