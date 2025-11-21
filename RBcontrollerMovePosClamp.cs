using UnityEngine;
using UnityEngine.InputSystem;

public class InputMovement : MonoBehaviour 
{
    float horizontalMovement;

    [Header("Movement parameters")]
    public float Speed = 5f;
    public float minX = -10f;
    public float maxX = 10f;

    public Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        Vector2 pos = rb.position; // world space

        pos.x += horizontalMovement * Speed * Time.fixedDeltaTime;

        pos.x = Mathf.Clamp(pos.x, minX, maxX); // world clamp

        rb.MovePosition(pos); // already world space
    }

    public void Movement(InputAction.CallbackContext context)
    {
        horizontalMovement = context.ReadValue<Vector2>().x;
    }
}
