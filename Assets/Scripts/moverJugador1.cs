using UnityEngine;
using UnityEngine.InputSystem;

public class moverJugador : MonoBehaviour
{
    private Material m_Material;
    private Color colorEnd = Color.yellow;
    private Color colorStart = Color.blue;
    private Vector3 respawnPoint;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    public float velocidad = 5f;
    public float fuerza = 10f;
    public PelotaDerrota pelotaScript;


    float duration = 10.0f;
    Renderer rend;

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
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        m_Material = GetComponent<Renderer>().material;
        rend = GetComponent<Renderer>();
        respawnPoint = transform.position;
        m_Material.color = colorStart;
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
        moveInput = Keyboard.current != null ? new Vector2(
            (Keyboard.current.dKey.isPressed ? 1 : 0) - (Keyboard.current.aKey.isPressed ? 1 : 0),
            0
        ) : Vector2.zero;


        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerza);

            m_Material.color = colorEnd;
        }

        if (Keyboard.current.spaceKey.wasReleasedThisFrame)
        {
            m_Material.color = colorStart;
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput.x * velocidad, rb.linearVelocity.y);
    }
}
