using UnityEngine;

public class DealDamageToEnemy : MonoBehaviour
{
    public float damage = 34f; 
    public float range = 5f;
    public LayerMask enemyLayer;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
            if (Physics.Raycast(ray, out var hit, range, enemyLayer))
            {
                var enemy = hit.collider.GetComponent<EnemyAI>();
                if (enemy != null) enemy.TakeDamage((int)damage);
            }
        }
    }
}
