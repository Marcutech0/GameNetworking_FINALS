using UnityEngine;

public class CoinHandler : MonoBehaviour
{
    public int scoreValue = 10;

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            player.AddScore(scoreValue);
            Destroy(gameObject);
        }
    }
}
