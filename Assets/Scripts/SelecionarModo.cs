using UnityEngine;

public class SelecionarModo : MonoBehaviour
{
    public GameObject PainelMode;
    public GameObject PainelAI;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(PainelMode != null)
        {
            PainelMode.SetActive(false);
            PainelAI.SetActive(false);
        }
    }
    public void AtivarPainelMode()
    {
        if (PainelMode != null)
        {
            PainelMode.SetActive(true);
        }
    }
    public void AtivarPainelAI()
    {
        if (PainelAI != null)
        {
            PainelAI.SetActive(true);
        }
    }
}
