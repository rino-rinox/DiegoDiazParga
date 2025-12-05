using UnityEngine;

public class MovementAlarico : MonoBehaviour
{

    //Zona de variables globales
    [Header("Movement Speed")]
    [SerializeField]
    private float _speed;
    [SerializeField]
    private float _turnSpeed;

    private float _horizontal;
    private float _vertical;

    private Animator _anim;

    [Header("Raycast")]
    private Ray _ray;
    private RaycastHit _hit;
    [SerializeField]
    private float _rayLenght;
    [SerializeField]
    private LayerMask _rayMask;

    [Header("Jump")]
    private Rigidbody _rb;
    [SerializeField]
    private float _forceJump;
    private bool _isGrounded;
    private bool _canJump;
        
    private void Awake()
    {
        
        _anim = GetComponent<Animator>();
        _rb = GetComponent<Rigidbody>();

    }

    private void FixedUpdate()
    {

        //Lanzamos un raycast para detectar donde se encunetra el personaje
        LaunchRaycast();
        if(_canJump == true)
        {

            Jump();
            _canJump = false;

        }

    }

    // Update is called once per frame
    void Update()
    {

        InputsPlayer();
        Move();
        Turn();
        Animating();
        CanJump();

    }

    //Si el personaje esta dentro del rango del rango del raycast activamos
    //el salto
    private void CanJump()
    {

        if(Input.GetKeyDown(KeyCode.Space) && _isGrounded == true)
        {

            _canJump = true;

        }

    }

    //Lanzamos el raycast para saber si estamos tocando suelo    
    private void LaunchRaycast()
    {

        _ray.origin = transform.position;
        _ray.direction = -transform.up;

        if(Physics.Raycast(_ray , out _hit , _rayLenght , _rayMask))
        {

            _isGrounded = true;

        } else
        {

            _isGrounded = false;

        }

        //Dibujamos el raycast
        Debug.DrawRay(_ray.origin , _ray.direction * _rayLenght , Color.red);

    }

    //Añadimos una fuerza al rigidbody hacia arriba
    private void Jump()
    {

        _rb.AddForce(Vector3.up * _forceJump);

    }

    //Activamos la animacion de movimiento
    private void Animating()
    {

        if(_vertical != 0)
        {

            _anim.SetBool("IsMoving" , true);
            
        } else
        {

            _anim.SetBool("IsMoving" , false);

        }

    }

    private void Turn()
    {

        transform.Rotate(Vector3.up * _turnSpeed * _horizontal * 
            Time.deltaTime);

    }

    private void Move()
    {

        transform.Translate(Vector3.forward * _speed * _vertical * 
            Time.deltaTime);

    }

    //Detectamos la tecla que pulsa el jugador
    private void InputsPlayer()
    {

        _horizontal = Input.GetAxis("Horizontal");
        _vertical = Input.GetAxis("Vertical");

    }

}
