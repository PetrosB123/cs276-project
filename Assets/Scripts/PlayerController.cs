using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    private InputAction moveAction;
    private Rigidbody2D rb;
    [SerializeField] float baseSpeed;
    float moveSpeed;
    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        moveAction.Enable();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        Move(moveAction.ReadValue<Vector2>());
    }

    void Move(Vector2 moveVector)
    {
        moveSpeed = baseSpeed;

        int moveHor = 0;
        int moveVert = 0;

        if (moveVector.x > 0f)
        {
            moveHor = 1;
        }
        else if (moveVector.x < 0f)
        {
            moveHor = -1;
        }

        if (moveVector.y > 0f)
        {
            moveVert = 1;
        }
        else if (moveVector.y < 0f)
        {
            moveVert = -1;
        }

        float moveAmountHor = moveHor * moveSpeed;
        float moveAmountVert = moveVert * moveSpeed;


        // Diagonal speed normalization
        if (moveAmountHor != 0 && moveAmountVert != 0)
        {
            moveAmountHor *= 0.707f;
            moveAmountVert *= 0.707f;
        }

        rb.linearVelocity = new Vector2(moveAmountHor * Time.deltaTime, moveAmountVert * Time.deltaTime);
    }
}
