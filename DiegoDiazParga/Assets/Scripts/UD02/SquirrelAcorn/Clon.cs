using UnityEngine;

public class Clon : MonoBehaviour
{

    //Zona de variables globales
    [SerializeField]
    private GameObject _acorn;
    [SerializeField]
    private Transform _posRotSquirrel;
    [SerializeField]
    private float _thrustY;
    [SerializeField]
    private float _thrustZ;
    [SerializeField]
    private float _timeDestroy;

    // Update is called once per frame
    void Update()
    {

        CreateAcorn();

    }

    private void CreateAcorn() 
    {

        if(Input.GetMouseButtonDown(0))
        {
            //Instanciamos prefabs, se instaciará en PosRot position y rotation
            GameObject cloneAcorn = Instantiate(_acorn, _posRotSquirrel.position, _posRotSquirrel.rotation);
            //Cogemos el RigidBody de las bellotas
            Rigidbody rbAcorn = cloneAcorn.GetComponent<Rigidbody>();

            //Destruimos el clon
            Destroy(cloneAcorn, _timeDestroy);
            //Destroy(this); Quita el script del gameobject

            //Aplicamos una fuerza hacia arriba, Vector3 es repecto al mundo
            rbAcorn.AddForce(Vector3.up * _thrustY);
            //Aplicamos una fuerza hacia delante en el eje Z local de la ardilla, respecto al GameObject
            rbAcorn.AddForce(transform.forward * _thrustZ);
        
        }

    }


}
