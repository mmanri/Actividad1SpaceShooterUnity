using UnityEngine;

public class ShotEnemyFire : MonoBehaviour
{
    [SerializeField] float speed = 20f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "player" || collision.tag == "playerBillet")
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
        transform.position += Vector3.up * Time.deltaTime * -speed;
    }
}
