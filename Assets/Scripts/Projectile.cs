using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float stunDuration = 2f;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            EnemyMovement enemy = collision.gameObject.GetComponent<EnemyMovement>();

            if (enemy != null)
            {
                enemy.StunEnemy(stunDuration);
            }

            Destroy(gameObject);
        }
    }
}