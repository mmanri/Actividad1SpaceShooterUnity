using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class TwinBee : MonoBehaviour
{
    [Header("Shot")]
    [SerializeField] GameObject shotPrefab;
    [SerializeField] Transform shotPosition; 
    [SerializeField] Transform shotPosition2;
    [SerializeField] Transform shotPosition3;

    [Header("Input Actions")]
    [SerializeField] InputActionReference move;
    [SerializeField] InputActionReference shot;
    [SerializeField] InputActionReference bomb;

    [Header("UI")]
    [SerializeField] Image Life;
    [SerializeField] Image Life1;
    [SerializeField] Image Life2;

    [Header("Shield")]
    [SerializeField] SpriteRenderer shieldSprite;

    //powerups
    public bool tripleShot = false;
    public float tripleShotTimer = 0;
    public bool shield = false;
    public bool rapidFire;
    public float rapidFireTimer;

    [SerializeField] float speed = 10f;
    public int playerLives;
    private float shotDelay;
    private float initialDelay;
    private Rigidbody2D rb;

    public bool gameOver;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        move.action.Enable();
        shot.action.Enable();
        bomb.action.Enable();

        move.action.performed += OnMove;
        move.action.started += OnMove;
        move.action.canceled += OnMove;

        shot.action.started += OnShot;

        playerLives = 3;
        initialDelay = 0.5f;
        shotDelay = initialDelay;

    }



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }


    // Update is called once per frame
    void Update()
    {
        //powerups
        if (tripleShot)
        {
            tripleShotTimer -= Time.deltaTime;
            if (tripleShotTimer <= 0)
            {
                tripleShot = false;
            }
        }

        if (rapidFire)
        {
            shotDelay = 0;
            rapidFireTimer -= Time.deltaTime;
            if (rapidFireTimer <= 0)
            {

               rapidFire = false;
               shotDelay = initialDelay;
            }
        }

        if (shield)
        {
            shieldSprite.enabled = true;
        }

        //shot
        shotDelay -= Time.deltaTime;
         if (mustShot)
        {
            mustShot = false;
            Instantiate(shotPrefab, shotPosition.position, Quaternion.identity);
            if (tripleShot)
            {
                Instantiate(shotPrefab, shotPosition2.position, Quaternion.identity);
                Instantiate(shotPrefab, shotPosition3.position, Quaternion.identity);
            }
        }

        //movement
        rb.linearVelocity = rawmovement * speed;

        //gameover
        if (gameOver)
        {
           OnDisable();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "enemy")
        {
            if (shield)
            {
                shield= false;
                shieldSprite.enabled = false;

            }
            else if (playerLives > 0)
            {
                playerLives = playerLives - 1;
                switch (playerLives)
                {
                    case 2:
                        Life2.color = Color.black;
                        break;
                    case 1:
                        Life1.color = Color.black;
                        break;
                    case 0:
                        Life.color = Color.black;
                        break;
                }
            }

            if (playerLives == 0)
            {

                gameOver = true;
            }
        }
    }

    private void OnDisable()
    {
        move.action.Disable();
        shot.action.Disable();
        bomb.action.Disable();

        move.action.performed  -= OnMove;
        move.action.started -= OnMove;
        move.action.canceled -= OnMove;
    }

    Vector2 rawmovement;

    private void OnMove(InputAction.CallbackContext ctx)
    {
        rawmovement = ctx.ReadValue<Vector2>();
    }


    bool mustShot = false;
    private void OnShot(InputAction.CallbackContext obj )
    {
        if (shotDelay <= 0)
        {
            mustShot = true;
            shotDelay = initialDelay;
        }
    }
}
