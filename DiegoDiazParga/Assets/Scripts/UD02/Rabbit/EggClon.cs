using UnityEngine;
using UnityEngine.InputSystem;

public class EggClon : MonoBehaviour
{

    //Zona de variables globales
    [SerializeField]
    private GameObject _egg;
    [SerializeField]
    private Transform _posRotBunny;
    [SerializeField]
    private float _timeDestroy;

    [Header("Physics")]
    [SerializeField]
    private float _thrustY;
    [SerializeField]
    private float _thrustZ;
    

    // Update is called once per frame
    void Update()
    {
        
        CreateEgg();

    }

    private void CreateEgg()
    {

        //Si se clica el boton izquierdo del ratón
        if(Input.GetMouseButtonDown(0))
        {

            //Creamos un clon del huevo, en el PosRot
            GameObject cloneEgg = Instantiate(_egg, _posRotBunny.position, _posRotBunny.rotation);

            Rigidbody rbEgg = cloneEgg.GetComponent<Rigidbody>();

            //Añadimos una fuerza al objeto
            rbEgg.AddForce(-transform.forward * _thrustZ);
            //Añadimos gravedad al huevo respecto al mundo
            rbEgg.AddForce(Vector3.up * _thrustY);

            Destroy(cloneEgg, _timeDestroy);

        }

    }

}
