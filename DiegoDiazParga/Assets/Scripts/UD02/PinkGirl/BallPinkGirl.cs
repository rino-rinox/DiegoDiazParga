using UnityEngine;

public class BallPinkGirl : MonoBehaviour
{

    [SerializeField]
    private Material _mat;

    /*private void OnCollisionEnter(Collision infoCollision)
    {

        Debug.Log("He colisionado " + infoCollision.gameObject.name);

        //Voy a ver si estoy chocando con el cubo
        //Accedo al "collider" del objeto con el que está chocando la bala y miro
        //si la etiqueta es igual a la de "enemy".
        if(infoCollision.collider.CompareTag("Enemy"))
        {

            //Cambio el material del cubo
            //Accedo a su componente "Renderer" y a su propiedad "material"
            infoCollision.gameObject.GetComponent<Renderer>().material = _mat;

        }

    }*/

    private void OnTriggerEnter(Collider infoAccess)
    {
        
        Debug.Log("Estoy colisionando " +  infoAccess.gameObject.name);

        if(infoAccess.CompareTag("Enemy"))
        {

            //Este "infoAccess" está haciendo referencia al cubo
            Destroy(infoAccess.gameObject);

        }

    }
}
