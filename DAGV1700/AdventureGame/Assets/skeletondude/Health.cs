using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour, IDamageable
{
    [Header("Health / Bone Charges")]
    public int maxHealth = 18;      // 6 Bones * 3 charges = 18 (Set lower on enemies/props)
    public int startingHealth = 9;  // 3 Bones * 3 charges = 9
    public int currentHealth;

    [Header("Hit Flash")]
    public SpriteRenderer spriteRenderer; // Drag SpriteRenderer here (auto-finds if left empty)
    public Color hitFlashColor = Color.red;
    public float hitFlashDuration = 0.12f;

    [Header("Events")]
    public UnityEvent<int, int> onHealthChanged;
    public UnityEvent onDamage;           // Hook up particles, hit sounds, camera shake here!
    public UnityEvent onDeath;

    private CharacterMotor motor;
    private Color originalColor;
    private Coroutine flashRoutine;

    void Awake()
    {
        currentHealth = Mathf.Clamp(startingHealth, 0, maxHealth);
        motor = GetComponent<CharacterMotor>();

        // Auto-grab the SpriteRenderer on this object or its children if not assigned
        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;
    }

    void Start()
    {
        onHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void TakeDamage(int amount, Vector2 knockbackDir, float knockbackForce)
    {
        if (currentHealth <= 0) return;

        currentHealth = Mathf.Clamp(currentHealth - amount, 0, maxHealth);
        onHealthChanged?.Invoke(currentHealth, maxHealth);
        onDamage?.Invoke();

        // Trigger the color flash
        if (spriteRenderer != null)
        {
            if (flashRoutine != null) StopCoroutine(flashRoutine);
            flashRoutine = StartCoroutine(HitFlashRoutine());
        }

        // Apply knockback if this object has a CharacterMotor
        if (motor != null && knockbackForce > 0)
        {
            motor.ApplyKnockback(knockbackDir * knockbackForce, 0.15f);
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(int amount)
    {
        if (currentHealth <= 0) return;
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
        onHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public bool IsFullHealth()
    {
        return currentHealth >= maxHealth;
    }

    private IEnumerator HitFlashRoutine()
    {
        spriteRenderer.color = hitFlashColor;
        yield return new WaitForSeconds(hitFlashDuration);
        spriteRenderer.color = originalColor;
        flashRoutine = null;
    }

    private void Die()
    {
        // Reset color before firing death events in case death triggers an animation/corpse
        if (spriteRenderer != null)
            spriteRenderer.color = originalColor;

        onDeath?.Invoke();
        Destroy(gameObject);
    }
}
