using UnityEngine;

public class hitbox : MonoBehaviour
{


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemigo"))
        {
            Debug.Log("Golpeaste al enemigo!");

            crow enemigo = collision.GetComponent<crow>();
            if (enemigo != null)
            {
                enemigo.RecibirDaño();
            }

            if (enemigo != null)
            {
                enemigo.TomarDaño(1); // Aplica 1 punto de daño
            }

            vlgyy vgly = collision.GetComponent<vlgyy>();
            if (vgly != null)
            {
                vgly.RecibirDaño();
            }

            if (vgly != null)
            {
                vgly.TomarDaño(1); // Aplica 1 punto de daño
            }

            piedrageo pg = collision.GetComponent<piedrageo>();
            if (pg != null)
            {
                pg.RecibirDaño();
            }

            if (pg != null)
            {
                pg.TomarDaño(1); // Aplica 1 punto de daño
            }

        }
    }
}
