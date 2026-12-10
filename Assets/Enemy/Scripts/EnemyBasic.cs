using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class Enemy : MonoBehaviour
{
    [SerializeField] float speed = -8f;

    private Levels levels;
    private TMP_Text enemiesUI;

    [Header("Powerups")]
    [SerializeField] GameObject tripleShot;
    [SerializeField] GameObject shield;
     [SerializeField] GameObject rapidFire;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        levels = FindAnyObjectByType<Levels>();
        GameObject enemiesObj = GameObject.FindWithTag("enemiesLeft");
        if (enemiesObj != null)
        {
            enemiesUI = enemiesObj.GetComponent<TMP_Text>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.up * Time.deltaTime * speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "limit")
        {
            Destroy(gameObject);
        }

        if ((collision.tag == "player") || (collision.tag == "playerBullet"))
        {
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

