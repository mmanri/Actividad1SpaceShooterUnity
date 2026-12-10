using UnityEngine;

public class ShotEnemyFireDiagonal : MonoBehaviour
{
    [SerializeField] float speed = 10f;
    private Vector3 dir;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dir = new Vector3(0.2f, 0.2f, 0);
        int sign = Random.Range(0, 2) * 2 - 1;
        dir.x = dir.x * sign;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "lateral")
        {
            dir.x = dir.x * -1;
        }
        if (collision.tag == "player" || collision.tag == "playerBullet")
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
        transform.position += dir * Time.deltaTime * -speed;
    }
}
