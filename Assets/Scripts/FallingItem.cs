using UnityEngine;

public class FallingItem : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.AddPoint();
            Destroy(gameObject);
        }
    }
}
