using Unity.VisualScripting;
using UnityEngine;

public class cheese : MonoBehaviour
{

    public Sprite sprite1;
    public Sprite sprite2;
    public Sprite sprite3;
    public Sprite sprite4;
    public float fase = 3;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameObject.GetComponent<SpriteRenderer>().sprite = sprite1;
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
                gameObject.GetComponent<SpriteRenderer>().sprite = sprite2;
            }
            if (fase == 1)
            {
                gameObject.GetComponent<SpriteRenderer>().sprite = sprite3;
            }
            if (fase == 0)
            {
                gameObject.GetComponent<SpriteRenderer>().sprite = sprite4;
            }

        }

        

    }


}
