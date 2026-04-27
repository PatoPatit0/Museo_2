using UnityEngine;
using System.Collections;

public class S_Movement : MonoBehaviour
{
    public float forceAmount = 10f;
    public float torqueForce = 10f;
    public AudioSource audioBall;

    Vector3 fDirection = new Vector3(1, 0, 0);
    private Rigidbody rb;

    private bool moveBall = false;
    private bool pauseBall = false;
    private bool playerNear = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioBall = GetComponent<AudioSource>();
    }

    void Update()
    {
        
        if (playerNear && Input.GetKeyDown(KeyCode.Space))
        {
            moveBall = true;
            rb.AddForce(fDirection * forceAmount, ForceMode.Impulse);

            if (audioBall != null)
                audioBall.Play();
        }

     
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!pauseBall)
            {
                Time.timeScale = 0f;
                pauseBall = true;
                AudioListener.pause = true;
            }
            else
            {
                Time.timeScale = 1f;
                pauseBall = false;
                AudioListener.pause = false;
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
      
        if (other.CompareTag("Player"))
        {
            playerNear = true;
        }

     
        if (other.CompareTag("TorqueZone") && moveBall)
        {
            StartCoroutine(Torque());
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = false;
        }
    }

    IEnumerator Torque()
    {
        float timer = 0f;

        
        while (timer < 5f)
        {
            rb.AddTorque(Vector3.forward * torqueForce);
            timer += Time.deltaTime;
            yield return null;
        }

      
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

       
        yield return new WaitForSeconds(3f);

        timer = 0f;

    
        while (timer < 5f)
        {
            rb.AddTorque(Vector3.forward * torqueForce);
            timer += Time.deltaTime;
            yield return null;
        }
    }
}
