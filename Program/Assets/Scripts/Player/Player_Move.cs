using UnityEngine;
using UnityEngine.InputSystem;

public class Player_Move : MonoBehaviour
{
    [SerializeField]
    private float speed;

    private Vector2 inputValue;
    public Vector2 direction;

    private Rigidbody2D body;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();

        body.gravityScale = 0.1f;

        body.freezeRotation = true;

        direction = Vector2.zero;


    }

    private void FixedUpdate()
    {
        Vector2 move = inputValue;

        if (move.sqrMagnitude > 1f)
        {
            move.Normalize();
        }

        if (move != Vector2.zero)
        {
            direction = move;
        }

        body.linearVelocity = move * speed;
    }

    public Vector2 Direction()
    {
        return direction;
    }

    private void OnMove(InputValue value)
    {
        inputValue = value.Get<Vector2>();
    }
}
