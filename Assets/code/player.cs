using Unity.VisualScripting;
using UnityEngine;

public class player : MonoBehaviour
{

    public bool ball = true;
    public float gravity = 4.81f;
    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        if(ball == true)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = Vector2.zero;
            Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePosition.y = Camera.main.transform.position.y + Camera.main.nearClipPlane;
            transform.position = mousePosition;
            if (Input.GetMouseButton(0)) 
            {
                ball = false;
            }
        }
        else if (ball == false)
        {
            rb.gravityScale = gravity;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Respawn"))
        {
            ball = true;
        }
    }
}
