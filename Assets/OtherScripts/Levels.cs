using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class Levels : MonoBehaviour
{
    [Header("UI")]

    [SerializeField] TMP_Text levelUI;
    [SerializeField] TMP_Text enemiesUI;
    [SerializeField] TMP_Text enemiesText;

    public int level = 1;
    public int enemiesLeft = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        levelUI.text = level.ToString();
        enemiesUI.text = enemiesLeft.ToString();

    }

    // Update is called once per frame
    void Update()
    {

        switch (level)
        {
            case 1:
                if (enemiesLeft <= 0)
                {
                    level = 2;
                    levelUI.text = level.ToString();
                    enemiesLeft = 10;
                    enemiesUI.text = enemiesLeft.ToString();
                }
                break;
            case 2:
                if (enemiesLeft <= 0)
                {
                    level = 3;
                    levelUI.text = level.ToString();
                    enemiesLeft = 12;
                    enemiesUI.text = enemiesLeft.ToString();
                }
                break;
            case 3:
                if (enemiesLeft <= 0)
                {
                    level = 4;
                    levelUI.text = level.ToString();
                    enemiesLeft = 15;
                    enemiesUI.text = enemiesLeft.ToString();
                }
                break;
            case 4:
                if (enemiesLeft <= 0)
                {
                    level = 5;
                    levelUI.text = level.ToString();
                    enemiesUI.enabled = false;
                    enemiesText.text = "Kill the Boss";
                }
                break;
        }
    }
}