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


    public bool tripleShot = false;
    public float tripleShotTimer = 0;

    public int playerLives;

    public bool gameOver;

    private void Awake()
    {
        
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

    }



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }


    // Update is called once per frame
    void Update()
    {
        if (tripleShot)
        {
            tripleShotTimer -= Time.deltaTime;
            if (tripleShotTimer <= 0)
            {
                tripleShot = false;
            }
        }

        transform.position += (Vector3)(rawmovement * 10f) * Time.deltaTime;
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

         if (gameOver)
        {
           // OnDisable();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "enemy")
        {
            if (playerLives > 0)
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
        mustShot=true;
    }
}
