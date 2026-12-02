using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] InputAction moveAction, jumpAction;

    [SerializeField] float movementSpeed = 3.0f, jumpForce = 30.0f, velocityClamp = 3.0f;

    [SerializeField] bool grounded;

    Vector2 moveDirection;

    Rigidbody2D rbody;

    Vector2 startPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rbody = GetComponent<Rigidbody2D>();
        startPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        moveDirection = moveAction.ReadValue<Vector2>();

        if (moveDirection.x > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        if (moveDirection.x < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }

        if (jumpAction.WasPressedThisFrame() && grounded)
        {
            rbody.AddForce(new Vector2(0, jumpForce));
            grounded = false;
        }
    }

    private void FixedUpdate()
    {
        rbody.AddForce(new Vector2(moveDirection.x * movementSpeed, 0), ForceMode2D.Force);

        if (rbody.linearVelocityX > velocityClamp)
        {
            rbody.linearVelocityX = velocityClamp;
        }
        if (rbody.linearVelocityX < -velocityClamp)
        {
            rbody.linearVelocityX = -velocityClamp;
        }
    }

    private void OnEnable()
    {
        moveAction.Enable();
        jumpAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        jumpAction.Disable();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.contacts[0].point.y < transform.position.y - 0.49f)
        {
            grounded = true;
        }        
    }

    public void ResetPlayer()
    {
        transform.position = startPosition;
        rbody.linearVelocity = Vector2.zero;
    }
}
