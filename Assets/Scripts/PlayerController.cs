using UnityEngine;
using TMPro;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 12f;
    public int maxHealth = 100;
    public int health;
    public int score;

    public TextMeshProUGUI healthText;
    public TextMeshProUGUI scoreText;
    public ApiManager apiManager; 
    private Rigidbody2D rb;
    private bool isGrounded = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        health = maxHealth;
        score = 0;
        UpdateUI();
    }

    void Update()
    {
        Move();
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            Jump();
        }
    }

    void Move()
    {
        float moveInput = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);
    }

    void Jump()
    {
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        isGrounded = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        if (health < 0) health = 0;
        UpdateUI();

        if (apiManager != null)
        {
            PlayerData dataToSave = new PlayerData
            {
                playerName = "YourPlayerName", 
                playerHealth = health,
                score = score,
                playerPosition = new Position
                {
                    X = transform.position.x,
                    Y = transform.position.y,
                    Z = transform.position.z
                }
            };

            apiManager.StartCoroutine(apiManager.SavePlayerData(dataToSave));
        }
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateUI();

        if (apiManager != null)
        {
            PlayerData dataToSave = new PlayerData
            {
                playerName = "YourPlayerName",
                playerHealth = health,
                score = score,
                playerPosition = new Position
                {
                    X = transform.position.x,
                    Y = transform.position.y,
                    Z = transform.position.z
                }
            };

            apiManager.StartCoroutine(apiManager.SavePlayerData(dataToSave));
        }
    }


    public void UpdateUI()
    {
        healthText.text = "Health: " + health;
        scoreText.text = "Score: " + score;
    }
}
