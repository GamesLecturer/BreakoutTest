using UnityEngine;

public class MetalBrick : Brick
{

    private int hits = 3;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        points = 5;
    }


    public override void TakeHit()
    {
        hits--;

        if(hits == 0)
        {
            base.TakeHit();
        }
    }

}
