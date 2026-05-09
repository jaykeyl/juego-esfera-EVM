using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
public class esfera : MonoBehaviour
{
    public Rigidbody rb;
    public float velocidad = 10.0f;
    public AudioSource soundCollectible;
    
    void Start() // se inicia al inicio del script, se ejecuta una sola vez
    {
        rb = GetComponent<Rigidbody>(); //le decimos que busque un componente en el GameObject actual, 
        rb.useGravity = true; //le estamos diciendo vas a tener gravedad

    }

    // Update is called once per frame
    void Update() // se ejecuta depende de los frames,
    {
       
    }
    private void FixedUpdate()
    {
        float movimientoHorizontal = Input.GetAxis("Horizontal"); //le decimos que el movimiento horizontal va a ser igual a lo que el usuario ingrese en el teclado, en este caso las flechas o a y d
        float movimientoVertical = Input.GetAxis("Vertical"); //le decimos que el movimiento vertical va a ser igual a lo que el usuario ingrese en el teclado, en este caso las flechas o w y s
        
        Vector3 direccion = new Vector3(movimientoHorizontal, 0.0f, movimientoVertical); //le decimos que la direccion va a ser un vector3, con el movimiento horizontal en x, y en 0 y z en 0
        if (direccion.magnitude > 1)
        {
            direccion = direccion.normalized; //le decimos que si la magnitud de la direccion es mayor a 1, entonces normaliza la direccion, esto es para evitar que el movimiento sea mas rapido cuando se mueve en diagonal
        }


        Vector3 movimiento = new Vector3(direccion.x * velocidad, rb.linearVelocity.y, direccion.z * velocidad); //le decimos que el movimiento va a ser un vector3, con el movimiento horizontal en x, y en 0 y z en 0

        //Debug.Log("mov. magnitud: " + movimiento.magnitude);

        rb.linearVelocity = movimiento; //el rigidbody que su componente lineal de velocidad sea su movimeito
    }


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("KillBox"))
        {
            //Debug.Log("Trigger killbox");
            //Destroy(gameObject); //le decimos que destruya el objeto que colisiono con el trigger, en este caso la esfera
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); //le decimos que cargue la escena actual, esto es para reiniciar el nivel
        }
    }

    private void OnTriggerEnter(Collider other) //solo detect acuando hemos entrado en un collider
    {
        if (other.CompareTag("Collectible"))
        {
            Debug.Log("Trigger collectible");
            GameManager.Instance.AddCollectibles(); //le decimos que llame a la funcion AddCollectibles del GameManager, esto es para aumentar el contador de collectibles
            soundCollectible.Play();
            Destroy(other.gameObject); //le decimos que destruya el objeto que colisiono con el trigger, en este caso el collectible

        }

    }


}
