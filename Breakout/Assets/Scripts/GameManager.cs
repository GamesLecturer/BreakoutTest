using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    public static GameManager instance;
    public int lives = 3;
    public int score = 0;
    public Ball ball;

    public BrickGrid brickGrid;
    private bool gameOver = false;


    private void Awake()
    {
        instance = this;
    }

    private void Update()
    {

        //Checking if the bricks are gone or players lives are 0, and giving prompt to end the game
        if(!gameOver)
        {
            if (lives <= 0)
            {
                EndGame("You lose, press R to restart");
            }
            else if (brickGrid.AllBricksDestroyed())
            {
                EndGame("You have won the game! Press R to restart");
                //Next level, etc, etc
            }
        }

        if (gameOver && Input.GetKeyDown(KeyCode.R))
        {
            Time.timeScale = 1;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }


   
    }


    void EndGame(string message)
    {
        Debug.Log(message);
        gameOver = true;
        Time.timeScale = 0;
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
