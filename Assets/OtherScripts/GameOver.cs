using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    [SerializeField] GameObject player;
    [SerializeField] GameObject overlay;
    public static GameManager instance { get; private set; }
    [SerializeField] private GameObject winOverlay;

    private void Awake()
    {
        instance = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        overlay.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (player.GetComponent<TwinBee>().gameOver)
        {
            overlay.SetActive(true);
        }

    }

    public void OnNewGameButton()
    {
        SceneManager.LoadScene(1);
    }

    public void OnQuitButton()
    {
        Application.Quit();
    }

    public void Win()
    {
        winOverlay.SetActive(true);
    }
}
