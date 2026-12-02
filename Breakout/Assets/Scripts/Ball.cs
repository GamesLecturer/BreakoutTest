using UnityEngine;

public class Ball : MonoBehaviour
{
    public Transform paddle;
    public float speed;
    private Rigidbody2D body;
    private bool launched = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        body = GetComponent<Rigidbody2D>();
        ResetBall();
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space) && !launched)
        {
            transform.SetParent(null);
            body.simulated = true;
            body.linearVelocity = new Vector2(1, 1).normalized * speed;
            launched = true;
        }

    }

    void FixedUpdate()
    {
        if (launched)
        {
            body.linearVelocity = body.linearVelocity.normalized * speed;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            float x = transform.position.x - collision.transform.position.x;
            body.linearVelocity = new Vector2(x, 1).normalized * speed;
        }
    }

    public void ResetBall()
    {
        body.linearVelocity = Vector2.zero;
        body.simulated = false;
        transform.SetParent(paddle);
        transform.position = paddle.position + Vector3.up * 0.5f;
        launched = false;
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Hazard"))
        {
            GameManager.instance.LoseLife();
        }
    }


}
