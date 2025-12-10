using UnityEngine;

public class MissZone : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Food"))
        {
            GameManager.Instance.LoseLife();
            try
            {
                Destroy(other.gameObject);
            }
            catch
            {}
        }
    }
}
