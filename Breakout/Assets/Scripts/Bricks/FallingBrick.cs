using UnityEngine;

public class FallingBrick : Brick
{
    [SerializeField]
    private bool falling = false;
    public float fallSpeed = 3f;


    private void Start()
    {
        points = 10;
    }

    private void Update()
    {
        //For Debugging, remove at end
        //if(Input.GetKeyDown(KeyCode.Space))
        //{
        //    TakeHit();
        //}
    }
    public override void TakeHit()
    {
        falling = true;
        GetComponent<BoxCollider2D>().isTrigger = true;
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.down * fallSpeed;
       
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(!falling)
        {
            return;
        }

        if(collision.CompareTag("Player"))
        {
            GameManager.instance.LoseLife();
            base.TakeHit();
        }
        else if(collision.CompareTag("Hazard"))
        {
            base.TakeHit();
        }



        //
    }

}
