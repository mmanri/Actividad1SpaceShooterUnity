using UnityEngine;

public class ShotEnemyFire : MonoBehaviour
{
    [SerializeField] float speed = 20f;
    private AudioSource sound;
    [SerializeField] private AudioClip shotSound;
    [SerializeField] GameObject explosion;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sound = GetComponent<AudioSource>();
        sound.PlayOneShot(shotSound);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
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
        transform.position += Vector3.up * Time.deltaTime * -speed;
    }
}
