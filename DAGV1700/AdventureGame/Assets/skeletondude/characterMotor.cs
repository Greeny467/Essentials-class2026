using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator))]
public class CharacterMotor : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;

    [Header("Attack & Hitbox")]
    public GameObject attackHitbox;     // Drag the child AttackHitbox here
    public float hitboxDistance = 0.8f; // How far ahead of the character it spawns
    public float attackWindup = 0.1f;   // Delay before hitbox turns on
    public float hitboxActiveTime = 0.15f; // How long hitbox stays active
    public float attackRecovery = 0.15f; // Recovery after hitbox turns off

    private Rigidbody2D rb;
    private Animator anim;
    
    private Vector2 moveInput;
    private Vector2 facingDirection = Vector2.down; // Default facing down
    private bool isAttacking;

    private static readonly int RunHash = Animator.StringToHash("Run");
    private static readonly int IdleHash = Animator.StringToHash("Idle");
    private static readonly int XDirHash = Animator.StringToHash("xDirection");
    private static readonly int YDirHash = Animator.StringToHash("yDirection");
    private static readonly int AttackHash = Animator.StringToHash("attack");

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        
        anim.SetFloat(XDirHash, facingDirection.x);
        anim.SetFloat(YDirHash, facingDirection.y);

        if (attackHitbox != null)
            attackHitbox.SetActive(false);
    }

    void Update()
    {
        UpdateAnimations();
    }

    void FixedUpdate()
    {
        if (isAttacking)
        {
            rb.linearVelocity = Vector2.zero; // Change to rb.velocity on Unity 2022 or older
            return;
        }

        rb.linearVelocity = moveInput * moveSpeed; // Change to rb.velocity on Unity 2022 or older
    }

    // --- PUBLIC METHODS CALLED BY PLAYER OR AI ---

    public void SetMoveDirection(Vector2 direction)
    {
        moveInput = direction.normalized;
    }

    public void TriggerAttack()
    {
        if (isAttacking) return;
        StartCoroutine(PerformAttack());
    }

    // --- INTERNAL HELPERS ---

    private IEnumerator PerformAttack()
    {
        isAttacking = true;
        anim.SetTrigger(AttackHash);

        // Position and rotate the hitbox ahead of the character
        if (attackHitbox != null)
        {
            attackHitbox.transform.localPosition = facingDirection * hitboxDistance;
            float angle = Mathf.Atan2(facingDirection.y, facingDirection.x) * Mathf.Rad2Deg;
            attackHitbox.transform.localRotation = Quaternion.Euler(0, 0, angle);
        }

        // 1. Wind-up phase (sword raising)
        yield return new WaitForSeconds(attackWindup);

        // 2. Active hit phase
        if (attackHitbox != null) attackHitbox.SetActive(true);
        yield return new WaitForSeconds(hitboxActiveTime);
        if (attackHitbox != null) attackHitbox.SetActive(false);

        // 3. Follow-through / recovery phase
        yield return new WaitForSeconds(attackRecovery);

        isAttacking = false;
    }

    private void UpdateAnimations()
    {
        bool isMoving = moveInput.sqrMagnitude > 0.01f && !isAttacking;

        anim.SetBool(RunHash, isMoving);
        anim.SetBool(IdleHash, !isMoving);

        if (isMoving)
        {
            facingDirection = moveInput;
            anim.SetFloat(XDirHash, facingDirection.x);
            anim.SetFloat(YDirHash, facingDirection.y);
        }
    }
}
