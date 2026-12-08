using UnityEngine;

public class Test : MonoBehaviour
{
    //public Transform pointA;
    [SerializeField] private GameObject objectToSpawn;
    [SerializeField] private Transform parent;
    [SerializeField] float innerRadius = 5f;
    [SerializeField] float outerRadius = 7f;
    Vector3 direction;
    Vector3 mouseWorldPos;
    GameObject spawnedObject;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mouseWorldPos.z = 0;
            Debug.Log(mouseWorldPos);
            Vector3 randomPos = Random.insideUnitCircle;
            float randomRandge = Random.Range(innerRadius, outerRadius);

            spawnedObject = Instantiate(objectToSpawn, randomPos.normalized*randomRandge, Quaternion.identity,parent);
            
        }
        if (Input.GetMouseButtonDown(1))
        {
            Destroy(spawnedObject);

        }


    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(Vector3.zero, innerRadius);
        Gizmos.DrawWireSphere(Vector3.zero, outerRadius);
    }
}
