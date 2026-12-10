/**************************************************************
 * This script is attached to the player.
 * It steers the player toward a held mouse click and spawns an
 * explosion before destroying the player on collision.
 *
 * YourName
 * December 9, 2026 v1.0
 **************************************************************/
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float thrustForce = 2.5f;
    [SerializeField] private GameObject explosionEffect;

    private Rigidbody2D playerRB;
    private AudioSource audioSource;
    private bool isDestroyed;

    private void Start()
    {
        playerRB = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        MovePlayerToMouse();
    }

    private void MovePlayerToMouse()
    {
        if (Mouse.current == null || !Mouse.current.leftButton.isPressed)
        {
            if (audioSource.isPlaying)
            {
                audioSource.Stop();
            }
            return;
        }

        if (!audioSource.isPlaying)
        {
            audioSource.Play();
        }

        // Calculate mouse direction.
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
        Vector2 direction = ((Vector2)(mousePos - transform.position)).normalized;

        // Move player in the direction of the mouse.
        transform.up = direction;
        playerRB.AddForce(direction * thrustForce);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDestroyed)
        {
            return;
        }

        isDestroyed = true;
        if (explosionEffect != null)
        {
            Instantiate(explosionEffect, transform.position, transform.rotation);
        }

        GameManager.gameOver = true;
        Destroy(gameObject);
    }
}
