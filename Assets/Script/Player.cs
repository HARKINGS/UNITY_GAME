using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] private SpriteRenderer characterSR;
    [SerializeField] private Animator animator;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private Vector3 moveInput;

    private Rigidbody2D rb;
    private bool facingDirection = true;

    [SerializeField] private float rollBoost = 2f; // Tốc độ tăng khi dodge roll
    [SerializeField] private float rollTime; // Thời gian thực hiện roll, bộ đếm ngược
    [SerializeField] private float ROLL_TIME = 0.5f; // Thời gian roll (hằng)
    [SerializeField] private bool isRolling = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Transform character = transform.Find("Character");

        rb = GetComponent<Rigidbody2D>();

        if (character != null)
        {
            animator = character.GetComponent<Animator>();
            characterSR = character.GetComponent<SpriteRenderer>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (isRolling)
        {
            rollTime -= Time.deltaTime;
            if (rollTime <= 0)
            {
                isRolling = false;
                moveSpeed -= rollBoost;
                animator.SetBool("isRolling", false);
            }
        }

        moveInput = Vector3.zero;

        if (Keyboard.current.aKey.isPressed ||
            Keyboard.current.leftArrowKey.isPressed) moveInput.x -= 1;

        if (Keyboard.current.dKey.isPressed ||
            Keyboard.current.rightArrowKey.isPressed) moveInput.x += 1;

        if (Keyboard.current.wKey.isPressed ||
            Keyboard.current.upArrowKey.isPressed) moveInput.y += 1;

        if (Keyboard.current.sKey.isPressed ||
            Keyboard.current.downArrowKey.isPressed) moveInput.y -= 1;

        animator.SetFloat("speed", moveInput.sqrMagnitude);

        if (moveInput.x > 0 && facingDirection == false)
        {
            facingDirection = true;
            characterSR.transform.localScale = new Vector3(1, 1, 1);
        }
        else if (moveInput.x < 0 && facingDirection == true)
        {
            facingDirection = false;
            characterSR.transform.localScale = new Vector3(-1, 1, 1);
        }

        // Dodge Roll
        if (Keyboard.current.spaceKey.wasPressedThisFrame && rollTime <= 0)
        {
            moveSpeed += rollBoost;
            rollTime = ROLL_TIME;
            isRolling = true;
            animator.SetBool("isRolling", true);
        }

        transform.position += moveInput * moveSpeed * Time.deltaTime;
    }
}
