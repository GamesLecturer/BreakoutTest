using UnityEngine;
using UnityEngine.UIElements;

public class Paddle : MonoBehaviour
{

    public float speed = 8f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float movement = Input.GetAxisRaw("Horizontal");
        transform.Translate(Vector2.right * movement * speed * Time.deltaTime);

        Vector3 position = transform.position;
        position.x = Mathf.Clamp(position.x, -7.5f, 7.5f);

        transform.position = position;
    }
}
