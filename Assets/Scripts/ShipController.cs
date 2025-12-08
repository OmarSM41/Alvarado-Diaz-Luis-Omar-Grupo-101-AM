using UnityEngine;
using UnityEngine.InputSystem;

public class ShipController : MonoBehaviour
{
    public float thrustForce = 100f;
    public float lateralForce = 50f;
    public Renderer thrusterRenderer;
    public Color activeColor = Color.yellow;

    public Color inactiveColor = Color.blue;

    private Rigidbody2D rb;
    private Vector3 respawnPoint;
    public PelotaDerrota pelotaScript;

    private Color initialColor;
    
    private float horizontalInput;
    private bool isThrusting = false;


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("ZonaDeMuerte"))
        {
            ResetearPosicion();
            if (pelotaScript != null)
            {
                pelotaScript.ResetearPosicion();
            }
        }
    }

    public void ResetearPosicion()
    {
        transform.position = respawnPoint;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        respawnPoint = transform.position;

        if (thrusterRenderer != null)
        {
            initialColor = inactiveColor;
            thrusterRenderer.material.color = initialColor;
        }
        else
        {
            Debug.LogError("Error");
        }

        GameObject pelotaObjeto = GameObject.FindWithTag("Pelota");
        
        if (pelotaObjeto != null)
        {
            pelotaScript = pelotaObjeto.GetComponent<PelotaDerrota>();
        }

        if (pelotaScript == null)
        {
            Debug.LogError("Error: No se pudo encontrar 'PelotaDerrota'.");
        }
    }

    void Update()
    {
        if (thrusterRenderer != null)
        {
            if (isThrusting)
            {
                thrusterRenderer.material.color = activeColor;
            }
            else
            {
                thrusterRenderer.material.color = initialColor;
            }
        }
    }

    void FixedUpdate()
    {
        rb.AddForce(Vector2.right * horizontalInput * lateralForce * Time.fixedDeltaTime, ForceMode2D.Force);
        if (isThrusting)
        {
            rb.AddForce(Vector2.up * thrustForce * Time.fixedDeltaTime, ForceMode2D.Force);
        }
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        horizontalInput = context.ReadValue<float>();
        Debug.Log("Movimiento horizontal recibido: " + horizontalInput);
    }

    public void OnThrust(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            isThrusting = true;
        }

        if (context.canceled)
        {
            isThrusting = false;
        }
    }
}
