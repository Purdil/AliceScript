using UnityEngine;

public class Spik : MonoBehaviour
{
    [SerializeField] private Vector3 reSpwnPoint;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
           
            collision.gameObject.transform.position = reSpwnPoint;
        }
    }
}
