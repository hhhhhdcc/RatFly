using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RatController : MonoBehaviour
{
    public float jumpForce = 5.0f;
    public static RatController instance;

    // Biến tham chiếu đến script btnRetry
    public btnRetry btnRetryScript;

    private Rigidbody2D rb;
    private SpriteRenderer sr;

    public bool isStart = false;
    public bool isGameOver = false;
    public int score = 0;

    void Awake()
    {
        if (instance == null) instance = this;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        if (sr != null) sr.enabled = false;
        if (rb != null)
        {
            rb.simulated = false;
            rb.gravityScale = 1;
        }
    }

    void Update()
    {
        if (!isStart && Input.GetMouseButtonDown(0))
        {
            StartGame();
        }

        if (Input.GetMouseButtonDown(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began))
        {
            Jump();
        }
    }

    void StartGame()
    {
        isStart = true;
        if (sr != null) sr.enabled = true;
        if (rb != null) rb.simulated = true;
        Jump();
    }

    void Jump()
    {
        if (rb != null)
        {
            rb.velocity = new Vector2(0, 0);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isGameOver) return;
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Pipe"))
        {
            GameOver();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isGameOver) return;
        if (collision.CompareTag("PipeSpace"))
        {
            score += 1;
        }
    }

    void GameOver()
    {
        isGameOver = true;
        Debug.Log("GAME OVER!");

        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.simulated = false;
        }

        // Gọi hàm ShowButton bên script btnRetry
        if (btnRetryScript != null)
        {
            btnRetryScript.ShowButton();
        }
    }
}