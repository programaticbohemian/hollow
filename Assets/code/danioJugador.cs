using UnityEngine;

public class danioJugador : MonoBehaviour
{
    [SerializeField] private float fuerzaEmpuje = 10f;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Golpeaste al Player!");

            Rigidbody2D enemigoRb = collision.GetComponent<Rigidbody2D>();
            if (enemigoRb != null)
            {
                // Calcula la dirección opuesta al golpe
                Vector2 direccion = (collision.transform.position - transform.position).normalized;
                enemigoRb.AddForce(direccion * fuerzaEmpuje, ForceMode2D.Impulse);
            }

            move jugador = collision.GetComponent<move>();
            if (jugador != null)
            {
                jugador.RecibirDaño();
            }

            
            if (jugador != null)
            {
                jugador.TomarDaño(1);
            }
        }
    }
}
