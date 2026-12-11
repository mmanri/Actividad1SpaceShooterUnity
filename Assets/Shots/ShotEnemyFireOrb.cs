using UnityEngine;

public class ShotEnemyOrb : MonoBehaviour
{
    [SerializeField] float speed = 10f;
    private Vector3 dir;
    private AudioSource sound;
    [SerializeField] private AudioClip shotSound;
    [SerializeField] GameObject explosion;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sound = GetComponent<AudioSource>();
        sound.PlayOneShot(shotSound);
        dir = new Vector3(0.2f, 0.2f, 0);
        int sign = Random.Range(0, 2) * 2 - 1;
        dir.x = dir.x * sign;

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "lateral")
        {
            Destroy(gameObject);
        }
        if (collision.tag == "player" || collision.tag == "playerBullet")
        {
            Instantiate(explosion, transform.position, Quaternion.identity);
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
