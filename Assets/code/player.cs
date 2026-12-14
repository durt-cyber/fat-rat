using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class player : MonoBehaviour
{

    public bool ball = true;
    public float gravity = 4.81f;
    public double score;
    public double multiplyer = 1;

    
    public double points = 10;

    public Text countdownText;
    public Text mutiplyerboost;
    private float countdownTime = 1f;
    private float countdownDuration = 1f;
    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        countdownTime = countdownDuration;

    }

    // Update is called once per frame
    void Update()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        countdownTime -= Time.deltaTime;


        if (countdownTime <= 0)
        {
            multiplyer = 1;
        }

        countdownText.text = score.ToString();
        mutiplyerboost.text = multiplyer.ToString() + ("X");

        if (ball == true)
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

    void OnCollisionEnter2D(Collision2D collision2D)
    {
        if (collision2D.gameObject.CompareTag("Respawn"))
        {
            ball = true;
            multiplyer = 1;
        }

        else
        {

             if (collision2D.gameObject.CompareTag("ches"))
            {
                
                
                 multiplyer = multiplyer + 1.1;
                
                 score = score + points * multiplyer;
                RestartCountdown();
            }
        }
    }



    void RestartCountdown()
    {
        countdownTime = countdownDuration;

    }


}


