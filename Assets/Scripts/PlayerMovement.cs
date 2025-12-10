using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 20f;
    private float screenLimit;

    void Start()
    {
        Camera cam = Camera.main;
        screenLimit = cam.ScreenToWorldPoint(new Vector3(Screen.width, 0, 0)).x - 1f;
    }

    void Update()
    {
        float move = Input.GetAxis("Horizontal") * speed * Time.deltaTime;
        transform.Translate(move, 0, 0);

        // Clamp movement
        transform.position = new Vector3(
            Mathf.Clamp(transform.position.x, -screenLimit, screenLimit),
            transform.position.y,
            0
        );
    }
}
