using Unity.VisualScripting;
using UnityEngine;

public class Gols : MonoBehaviour
{
    private Placar placar;
    public int gol;

    void Start()
    {
        placar = FindAnyObjectByType<Placar>();
    }
    private void OnCollisionExit(Collision collision)
    {
        placar.Score(gol);
    }
}
