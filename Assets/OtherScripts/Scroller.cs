using Unity.Burst.Intrinsics;
using UnityEngine;
using UnityEngine.UI;

public class Scroller : MonoBehaviour
{
    [SerializeField] RawImage background;
    [SerializeField] RawImage backgroundBoss;
    [SerializeField] RawImage backgroundStars;
    [SerializeField] Levels levels;
    [SerializeField] private float x, y;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (levels.level < 5)
        {
            background.enabled = true;
            backgroundBoss.enabled = false;

            background.uvRect = new Rect(background.uvRect.position + new Vector2(x, y) * Time.deltaTime, background.uvRect.size);
            backgroundStars.uvRect = new Rect(backgroundStars.uvRect.position + new Vector2(x, y) * Time.deltaTime, backgroundStars.uvRect.size);
            switch (levels.level)
            {
                case 2:
                    background.color = Color.aquamarine;
                    break;
                case 3:
                    background.color = Color.yellow;
                    break;

                case 4:
                    background.color = Color.hotPink;
                    break;
            }
        }
        else
        {
            background.enabled = false;
            backgroundBoss.enabled = true;

            backgroundBoss.uvRect = new Rect(backgroundBoss.uvRect.position + new Vector2(x, y) * Time.deltaTime * 1.5f, backgroundBoss.uvRect.size);
            backgroundStars.uvRect = new Rect(backgroundStars.uvRect.position + new Vector2(x, y) * Time.deltaTime, backgroundStars.uvRect.size);
        }
    }
}
