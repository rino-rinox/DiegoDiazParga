using UnityEngine;

public class Score : MonoBehaviour
{

    //Variables globales
    [SerializeField]
    private int _firstRound;
    [SerializeField] 
    private int _secondRound;
    [SerializeField] 
    private int _thirdRound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Llamada al método usando las variables.
        PointCounter (_firstRound , _secondRound , _thirdRound);
    }

    //Método usando parametros para saber si la puntuación del jugador ha llegado a 45
    private void PointCounter (int Number1, int Number2, int Number3) {

        if ( Number1 + Number2 + Number3 == 45 ) {

            Debug.Log ("La puntuación del jugador ha llegado a 45.");

        } else {

            Debug.Log ("La puntuación del jugador no ha llegado a 45.");

        }
    }
    
}
