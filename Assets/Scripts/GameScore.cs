using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class GameScore : MonoBehaviour
{
    Text scoreText;
    int score;

    public int Score
    {
        get
        {
            return this.score;
        }
        set
        {
            this.score = value;
            UpdateScoreText();
        }
    }

    void Start()
    {
        scoreText = GetComponent<Text>();
        UpdateScoreText();
    }

    void UpdateScoreText ()
    {
        string scoreString = string.Format("{0:00000}", score);
        scoreText.text = scoreString;
    } 
}
