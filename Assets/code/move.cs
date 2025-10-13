using UnityEngine.InputSystem;
using UnityEngine;
using System.Collections;

public class move : MonoBehaviour
{
    [Header("Combate")]
    [SerializeField] private GameObject hitboxPrefab;
    [SerializeField] private Transform puntoAtaque;
    [SerializeField] private float duracionHitbox = 0.2f;

    [Header("Movimiento")]
    [SerializeField] private float jumpforce = 8f;
    [SerializeField] private float jumpHoldForce = 5f;
    [SerializeField] private float maxJumpHoldTime = 0.3f;
    private float jumpHoldTimer = 0f;
    private bool isJumping = false;

    [SerializeField] private float movespeed = 8f;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private SpriteRenderer spritea;
    [SerializeField] private BoxCollider2D boxCollider;

    private bool lado = true;

    [Header("Vida")]
    [SerializeField] private int vidaMaxima = 3;
    private int vidaActual;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spritea = GetComponent<SpriteRenderer>();
        vidaActual = vidaMaxima;
    }

    private void Update()
    {
        float moveInput = Input.GetAxis("Horizontal");

        // Movimiento horizontal
        if (Input.GetKey(KeyCode.A))
        {
            print(GR.text.izquierda);
            rb.AddForce(Vector2.left * movespeed);
        }
        if (Input.GetKey(KeyCode.D))
        {
            print(GR.text.derecha);
            rb.AddForce(Vector2.right * movespeed);
        }

        // Salto inicial
        if (Input.GetKeyDown(KeyCode.W) && boxCollider.enabled)
        {
            print(GR.text.Arriba);
            rb.AddForce(Vector2.up * jumpforce, ForceMode2D.Impulse);
            isJumping = true;
            jumpHoldTimer = 0f;
        }

        // Salto sostenido
        if (Input.GetKey(KeyCode.W) && isJumping)
        {
            if (jumpHoldTimer < maxJumpHoldTime)
            {
                rb.AddForce(Vector2.up * jumpHoldForce * Time.deltaTime, ForceMode2D.Force);
                jumpHoldTimer += Time.deltaTime;
            }
            else
            {
                isJumping = false;
            }
        }

        if (Input.GetKeyUp(KeyCode.W))
        {
            isJumping = false;
        }

        // Movimiento vertical adicional
        if (Input.GetKeyDown(KeyCode.S))
        {
            print(GR.text.Abajo);
            rb.AddForce(Vector2.down * movespeed);
        }

        // Ataque
        if (Input.GetKeyDown(KeyCode.F))
        {
            Atacar();
        }

        // Flip visual
        if (moveInput < 0 && lado)
        {
            Flip();
        }
        else if (moveInput > 0 && !lado)
        {
            Flip();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(GR.Tags.Ground))
        {
            boxCollider.enabled = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        boxCollider.enabled = false;
    }

    void Flip()
    {
        lado = !lado;
        spritea.flipX = !spritea.flipX;
    }

    private void Atacar()
    {
        Vector3 posicion = puntoAtaque.position;
        GameObject hitbox = Instantiate(hitboxPrefab, posicion, Quaternion.identity);

        if (!lado)
        {
            Vector3 escala = hitbox.transform.localScale;
            escala.x *= -1;
            hitbox.transform.localScale = escala;
        }

        Destroy(hitbox, duracionHitbox);
    }

    public void TomarDaño(int cantidad)
    {
        vidaActual -= cantidad;
        RecibirDaño();

        if (vidaActual <= 0)
        {
            Morir();
        }
    }

    private void Morir()
    {
        // Aquí puedes agregar animación, sonido, partículas, etc.
        Destroy(gameObject);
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
            spritea.enabled = false;
            yield return new WaitForSeconds(intervalo);
            spritea.enabled = true;
            yield return new WaitForSeconds(intervalo);
        }
    }
}