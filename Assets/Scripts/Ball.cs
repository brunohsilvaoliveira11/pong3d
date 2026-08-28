using System;
using System.Timers;
using UnityEngine;

public class Ball : MonoBehaviour
{
    private Rigidbody rb;
    private Vector3 moveInput;
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float maxSpeed = 150f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    void FixedUpdate()
    {
        moveInput = new Vector3(UnityEngine.Random.Range(0, 2), UnityEngine.Random.Range(0, 2), 0);
        rb.maxLinearVelocity = maxSpeed;
        rb.MovePosition(rb.position + moveInput * moveSpeed * Time.fixedDeltaTime);
    }
}
