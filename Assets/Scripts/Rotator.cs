using UnityEngine;

public class Rotafor : MonoBehaviour
{
    public float velocidad = 50.0f; //velocidad de rotacion

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
       transform.Rotate(0, 0, velocidad * Time.deltaTime); //le decimos que el objeto se rote en el eje y, con la velocidad multiplicada por el tiempo entre frames, esto es para que la rotacion sea suave y no dependa de los frames
    }
}
