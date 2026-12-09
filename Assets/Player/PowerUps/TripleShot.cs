using UnityEngine;

public class TripleShot : MonoBehaviour
{
    private TwinBee player;
    [SerializeField] float duration;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "player")
        {
            player = collision.GetComponent<TwinBee>();
            player.tripleShot = true;
            player.tripleShotTimer = player.tripleShotTimer + duration;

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



