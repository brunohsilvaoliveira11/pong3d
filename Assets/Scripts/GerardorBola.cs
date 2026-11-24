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
    }
    
    public void GerarBola()
    {
        contadorBolas++;
        if(contadorBolas < 10)
        {
            Instantiate(bolaPrefab, transform.position, transform.rotation);
        }
    }
}
