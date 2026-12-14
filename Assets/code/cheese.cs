using Unity.VisualScripting;
using UnityEngine;

public class cheese : MonoBehaviour
{

    public Sprite ball1;
    public Sprite ball2;
    public Sprite ball3;
    public Sprite box1;
    public Sprite box2;
    public Sprite box3;
    public Sprite prism1;
    public Sprite prism2;
    public Sprite prism3;
    public float fase = 3;
    private float form;


    CircleCollider2D ball;
    BoxCollider2D box;
    PolygonCollider2D prism;


    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        ball = GetComponent<CircleCollider2D>();
        box = GetComponent<BoxCollider2D>();
        prism = GetComponent<PolygonCollider2D>();

        
        form = Random.Range(1, 9);
        if (form == 3)
        {
            box.enabled = true;
            gameObject.GetComponent<SpriteRenderer>().sprite = box1;
        }
        else if (form == 2)
        {
            prism.enabled = true;
            gameObject.GetComponent<SpriteRenderer>().sprite = prism1;
        }
        else
        {
            ball.enabled = true;
            gameObject.GetComponent<SpriteRenderer>().sprite = ball1;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (fase == 0)
        {

            Destroy(gameObject);
        }
    }

     void OnCollisionEnter2D(Collision2D collision2D)
    {
        if (collision2D.gameObject.CompareTag("Player"))
        {
            Debug.Log("ches");
            if (fase != 0)
            {
                fase = fase - 1;
            }
            if (fase == 2)
            {
                if (form == 3)
                {
                    gameObject.GetComponent<SpriteRenderer>().sprite = box2;
                }
                else if (form == 2)
                {
                    gameObject.GetComponent<SpriteRenderer>().sprite = prism2;
                }
                else
                {
                    gameObject.GetComponent<SpriteRenderer>().sprite = ball2;
                }
            }
            if (fase == 1)
            {
                if (form == 3)
                {
                    gameObject.GetComponent<SpriteRenderer>().sprite = box3;
                }
                else if (form == 2)
                {
                    gameObject.GetComponent<SpriteRenderer>().sprite = prism3;
                }
                else
                {
                    gameObject.GetComponent<SpriteRenderer>().sprite = ball3;
                }
            }

        }

        

    }


}
