using UnityEngine;

public class Shot : MonoBehaviour
{
    [SerializeField] float speed = 20f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "enemy") 
        {
            Destroy(gameObject);
        }
        else if (collision.tag == "limit")
        {
            Destroy(gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.up * Time.deltaTime * speed;
    }
}
