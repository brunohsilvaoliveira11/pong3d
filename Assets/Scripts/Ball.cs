/*using System;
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
        rb.maxLinearVelocity = maxSpeed;
        StarMovimentInput();
    }
    public void StarMovimentInput()
    {
        float randomXmin = UnityEngine.Random.Range(-5f, -1f);
        float randomXmax = UnityEngine.Random.Range(1, 5f);
        float randomYmin = UnityEngine.Random.Range(-5f, -1f);
        float randomYmax = UnityEngine.Random.Range(1, 5f);
        moveInput = new Vector3(UnityEngine.Random.Range(randomXmin, randomXmax), UnityEngine.Random.Range(randomYmin, randomYmax), 0);
        FixedUpdate();
    }
    void FixedUpdate()
    {
        rb.MovePosition(rb.position + moveInput * moveSpeed * Time.fixedDeltaTime);
    }
    public void PlayerStop()
    {
        rb.MovePosition(new Vector3(0, 0, 0));
        this.transform.position = new Vector3(0f, -12f, 80f);
    }
}*/

using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody))]
public class Ball : MonoBehaviour
{
    private UnityEngine.SceneManagement.Scene cena;
    public string cenaName = "MainScene";
    private Rigidbody rb;
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float maxSpeed = 150f;
    [SerializeField] private float maxMultiplier = 7.5f;
    [SerializeField] private float minMultiplier = 1.75f;
    private int contadorCollision = 0;
    [SerializeField] private float ballRepelForce = 12f;
    [SerializeField] private float ballRepelExtraSpeed = 5f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        cena = SceneManager.GetActiveScene();
        if (cena.name == cenaName)
        {
            rb.maxLinearVelocity = maxSpeed * maxMultiplier;
        }
        else
        {
            rb.maxLinearVelocity = maxSpeed * minMultiplier;
        }
    }

    private void Start()
    {
        StarMovimentInput();
    }

    public void StarMovimentInput()
    {
        // Sorteia um ângulo próximo da diagonal de 45 graus.
        float angle = Random.Range(30f, 60f) * Mathf.Deg2Rad;

        // Escolhe independentemente os sentidos horizontal e vertical.
        float signX = Random.value < 0.5f ? -1f : 1f;
        float signY = Random.value < 0.5f ? -1f : 1f;

        Vector3 direction = new Vector3(
            Mathf.Cos(angle) * signX,
            Mathf.Sin(angle) * signY,
            0f
        );
        if (cena.name == cenaName)
        {
            rb.linearVelocity = direction * moveSpeed * 7.5f * maxMultiplier;
        }
        else
        {
            rb.linearVelocity = direction * moveSpeed * 7.5f * minMultiplier;
        }

    }

    public void PlayerStop()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.position = new Vector3(0f, 0f, 80f);
    }

    public void DestruirBola()
    {
        Destroy(this.gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (cena.name != cenaName)
            return;

        if (collision.gameObject.CompareTag("Bola") || collision.gameObject.CompareTag("Player"))
        {
            Ball otherBall = collision.gameObject.GetComponent<Ball>();
            GameObject player = collision.gameObject.CompareTag("Player") ? collision.gameObject : null;

            if (otherBall != null)
            {
                RepelFromBall(collision, otherBall);
                return;
            }
            else if (player != null)
            {
                // Se colidir com um jogador, apenas aumenta a velocidade da bola.
                rb.linearVelocity *= 1.05f; // Aumenta a velocidade em 10%
                return;
            }
        }

        if (!collision.gameObject.CompareTag("Wall"))
            return;

        contadorCollision++;

        if (contadorCollision < 10)
            return;

        GerardorBola gerador = FindAnyObjectByType<GerardorBola>();

        if (gerador == null)
        {
            Debug.LogWarning("Nenhum GerardorBola encontrado na cena.");
            return;
        }

        contadorCollision = 0;
        gerador.GerarBola();
    }

    private void RepelFromBall(Collision collision, Ball otherBall)
    {
        Rigidbody otherRb = otherBall.GetComponent<Rigidbody>();

        if (otherRb == null)
            return;

        // Direção desta bola para longe da outra
        Vector3 direction = (rb.position - otherRb.position).normalized;
        direction.z = 0f;

        if (direction == Vector3.zero)
            direction = Vector3.right;

        // Aumenta a velocidade atual antes do impulso
        rb.linearVelocity += direction * ballRepelExtraSpeed;
        otherRb.linearVelocity -= direction * ballRepelExtraSpeed;

        // Aplica o impulso extra de repulsão
        rb.AddForce(direction * ballRepelForce, ForceMode.Impulse);
        otherRb.AddForce(-direction * ballRepelForce, ForceMode.Impulse);
    }
}