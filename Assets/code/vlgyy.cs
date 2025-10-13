using Unity.VisualScripting;
using UnityEngine;
using System.Collections;


public class vlgyy : MonoBehaviour
{
    public enum Estado { Idle, Follow, Stop }
    private Estado estadoActual = Estado.Idle;



    Rigidbody2D rb;
    SpriteRenderer spriteRenderer;

    [Header("Movimiento")]
    [SerializeField] private float velocidad = 3f;
    [SerializeField] private float rangoDeteccion = 5f;
    [SerializeField] private float rangoCancelacion = 7f;
    [SerializeField] private Transform jugador;


    private int vidaActual;
    [SerializeField] private int vidaMaxima = 3;

    [SerializeField] private GameObject muertePrefab;
    [SerializeField] private int cantidadDeObjetos = 3;
    [SerializeField] private float radioDeDispersión = 1f;


    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        vidaActual = vidaMaxima;

    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float distancia = Vector2.Distance(transform.position, jugador.position);
        switch (estadoActual)
        {
            case Estado.Idle:
                if (distancia < rangoDeteccion)
                {
                    estadoActual = Estado.Follow;
                }
                break;

            case Estado.Follow:
                if (distancia > rangoCancelacion)
                {
                    estadoActual = Estado.Stop;
                }
                else
                {
                    Vector2 direccion = (jugador.position - transform.position).normalized;
                    rb.linearVelocity = direccion * velocidad;
                    // Flip visual usando SpriteRenderer
                    if (direccion.x < 0)
                    {
                        spriteRenderer.flipX = false;
                    }
                    else if (direccion.x > 0)
                    {
                        spriteRenderer.flipX = true;
                    }


                }
                break;

            case Estado.Stop:
                rb.linearVelocity = Vector2.zero;
                if (distancia < rangoDeteccion)
                {
                    estadoActual = Estado.Follow;
                }
                break;
        }
    }

    public void RecibirDaño()
    {
        StartCoroutine(Parpadeo());
    }

    private IEnumerator Parpadeo()
    {
        int repeticiones = 5;
        float intervalo = 0.1f;

        for (int i = 0; i < repeticiones; i++)
        {
            spriteRenderer.enabled = false;
            yield return new WaitForSeconds(intervalo);
            spriteRenderer.enabled = true;
            yield return new WaitForSeconds(intervalo);
        }
    }

    public void TomarDaño(int cantidad)
    {
        vidaActual -= cantidad;
        RecibirDaño(); // Parpadeo visual

        if (vidaActual <= 0)
        {
            Morir();
        }
    }

    private void Morir()
    {
        if (muertePrefab != null)
        {
            for (int i = 0; i < cantidadDeObjetos; i++)
            {
                // Genera una posición aleatoria alrededor del personaje
                Vector2 offset = Random.insideUnitCircle * radioDeDispersión;
                Vector3 posicionSpawn = transform.position + new Vector3(offset.x, offset.y, 0f);

                Instantiate(muertePrefab, posicionSpawn, Quaternion.identity);

            }
        }

        Destroy(gameObject);
    }
}
