using UnityEngine;

public class MovementsAxis : MonoBehaviour
{
    //Zona de variable globales
    [SerializeField]
    private float _speed = 0.8f;
    [SerializeField]
    private float _turnSpeed = 45.0f;
    
    private float _vertical;
    
    private float _horizontal;

    // Update is called once per frame
    void Update()
    {

        InputCube();

    }

    private void InputCube() 
    {

        //Teclas A y D y las flechas 
        _horizontal = Input.GetAxis("Horizontal");
        //Teclas W y S y las flechas
        _vertical = Input.GetAxis("Vertical");

        //Aplicamos el valor del eje vertical al "translate"
        transform.Translate(Vector3.forward * _vertical * _speed * Time.deltaTime);
        //Aplicamos el valor del eje horizontal al "rotate"
        transform.Rotate(Vector3.up * _horizontal * _turnSpeed * Time.deltaTime);
    }
}
