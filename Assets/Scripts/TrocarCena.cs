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