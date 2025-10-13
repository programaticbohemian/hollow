using UnityEngine;
using System.Collections;

public class crow : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField]
    private float speed = 2f;
    public bool movingRight = true;
    [Header("Detección")]
    public Transform groundCheck;
    public Transform wallCheck;
    public float checkDistanceX = 1.5f;
    public float checkDistanceY = 0.7f;
    public LayerMask ayerMaskWall;
    private bool flipScheduled = false;
    [Header("Ataque")]
    [SerializeField] private int vidaMaxima = 3;
    private int vidaActual;
    [SerializeField] private GameObject muertePrefab;
    [SerializeField] private int cantidadDeObjetos = 3;
    [SerializeField] private float radioDeDispersión = 1f;

    Rigidbody2D rb;
    SpriteRenderer spriteRenderer;

    //
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        vidaActual = vidaMaxima;

    }


    void FixedUpdate()
    {
        float moveDir = movingRight ? 1f : -1f;
        rb.linearVelocity = new Vector2(moveDir * speed, rb.linearVelocity.y);

        bool hitWall = Physics.Raycast(wallCheck.position, movingRight ? Vector2.right : Vector2.left, checkDistanceX, ayerMaskWall);
        bool noGround = !Physics2D.Raycast(groundCheck.position, Vector2.down, checkDistanceY, ayerMaskWall);

        if ((hitWall || noGround) && !flipScheduled)
        {
            flipScheduled = true;
            Invoke("Flip", 2.0f);
        }

    }

    private void Update()
    {
        // Debug Rays
        Debug.DrawRay(wallCheck.position, (movingRight ? Vector2.right : Vector2.left) * checkDistanceX, Color.red);
        //CircleCast
        Debug.DrawRay(groundCheck.position, Vector2.down * checkDistanceY, Color.blue);

    }

    void Flip()
    {
        Debug.Log("Flip");
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        movingRight = !movingRight;
        spriteRenderer.flipX = !spriteRenderer.flipX;
        flipScheduled = false;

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
