using UnityEngine;

public class AttackAlaricoAnimator : MonoBehaviour
{

    //Zona de variable globales
    private Animator _anim;
    [SerializeField]
    private Collider _colliderAttack;

    void Awake()
    {
        
        _anim = GetComponent<Animator>();

    }

    // Update is called once per frame
    void Update()
    {

        InputsPlayer();

    }

    //Si el player clica en el boton del ratón izquierdo se
    //lanza el método Attack
    private void InputsPlayer()
    {

        if(Input.GetMouseButtonDown(0))
        {

            Attack();

        }

    }

    private void Attack()
    {

        //Activamos el trigger Attack que desencadena la animación de ataque
        _anim.SetTrigger("Attack");

    }

    //Se activa el collider cuando la animación de ataque
    //pasa por el segundo 0:06
    private void OnEnableCollider()
    {

        _colliderAttack.enabled = true;

    }

    //Se desactiva el collider cuando la animación de ataque
    //pasa por el segundo 0:13
    private void OnDisableCollider()
    {

        _colliderAttack.enabled = false;

    }

}
