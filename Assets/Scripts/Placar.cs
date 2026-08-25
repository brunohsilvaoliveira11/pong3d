using TMPro;
using UnityEngine;

public class Placar : MonoBehaviour
{
    public TextMeshProUGUI[] scoreText = new TextMeshProUGUI[2];
    private int scoreLeft = 0;
    private int scoreRight = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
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
    }
}
