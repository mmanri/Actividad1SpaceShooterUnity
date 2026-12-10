using TMPro;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class EnemyZigZag : MonoBehaviour
{
    
    [SerializeField] float speed = 8f;

    private TMP_Text enemiesUI;
    private Levels levels;
    private float delay;

    [Header("Shot")]
    [SerializeField] float fireTime = 4f;
    [SerializeField] GameObject shotPrefab;
    [SerializeField] Transform shotPosition;


    [Header("Powerups")]
    [SerializeField] GameObject tripleShot;
    [SerializeField] GameObject shield;
    [SerializeField] GameObject rapidFire;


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

    Vector3 dir = new Vector3(0.5f,-0.15f,0);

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
        if (collision.tag == "lateral") 
        {
            dir.x = dir.x * -1;
        }
        if (collision.tag == "limit")
        {
            Destroy(gameObject);
        }

        if ((collision.tag == "player") || (collision.tag == "playerBullet")){
            int roll = Random.Range(0, 15);

            switch (roll)
            {
                case 10:
                    Instantiate(tripleShot, gameObject.transform.position, Quaternion.identity);
                    break;
                case 9:
                    Instantiate(shield, gameObject.transform.position, Quaternion.identity);
                    break;
                case 8:
                    Instantiate(rapidFire, gameObject.transform.position, Quaternion.identity);
                    break;
            }


            levels.enemiesLeft -= 1;
            enemiesUI.text = levels.enemiesLeft.ToString();

            Destroy(gameObject);


        }
       
    }

}
