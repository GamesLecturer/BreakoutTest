using UnityEngine;

public class Brick : MonoBehaviour
{
    public int points = 1;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }


    protected void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Ball"))
        {
            TakeHit();
        }
    }

    public virtual void TakeHit()
    {
        GameManager.instance.AddScore(points);
        Destroy(gameObject);
    }

}
