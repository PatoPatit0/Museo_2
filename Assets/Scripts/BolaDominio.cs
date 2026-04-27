using UnityEngine;
using UnityEngine.UI;

public class BolaDominio : MonoBehaviour
{
    [Header("Fuerza")]
    public float fuerza = 10f;
    public ForceMode modoFuerza = ForceMode.Impulse;

    [Header("UI")]
    public Text textoModo;

    private Rigidbody rb;

    [Header("Extra - detener bola")]
    private bool jugadorCerca = false;
    private bool detener = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
       
        if (textoModo != null)
        {
            textoModo.text = "ForceMode: " + modoFuerza.ToString();
        }

    
        if (Input.GetKeyDown(KeyCode.Alpha1))
            modoFuerza = ForceMode.Force;

        if (Input.GetKeyDown(KeyCode.Alpha2))
            modoFuerza = ForceMode.Impulse;

        if (Input.GetKeyDown(KeyCode.Alpha3))
            modoFuerza = ForceMode.VelocityChange;

        if (Input.GetKeyDown(KeyCode.Alpha4))
            modoFuerza = ForceMode.Acceleration;

     
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(Vector3.right * fuerza, modoFuerza);
        }

   
        if (jugadorCerca && Input.GetKeyDown(KeyCode.Q))
        {
            detener = true;
        }

        if (detener)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.useGravity = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorCerca = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorCerca = false;
        }
    }
}
