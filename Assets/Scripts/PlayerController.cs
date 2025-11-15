using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Vector2 movement;
    private Animator animator;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        rb.gravityScale = 0;     // top-down movement
        rb.freezeRotation = true;
    }

    private void Update()
    {
        // --- INPUT ---
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        movement.Normalize();

        // --- ANIMATION ---
        animator.SetFloat("moveX", movement.x);
        animator.SetFloat("moveY", movement.y);

        bool isMoving = movement.sqrMagnitude > 0.01f;
        animator.SetBool("isMoving", isMoving);
    }

    private void FixedUpdate()
    {
        // --- MOVEMENT ---
        rb.linearVelocity = movement * moveSpeed; // corrected property
    }
}