using UnityEngine;

public class ExampleRayCast : MonoBehaviour
{

    //Zona de variables globales
    //Variable donde vamos a guardar la información del rayo
    private Ray _ray;
    //Guardar la información del choque entre el "raycast" y el "collider" del "GameObject"
    private RaycastHit _hit;
    [SerializeField]
    private float _raylenght;
    [SerializeField]
    private LayerMask _enemyMask;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
         //Origen del rayo
        _ray.origin = transform.position;

        //Dirección del rayo
        _ray.direction = transform.forward;

        if(Physics.Raycast(_ray, out _hit, _raylenght, _enemyMask))
        {
            Debug.Log("Si. " + _hit.collider.name);
            Debug.Log("punto impacto " + _hit.point);
            Debug.Log(_hit.distance);

            _hit.collider.GetComponent<Rigidbody>().AddForce(Vector3.up * 500.0f);
        }

        Debug.DrawRay(_ray.origin, _ray.direction * _raylenght, Color.red);


    }
}
