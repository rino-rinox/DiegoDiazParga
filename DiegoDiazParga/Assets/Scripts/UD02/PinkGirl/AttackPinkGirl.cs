using UnityEngine;

public class AttackPinkGirl : MonoBehaviour
{
    [Header("Elementos")]
    [SerializeField]
    private Transform _posRot;
    [SerializeField]
    private GameObject _ball;

    [Header("Physics")]
    [SerializeField]
    private float _thrustY;
    [SerializeField] 
    private float _thrustZ;
    
    // Update is called once per frame
    void Update()
    {

        InputCreateBalls();

    }

    private void InputCreateBalls()
    {

        if(Input.GetMouseButtonDown(0))
        {

            CreateBalls();

        }

    }

    private void CreateBalls()
    {
     
        //Instanciamos un clon de la bola en el PosRot
        GameObject cloneBall = Instantiate(_ball, _posRot.position, _posRot.rotation);

        //Cogemos el RG del clon de la bola
        Rigidbody rbCloneBall = cloneBall.GetComponent<Rigidbody>();

        //Añadimos las fuerzas al clon
        rbCloneBall.AddForce(Vector3.up * _thrustY);
        rbCloneBall.AddForce(transform.forward * _thrustZ);

    }
}
