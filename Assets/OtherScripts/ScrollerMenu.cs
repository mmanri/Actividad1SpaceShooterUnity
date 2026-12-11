using UnityEngine;
using UnityEngine.UI;

public class ScrollerMenu : MonoBehaviour
{
    [SerializeField] RawImage background;
    [SerializeField] RawImage background2;
    [SerializeField] private float x, y;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        background.uvRect = new Rect(background.uvRect.position + new Vector2(x, y) * Time.deltaTime, background.uvRect.size);
        background2.uvRect = new Rect(background2.uvRect.position + new Vector2(x, y) * Time.deltaTime, background2.uvRect.size);
    }

}
