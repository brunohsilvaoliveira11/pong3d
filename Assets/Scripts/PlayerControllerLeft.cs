using NUnit.Framework;
using UnityEngine;

public class PlayerControllerLeft : MonoBehaviour
{
    public Transform bola;
    public Ball ballScript;
    [SerializeField] private float moveSpeed = 70f;
    [SerializeField] private float minY = -55f;
    [SerializeField] private float maxY = 32f;
    private Vector3 moveInput;
    private Rigidbody rb;
    private bool playerAIEnabled = PongPlayerAI.isAIEnabled;
    private bool playerAILeftEnabled = PongPlayerAI.AILeftEnabled;
    public float zonaMorta = 0.2f;
    public float distanciaReacaoX = -2f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        bola = ballScript.transform;
    }

    private void FixedUpdate()
    {
        if (rb == null) return;

        moveInput = PlayerMoviment();

        moveInput = PlayerMoviment();
        if (playerAIEnabled && playerAILeftEnabled)
        {
            if (bola == null) return;

            // Só se move se a bola estiver vindo na direção da IA (assumindo IA na esquerda)
            if (bola.position.x < distanciaReacaoX)
            {
                float diferencaY = bola.position.y - transform.position.y;

                // Só move se a diferença for maior que a zona morta
                if (Mathf.Abs(diferencaY) > zonaMorta)
                {
                    float direcao = Mathf.Sign(diferencaY);
                    rb.linearVelocity = new Vector2(0, direcao * moveSpeed); // Use rb.velocity se estiver na Unity 2022 ou anterior
                }
                else
                {
                    rb.linearVelocity = Vector2.zero;
                }
            }
            else
            {
                // Opcional: volta devagar para o centro quando a bola está longe
                rb.linearVelocity = Vector2.zero;
            }
        }
        if (!playerAILeftEnabled)
        {

            float nextY = rb.position.y + moveInput.y * moveSpeed * Time.fixedDeltaTime;

            if (nextY < minY || nextY > maxY)
            {
                moveInput = Vector3.zero;
                return;
            }

            rb.MovePosition(rb.position + moveInput * moveSpeed * Time.fixedDeltaTime);
        }
    }

    private Vector3 PlayerMoviment()
    {
        if (Input.GetKey(KeyCode.W))
        {
            return new Vector3(0, 1, 0);
        }
        else if (Input.GetKey(KeyCode.S))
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
        this.enabled = false;
    }
}