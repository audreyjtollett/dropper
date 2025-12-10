using UnityEngine;

public class Dropper : MonoBehaviour
{
    public GameObject[] dropItems;  // Prefabs to drop
    public float dropInterval = 2f; // Starts slow
    public float minDropInterval = 0.5f;
    public float difficultyIncreaseRate = 0.05f; // Speed increase

    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= dropInterval)
        {
            DropItem();
            timer = 0f;

            // Increase difficulty
            dropInterval = Mathf.Max(minDropInterval, dropInterval - difficultyIncreaseRate);
        }
    }

    void DropItem()
    {
        float xPos = Random.Range(-7f, 7f);
        Vector3 dropPos = new Vector3(xPos, transform.position.y, 0);

        Instantiate(dropItems[Random.Range(0, dropItems.Length)], dropPos, Quaternion.identity);
    }
}
