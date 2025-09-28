using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float damage = 25f;

    private void OnCollisionEnter(Collision collision)
    {
        GameObject hitObject = collision.gameObject;

        // Dacă lovește un inamic
        if (hitObject.CompareTag("Enemy"))
        {
            EnemyAI enemy = hitObject.GetComponent<EnemyAI>();
            if (enemy != null)
            {
                enemy.TakeDamage((int)damage);
            }
            CreateBulletImpactEffect(collision, true);
        }
        else
        {
            // Dacă lovește altceva (ground, wall, target)
            CreateBulletImpactEffect(collision, false);
        }

        Destroy(gameObject);
    }

    void CreateBulletImpactEffect(Collision collision, bool isEnemy)
    {
        ContactPoint contact = collision.contacts[0];

        GameObject impact = Instantiate(
            GlobalReferences.Instance.bulletImpactEffectPrefab,
            contact.point,
            Quaternion.LookRotation(contact.normal)
        );

        // Doar pentru inamici atașăm efectul la obiect
        if (isEnemy)
            impact.transform.SetParent(collision.transform);

        // Particula va rula în World Space (verifică prefab-ul!)
        ParticleSystem ps = impact.GetComponent<ParticleSystem>();
        if (ps != null)
        {
            var main = ps.main;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
        }
    }
}
