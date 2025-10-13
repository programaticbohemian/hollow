using UnityEngine;

public class geo : MonoBehaviour
{
    [SerializeField] private GameObject geoooo;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Tomaste un Geo");

            Destroy(geoooo);
        }
    }
}
