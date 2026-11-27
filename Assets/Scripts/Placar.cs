using TMPro;
using UnityEngine;

public class Placar : MonoBehaviour
{
    public GameObject playerControllerLeft;
    public GameObject playerControllerRight;
    public TextMeshProUGUI[] scoreText = new TextMeshProUGUI[2];
    public TextMeshProUGUI textoGanhador;
    public GameObject painelGanhador;
    private int scoreLeft = 0;
    private int scoreRight = 0;
    public GameObject[] objetosParaDesabilitar;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (painelGanhador != null)
        {
            painelGanhador.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Score(int score)
    {
        if (score == 0) {
            scoreLeft++;
            scoreText[0].text = scoreLeft.ToString();
        }
        else {
            scoreRight++;
            scoreText[1].text = scoreRight.ToString();
        }
        AnunciarGanhador();
    }
    private void AnunciarGanhador()
    {
        if(scoreLeft == 10)
        {
            textoGanhador.text = "Jogador da Esquerda venceu!";
            painelGanhador.SetActive(true);
            GameStop();
        }
        else if (scoreRight == 10)
        {
            textoGanhador.text = "Jogador da Direita venceu!";
            painelGanhador.SetActive(true);
            GameStop();
        }
    }
    private void GameStop()
    {
        for(int i = 0; i < objetosParaDesabilitar.Length; i++)
        {
            objetosParaDesabilitar[i].SetActive(false);
        }
        GerardorBola geradorBola = FindAnyObjectByType<GerardorBola>();
        if (geradorBola != null)
        {
            geradorBola.TimerReset(); // Reset the timer when the game stops
            geradorBola.enabled = false;
        }
    }
}
