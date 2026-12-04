using UnityEngine;

[RequireComponent(typeof(CharacterMotor))]
public class EnemyBrain : MonoBehaviour
{
    public Transform target; // Drag Player here
    public float chaseRange = 6f;
    public float attackRange = 1.2f;

    private CharacterMotor motor;

    void Awake() => motor = GetComponent<CharacterMotor>();

    void Update()
    {
        if (target == null) return;

        float distance = Vector2.Distance(transform.position, target.position);

        if (distance <= attackRange)
        {
            motor.SetMoveDirection(Vector2.zero);
            motor.TriggerAttack();
        }
        else if (distance <= chaseRange)
        {
            Vector2 dirToPlayer = (target.position - transform.position).normalized;
            motor.SetMoveDirection(dirToPlayer);
        }
        else
        {
            motor.SetMoveDirection(Vector2.zero);
        }
    }
}
