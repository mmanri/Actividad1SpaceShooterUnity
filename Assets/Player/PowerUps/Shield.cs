using UnityEngine;

public class Shield : MonoBehaviour
{
    private TwinBee player;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "player")
        {
            player = collision.GetComponent<TwinBee>();
            player.shield = true;
            Destroy(gameObject);

        }
    }

    private float speed = 1.0f;

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.up * Time.deltaTime * -speed;
    }
}
    
