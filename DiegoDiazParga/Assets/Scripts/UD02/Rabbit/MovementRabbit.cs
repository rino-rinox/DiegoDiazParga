using UnityEngine;

public class MovementRabbit : MonoBehaviour
{

    //Zona de variable globales
    [Header("Movement speed")]
    [SerializeField]
    private float _speed;
    [SerializeField]
    private float _turnSpeed;

    private float _vertical;
    private float _horizontal;


    // Update is called once per frame
    void Update()
    {

        InputsPlayer();
        Move();
        Turn();

    }

    //Detectamos
    private void InputsPlayer()
    {

        _horizontal = Input.GetAxis("Horizontal");
        _vertical = Input.GetAxis("Vertical");

    }

    private void Move()
    {

        transform.Translate(Vector3.forward * _speed * _vertical * 
            Time.deltaTime);

    }

    private void Turn()
    {

        transform.Rotate(Vector3.up * _turnSpeed * _horizontal * 
            Time.deltaTime);

    }

}
