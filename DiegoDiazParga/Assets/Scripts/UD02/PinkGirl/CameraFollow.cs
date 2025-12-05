using UnityEngine;

public class CamerasFollow : MonoBehaviour
{
    //Zona de variables globales
    [SerializeField] 
    private Transform _target;

    [Header("Vectors")]
    [SerializeField]
    private float _smoothing;
    [SerializeField]
    private Vector3 _offset;


    // Start is called once before the first execution of Update
    // after the MonoBehaviour is created
    void Start()
    {

        _offset = transform.position - _target.position;

    }

    private void LateUpdate()
    {
        
        Vector3 desiredPosition = _target.position + _offset;

        transform.position = Vector3.Lerp(transform.position, 
            desiredPosition, _smoothing * Time.deltaTime);

    }
}