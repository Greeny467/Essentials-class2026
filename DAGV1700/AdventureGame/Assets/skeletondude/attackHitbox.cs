using System.Collections.Generic;
using UnityEngine;

public class AttackHitbox : MonoBehaviour
{
    public int damage = 1;
    public LayerMask targetLayers; // Set to "Enemy" on Player, and "Player" on Enemy

    private HashSet<Collider2D> hitTargets = new HashSet<Collider2D>();

    // Automatically clears the hit list every time the hitbox is turned on
    void OnEnable()
    {
        hitTargets.Clear();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // 1. Check if the object is on a layer we are allowed to hit
        if (((1 << other.gameObject.layer) & targetLayers) == 0) return;

        // 2. Prevent hitting the same target twice in one swing
        if (hitTargets.Contains(other)) return;
        hitTargets.Add(other);

        // 3. Apply damage (Replace IDamageable with your own Health script if needed)
        if (other.TryGetComponent(out IDamageable target))
        {
            target.TakeDamage(damage);
        }
        
        Debug.Log($"{transform.root.name} hit {other.name}!");
    }
}

// Optional interface so any object (Player, Enemy, Breakable Crate) can take damage
public interface IDamageable
{
    void TakeDamage(int amount);
}
