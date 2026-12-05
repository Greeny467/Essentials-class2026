using UnityEngine;

[RequireComponent(typeof(CharacterMotor))]
public class PlayerBrain : MonoBehaviour
{
    [Header("Interaction")]
    public float interactRange = 1.0f;
    public LayerMask interactableLayer; // Assign to an "Interactable" layer

    private CharacterMotor motor;

    void Awake()
    {
        motor = GetComponent<CharacterMotor>();
    }

    void Update()
    {
        // 1. Read Movement
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");
        motor.SetMoveDirection(new Vector2(x, y));

        // 2. Read Attack (Left Click or Spacebar)
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
        {
            motor.TriggerAttack();
        }

        // 3. Read Interact (E key)
        if (Input.GetKeyDown(KeyCode.E))
        {
            TryInteract();
        }
    }

    private void TryInteract()
    {
        Collider2D hit = Physics2D.OverlapCircle(transform.position, interactRange, interactableLayer);
        if (hit != null && hit.TryGetComponent(out IInteractable interactable))
        {
            interactable.Interact(gameObject);
        }
    }

    // Visualizes the interaction radius in the Unity Editor
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactRange);
    }
}