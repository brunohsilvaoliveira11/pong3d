using UnityEngine;
using UnityEngine.SceneManagement;

public class TrocarCena : MonoBehaviour
{
    private string cenaMain = "MainScene";
    private string cenaPlay = "PlayScene";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Scene scene = SceneManager.GetActiveScene();
    }

    public void TrocadorCenas()
    {
        if(SceneManager.GetActiveScene().name == cenaMain)
        {
            SceneManager.LoadScene(cenaPlay);
            return;
        }
        if(SceneManager.GetActiveScene().name == cenaPlay)
        {
            SceneManager.LoadScene(cenaMain);
            return;
        }
    }
    public void Recomecar()
    {
        SceneManager.LoadScene(cenaPlay);
    }
}
