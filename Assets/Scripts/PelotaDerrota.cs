using UnityEngine;

public class PelotaDerrota : MonoBehaviour
{
    private Vector2 respawnPoint;
    private Rigidbody2D rb;
    public ShipController jugadorScript;
    public void ResetearPosicion()
    {
        transform.position = respawnPoint;
        rb.linearVelocity = Vector2.zero;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("ZonaDeMuerte"))
        {
            transform.position = respawnPoint;
            rb.linearVelocity = Vector2.zero;
            if (jugadorScript != null)
            {
                jugadorScript.ResetearPosicion();
            }
        }


    }
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        respawnPoint = transform.position;
        GameObject jugadorObjeto = GameObject.FindWithTag("Player");
        if (jugadorObjeto != null)
        {
            jugadorScript = jugadorObjeto.GetComponent<ShipController>();
        }

        if (jugadorScript == null)
        {
            Debug.LogError("Error");
        }
    }

    void Update()
    {

    }
}
