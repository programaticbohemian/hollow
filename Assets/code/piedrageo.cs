using UnityEngine;
using System.Collections;

public class piedrageo : MonoBehaviour
{
    [SerializeField] private int vidaMaxima = 3;
    private int vidaActual;
    [SerializeField] private GameObject muertePrefab;
    [SerializeField] private int cantidadDeObjetos = 1;
    [SerializeField] private float radioDeDispersión = 3f;
    SpriteRenderer spriteRenderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        vidaActual = vidaMaxima;
        spriteRenderer = GetComponent<SpriteRenderer>();

    }


    public void RecibirDaño()
    {
        ajolopesos();
        StartCoroutine(Parpadeo());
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

    private void Morir()
    {
        if (muertePrefab != null)
        {
            for (int i = 0; i < cantidadDeObjetos; i++)
            {
                ajolopesos();
            }
        }

        Destroy(gameObject);
    }

    private void ajolopesos()
    {
        // Genera una posición aleatoria alrededor del personaje
        Vector2 offset = Random.insideUnitCircle * radioDeDispersión;
        Vector3 posicionSpawn = transform.position + new Vector3(offset.x, offset.y, 0f);

        Instantiate(muertePrefab, posicionSpawn, Quaternion.identity);

    }
}
