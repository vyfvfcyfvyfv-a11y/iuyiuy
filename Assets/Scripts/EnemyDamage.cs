using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    public float damage = 10f;
    public float attackInterval = 1f;

    private float nextAttackTime;

    void OnTriggerStay(Collider other)
    {
        if (Time.time < nextAttackTime)
            return;

        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerHealth>()?.TakeDamage(damage);
            nextAttackTime = Time.time + attackInterval;
        }
    }
}
