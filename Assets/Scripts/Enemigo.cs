using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class Enemigo : MonoBehaviour
{
    private NavMeshAgent navMeshAgent;
    private esfera player;
    void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>(); //busca el componente de navmesh en el mismo componente
        player = FindAnyObjectByType<esfera>(); //busca el objeto en todo los gameobjects, esto es muy lento y no es recomendado
        
    }

    // Update is called once per frame
    void Update()
    {
        navMeshAgent.destination = player.transform.position; //el destino del enemigo es la posicion de el jugador
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("EsferaPlayer"))
        {
            Debug.Log("Colision con el jugador");
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
