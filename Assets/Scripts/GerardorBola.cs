using System.Threading;
using TMPro;
using UnityEngine;

public class GerardorBola : MonoBehaviour
{
    [SerializeField] private GameObject bolaPrefab;
    public float timeRemaining = 10f;
    private int contadorBolas = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (bolaPrefab == null) return;
        else
        {
            Instantiate(bolaPrefab, transform.position, transform.rotation);
        }
    }

    void Update()
    {
        if (!TimerRunning.timerIsRunning) return;

        if (timeRemaining >= 0)
        {
            timeRemaining -= Time.deltaTime;
            Debug.Log("Time Remaining: " + timeRemaining);
        }
        else if (timeRemaining <= 0 && contadorBolas < 5)
        {
            Instantiate(bolaPrefab, transform.position, transform.rotation);
            contadorBolas++;
            timeRemaining = 10f;
        }
        else
        {
            timeRemaining = 0;
            TimerRunning.timerIsRunning = false;
        }
    }
    public void GerarBola()
    {
        contadorBolas++;
        if(contadorBolas < 6)
        {
            Instantiate(bolaPrefab, transform.position, transform.rotation);
        }
    }
    public void HellMode() 
    {
        TimerRunning.timerIsRunning = true;
        Debug.Log("Hell Mode Activated");
    }
}
public static class TimerRunning
{
    public static bool timerIsRunning = false;
}
