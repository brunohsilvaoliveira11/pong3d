using System;
using System.Threading;
using TMPro;
using UnityEngine;

public class GerardorBola : MonoBehaviour
{
    [SerializeField] private GameObject bolaPrefab;
    private int contadorBolas = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (bolaPrefab == null) return;
        else
        {
            Instantiate(bolaPrefab, transform.position, transform.rotation);
        }
        TrocarCena trocarCena = FindAnyObjectByType<TrocarCena>();
        if (trocarCena != null && RecomecarJogo.hellMode)
        {
            HellMode();
        }
    }

    void Update()
    {
        if (!TimerRunning.timerIsRunning) return;

        if (TimerRunning.timeRemaining >= 0)
        {
            TimerRunning.timeRemaining -= Time.deltaTime;
            Debug.Log("Time Remaining: " + TimerRunning.timeRemaining);
        }
        else if (TimerRunning.timeRemaining <= 0 && contadorBolas < 5)
        {
            Instantiate(bolaPrefab, transform.position, transform.rotation);
            contadorBolas++;
            TimerRunning.timeRemaining = 10f;
        }
        else
        {
            TimerRunning.timeRemaining = 0;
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

    internal void TimerReset()
    {
        TimerRunning.timeRemaining = 10f;
        TimerRunning.timerIsRunning = false;
    }
}
public static class TimerRunning
{
    public static bool timerIsRunning = false;
    public static float timeRemaining = 10f;
}
