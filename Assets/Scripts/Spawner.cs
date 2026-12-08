using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private GameObject obstaclePrefab;
    [SerializeField] private Transform spawnTransform;
    [SerializeField] private SpriteRenderer squareSprite;
    [SerializeField] private float fadeDelay;
    [Range(0.5f,5f)]
    [SerializeField] private float minSpawnDelay;
    [Range(0.5f,5f)]
    [SerializeField] private float maxSpawnDelay;
    private Color color;
    private Coroutine coroutine;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        color = squareSprite.color;
        coroutine = StartCoroutine(DelayCouroutine());
        //StartCoroutine(FadeSpriteAndDestroy());
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Q))
        {
            StopCoroutine(coroutine);

        }
        StartCoroutine(DelayCouroutine());

    }

    IEnumerator DelayCouroutine()
    {
        while(true)
        {
            Debug.Log("delay method called");
            var randomX = Random.Range(-9.0f, 9.0f);
            var spawnPos = new Vector3(randomX, spawnTransform.position.y, spawnTransform.position.z);
            var spawnedObject = Instantiate(obstaclePrefab,
                                            spawnPos, 
                                            Quaternion.identity);
            StartCoroutine(FadeSpriteAndDestroy(spawnedObject));

            var randomDelay = Random.Range(minSpawnDelay, maxSpawnDelay);
            Debug.Log("next spawn delay - " + randomDelay);
            yield return new WaitForSeconds(randomDelay);

        }
        
    }
    IEnumerator FadeSpriteAndDestroy(GameObject spawnedObject)
    {
        var spawnedSpriteRenderer = spawnedObject.GetComponent<SpriteRenderer>();
        var color = spawnedSpriteRenderer.color;
        while(color.a>0)
        {
            color.a -= Time.deltaTime/fadeDelay;
            spawnedSpriteRenderer.color = color;
            yield return null;
        }
    }

    IEnumerator SecondCoRoutine()
    {
        yield return new WaitForSeconds(2.0f);

        Debug.Log("second coroutine");

    }
}
