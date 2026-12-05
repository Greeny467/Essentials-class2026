using System.Collections.Generic;
using UnityEngine;

public class AttackHitbox : MonoBehaviour
{
    public int damage = 1;
    public float knockbackForce = 8f;
    public LayerMask targetLayers; // Set to "Enemy" on Player, and "Player" on Enemy

    private HashSet<Collider2D> hitTargets = new HashSet<Collider2D>();

    void OnEnable()
    {
        hitTargets.Clear();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // 1. Check layer
        if (((1 << other.gameObject.layer) & targetLayers) == 0) return;

        // 2. Prevent double hits in one swing
        if (hitTargets.Contains(other)) return;
        hitTargets.Add(other);

        // 3. Apply damage and knockback
        if (other.TryGetComponent(out IDamageable target))
        {
            Vector2 knockbackDir = (other.transform.position - transform.root.position).normalized;
            target.TakeDamage(damage, knockbackDir, knockbackForce);
        }
        
        Debug.Log($"{transform.root.name} hit {other.name}!");
    }
}

public interface IDamageable
{
    void TakeDamage(int amount, Vector2 knockbackDirection, float knockbackForce);
}
