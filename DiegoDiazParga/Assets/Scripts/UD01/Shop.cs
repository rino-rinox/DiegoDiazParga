using UnityEngine;

public class Shop : MonoBehaviour
{
    //Variables globales
        //Brecol
    [SerializeField] 
    private int _unitsOfBrocolli;
    [SerializeField]
    private int _brocollisAdded;
    [SerializeField]
    private int _brocollisSubstracted;
        //Patata
    [SerializeField] 
    private int _unitsOfPotato;
    [SerializeField]
    private int _potatosAdded;
    [SerializeField]
    private int _potatosSubstracted;
    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Se cambia el valor dado a la variable _unitsOfBrocolli por el resultado del método
        _unitsOfBrocolli = Added (_unitsOfBrocolli , _brocollisAdded);
        _unitsOfBrocolli = Substract (_unitsOfBrocolli, _brocollisSubstracted);

        Debug.Log ("Quedan " + _unitsOfBrocolli + " brecoles en la tienda.");

        // Se cambia el valor dado a la variable _unitsOfPotato por el resultado del método
        _unitsOfPotato = Added (_unitsOfPotato , _potatosAdded);
        _unitsOfPotato = Substract (_unitsOfPotato , _potatosSubstracted);

        Debug.Log ("Quedan " + _unitsOfPotato + " patatas en la tienda.");
    }

    //Método para la suma de productos usando parametros
    private int Added ( int TotalStock , int AddedStock ) {

        TotalStock = TotalStock + AddedStock;

        return TotalStock;
    }

    //Método para la resta de productos usando parametros
    private int Substract ( int TotalStock , int SubstractedStock ) {

        TotalStock = TotalStock - SubstractedStock;

        return TotalStock;
    }

}
