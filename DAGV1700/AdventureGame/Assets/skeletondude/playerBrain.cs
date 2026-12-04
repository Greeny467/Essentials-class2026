using UnityEngine;

[RequireComponent(typeof(CharacterMotor))]
public class PlayerBrain : MonoBehaviour
{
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
    }
}
