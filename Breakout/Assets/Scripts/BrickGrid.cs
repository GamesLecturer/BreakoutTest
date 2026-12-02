using UnityEngine;
using UnityEngine.UIElements;

public class BrickGrid : MonoBehaviour
{

    public Brick normalBrick, metalBrick, fallingBrick;
    public int rows = 4;
    public int cols = 8;
    public float xBuffer = 0.2f;
    public float yBuffer = 0.25f;
    public float startX = -6.3f;
    public float startY = 3.5f;
    public float brickWidth = 1.6f;
    public float brickHeight = 0.45f;

    public Brick[] bricks;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bricks = new Brick[rows * cols];
        int index = 0;


        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < cols; col++)
            {
                float x = startX + col * (brickWidth + xBuffer);
                float y = startY - row * (brickHeight + yBuffer);
                Vector3 position = new Vector3(x, y, 0);



                if (row == 0)
                {
                    bricks[index] = Instantiate(metalBrick, position, Quaternion.identity);
                    index++;
                }
                else if (row == 1)
                {
                    bricks[index] = Instantiate(fallingBrick, position, Quaternion.identity);
                    index++;
                }
                else
                {
                    bricks[index] = Instantiate(normalBrick, position, Quaternion.identity);
                    index++;
                }
            }
        }

    }

    private void Update()
    {
        AllBricksDestroyed();
    }



    public bool AllBricksDestroyed()
    {
        foreach(Brick brick in bricks)
        {
            if(brick != null)
            {

                //When there are bricks, we exit the function
                Debug.Log("I found a brick");
                return false;
            }
        }

        //When there are no more bricks, this section is accessed.
        Debug.Log("There are no more bricks");
        return true;
    }

}
