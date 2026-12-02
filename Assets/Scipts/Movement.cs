using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;

public class Movement : MonoBehaviour
{
    Rigidbody2D rb;

    [SerializeField] float moveForce = 1;
    [SerializeField] float turnForce = 10;

    [SerializeField] UnityEvent<float> OnThrust;

    float moveAxis;
    float turnAxis;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void OnMove(InputValue value)
    {
        moveAxis = value.Get<float>() * moveForce;
        OnThrust.Invoke(value.Get<float>());
    }

    void OnTurn(InputValue value)
    {
        turnAxis = value.Get<float>() * turnForce;
    }

    private void FixedUpdate()
    {
        rb.AddForce(transform.up * moveAxis);
        rb.AddTorque(turnAxis);
    }

    private void OnDisable()
    {
        moveAxis = 0;
        turnAxis = 0;
        rb.angularVelocity = 0;
        rb.linearVelocity = Vector2.zero;
    }
}
