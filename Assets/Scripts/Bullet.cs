using Unity.VisualScripting;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField]
    private float forwardspeed = 20f;

    [SerializeField]
    private float lifetime = 10f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() { }

    // Update is called once per frame
    void Update()
    {
        transform.position += (transform.up * forwardspeed )* Time.deltaTime; // Move the bullet forward

        // Destroy the bullet after 2 seconds to prevent memory leaks
        Destroy(gameObject, 10f);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Asteroid"))
        {
            Destroy(gameObject); // Destroy the bullet on collision with an asteroid
        }
    }
}
