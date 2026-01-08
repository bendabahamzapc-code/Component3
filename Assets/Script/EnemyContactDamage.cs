using UnityEngine;

public class EnemyContactDamage : MonoBehaviour
{
    private Stats enemyStats;

    void Start()
    {
        enemyStats = GetComponent<Stats>();
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        Stats playerStats = collision.gameObject.GetComponent<Stats>();

        if (playerStats != null)
        {
            playerStats.TakeDamage(enemyStats.damage);
        }
    }
}