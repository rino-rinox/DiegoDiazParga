using UnityEngine;

public class EnemyPinkGirl : MonoBehaviour
{
    private void OnTriggerEnter(Collider infoAccess)
    {

        //Si el collider que atraviesa al GO tiene el tag
        //"AttackPlayer" se destruye este mismo
        if(infoAccess.CompareTag("AttackPlayer"))
        {

            Destroy(gameObject);

        }

    }
}
