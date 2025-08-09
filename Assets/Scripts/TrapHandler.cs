using UnityEngine;

public class TrapHandler : MonoBehaviour
{
    public int damageAmount = 10; 
    private void OnCollisionEnter2D(Collision2D collision)
    {
        PlayerController player = collision.gameObject.GetComponent<PlayerController>();
        if (player != null)
        {
            player.TakeDamage(damageAmount);
            Debug.Log($"Player took {damageAmount} damage from {gameObject.name}");
        }
    }
}
