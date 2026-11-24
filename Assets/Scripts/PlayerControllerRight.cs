using NUnit.Framework;
using UnityEngine;

public class PlayerControllerRight: MonoBehaviour
{
    [SerializeField] private float moveSpeed = 70f;
    [SerializeField] private float minY = -55f;
    [SerializeField] private float maxY = 32f;
    private Vector3 moveInput;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        if (rb == null) return;

        moveInput = PlayerMoviment();

        float nextY = rb.position.y + moveInput.y * moveSpeed * Time.fixedDeltaTime;

        if (nextY < minY || nextY > maxY)
        {
            moveInput = Vector3.zero;
            return;
        }

        rb.MovePosition(rb.position + moveInput * moveSpeed * Time.fixedDeltaTime);
    }

    private Vector3 PlayerMoviment()
    {
        if (Input.GetKey(KeyCode.UpArrow))
        {
            return new Vector3(0, 1, 0);
        }
        else if (Input.GetKey(KeyCode.DownArrow))
        {
            return new Vector3(0, -1, 0);
        }
        else
        {
            return Vector3.zero;
        }
    }
    public void PlayerStop()
    {
        rb.MovePosition(new Vector3(0, 0, 0));
        this.enabled = false;
    }
}