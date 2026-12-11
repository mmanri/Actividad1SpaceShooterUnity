using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static UnityEngine.Rendering.DebugUI;

public class EnemyBoss: MonoBehaviour
{
    
    [SerializeField] float speed = 8f;
    [SerializeField] int bossLives = 15;

    private TMP_Text enemiesUI;
    private Levels levels;
    private float delay;

    [Header("Shot")]
    [SerializeField] float fireTime = 2f;
    [SerializeField] GameObject shotPrefab;
    [SerializeField] Transform shotPosition;


    [Header("Powerups")]
    [SerializeField] GameObject tripleShot;
    [SerializeField] GameObject shield;
    [SerializeField] GameObject rapidFire;

    


    Vector3 dir = new Vector3(0.5f, 0, 0);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        levels = FindAnyObjectByType<Levels>();
        delay = fireTime;
        GameObject enemiesObj = GameObject.FindWithTag("enemiesLeft");
        if (enemiesObj != null)
        {
            enemiesUI = enemiesObj.GetComponent<TMP_Text>();
        }
        int sign = Random.Range(0, 2) * 2 - 1;
        dir.x = dir.x * sign;

    }

    // Update is called once per frame
    void Update()
    {
     
        fireTime -= Time.deltaTime;
        if (fireTime <= 0)
        {
            Instantiate(shotPrefab, shotPosition.position, Quaternion.identity);
            fireTime = delay;
        }
        transform.position += dir * Time.deltaTime * speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "limit")
        {
            
            Destroy(gameObject);
        }

        if ((collision.tag == "player") || (collision.tag == "playerBullet"))
        {
            if (bossLives > 0)
            {
                bossLives--;
            }
            else if (bossLives <= 0)
            {
                GameManager.instance.Win();
                Destroy(gameObject);
            }
        }
        if (collision.tag == "lateral")
        {
            dir.x = dir.x * -1;
        }
        if (collision.tag == "limit")
        {
            Destroy(gameObject);
        }

    }

}
