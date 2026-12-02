using UnityEngine;

public class GameManager : MonoBehaviour
{

    public static GameManager instance;
    public int lives = 3;
    public int score = 0;
    public Ball ball;


    private void Awake()
    {
        instance = this;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void LoseLife()
    {
        if ( lives > 0)
        {
            lives--;
            ball.ResetBall();
            Debug.Log("Lives: " + lives);
        }
    }

    public void AddScore(int points)
    {
        score += points;
        Debug.Log("Score: " + score);
    }
}
