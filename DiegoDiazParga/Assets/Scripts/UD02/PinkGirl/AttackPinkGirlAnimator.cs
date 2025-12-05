using UnityEngine;

public class AttackPinkGirlAnimator : MonoBehaviour
{

    //Zona de variables globales
    private Animator _anim;
    [SerializeField]
    private Collider _colliderAttack;

    private void Awake()
    {

        _anim = GetComponent<Animator>();

    }

     // Update is called once per frame
    void Update()
    {

        InputAttack();
        
    }

    //Si el player clica en el boton del ratón izquierdo se
    //lanza el método Attack
    private void InputAttack()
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
    private void EnableCollider()
    {
                
        _colliderAttack.enabled = true;

    }

    //Se desactiva el collider cuando la animación de ataque
    //pasa por el segundo 0:13
    private void DisableCollider()
    {
                
        _colliderAttack.enabled = false;

    }

}
