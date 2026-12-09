using System.Collections;
using UnityEngine;


public class EnemyInstantiator : MonoBehaviour
{

    [Header("Prefabs")]
    [SerializeField] Levels levels;
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] GameObject enemyPrefab1;
    [SerializeField] GameObject enemyPrefab2;

    [Header("SpawnArea")]
    [SerializeField] Transform topLeft;
    [SerializeField] Transform bottomRight;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(InstantiateCoroutine());
    }

    IEnumerator InstantiateCoroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(1.2f);
            float randX = Random.Range(topLeft.position.x, bottomRight.position.x);
            float randY = Random.Range(topLeft.position.y, bottomRight.position.y);

            Vector3 instantiationPosition = new Vector3(randX, randY, 0f);
            int roll = Random.Range(0, 2);

            print(roll);
            switch (roll)
            {
                case 0:
                    Instantiate(enemyPrefab1, instantiationPosition, Quaternion.identity);
                    break;
                case 1:
                    Instantiate(enemyPrefab2, instantiationPosition, Quaternion.identity);
                    break;
                default:
                    Instantiate(enemyPrefab, instantiationPosition, Quaternion.identity);
                    break;

            }


        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
