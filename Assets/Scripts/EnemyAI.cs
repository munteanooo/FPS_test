using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public int HP = 50;
    public Player player; // legăm jucătorul în Inspector

    public void TakeDamage(int damage)
    {
        HP -= damage;

        if (HP <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (player != null)
            player.OnEnemyKilled();

        Destroy(gameObject); // ștergem inamicul
    }
}
