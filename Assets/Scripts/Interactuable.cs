using UnityEngine;



public class Interactuable : MonoBehaviour
{
    public GameObject prefab;
    public Transform spawnPoint;

    private GameObject clon;
    private bool puedeInteractuar = false;

    void Update()
    {
        if (!puedeInteractuar) return;

        if (Input.GetKeyDown(KeyCode.F))
        {
            if (clon == null)
            {
                clon = Instantiate(prefab, spawnPoint.position, spawnPoint.rotation);
            }
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (clon != null)
            {
                Destroy(clon);
                clon = null;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            puedeInteractuar = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            puedeInteractuar = false;
        }
    }
}
