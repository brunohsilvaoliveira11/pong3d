using UnityEngine;
using UnityEngine.SceneManagement;

public class TrocarCena : MonoBehaviour
{
    private string cenaMain = "MainScene";
    private string cenaPlay = "PlayScene";
    private GerardorBola geradorBola;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Scene scene = SceneManager.GetActiveScene();
        geradorBola = FindAnyObjectByType<GerardorBola>();
    }

    public void TrocadorCenas(int cena)
    {
        if(SceneManager.GetActiveScene().name == cenaMain)
        {
            if(cena == 1)
            {
                SceneManager.LoadScene(cenaPlay);
                return;
            }
            if(cena == 10 || cena == 11 || cena == 30)
            {
                if (cena == 10)
                {
                    PongPlayerAI.AIRightEnabled = true;
                    PongPlayerAI.AILeftEnabled = false;
                }
                else if (cena == 11)
                {
                    PongPlayerAI.AILeftEnabled = true;
                    PongPlayerAI.AIRightEnabled = false;
                }
                else if (cena == 30)
                {
                    PongPlayerAI.AILeftEnabled = true;
                    PongPlayerAI.AIRightEnabled = true;
                }
                PongPlayerAI.isAIEnabled = true;
                SceneManager.LoadScene(cenaPlay);
                return;
            }
            else if (cena == 666)
            {
                geradorBola.HellMode();
                RecomecarJogo.hellMode = true;
                SceneManager.LoadScene(cenaPlay);
                return;
            }
        }
        if(SceneManager.GetActiveScene().name == cenaPlay)
        {
            RecomecarJogo.hellMode = false;
            PongPlayerAI.isAIEnabled = false;
            PongPlayerAI.AILeftEnabled = false;
            PongPlayerAI.AIRightEnabled = false;
            geradorBola.TimerReset();
            SceneManager.LoadScene(cenaMain);
            return;
        }
    }
    public void Recomecar()
    {
        SceneManager.LoadScene(cenaPlay);
    }
}

public static class RecomecarJogo
{
    public static bool hellMode = false;
}
public static class PongPlayerAI
{
    public static bool isAIEnabled = false;
    public static bool AILeftEnabled = false;
    public static bool AIRightEnabled = false;
}