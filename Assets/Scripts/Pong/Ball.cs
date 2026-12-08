using UnityEngine;

namespace Pong
{
    public class Ball : MonoBehaviour
    {
        public float speed = 3f;
        public Vector3 ballDirection;
        public float yBound = 5.0f;
        public float xBound = 9.5f;
        public Transform dummy;
        public AudioSource audioSource;
        public GameManager gameManager;
        Vector3[] directions = new Vector3[4]
        {
            new Vector3(1,1,0),
            new Vector3(-1,1,0),
            new Vector3(1,-1,0),
            new Vector3(-1,-1,0),
        };
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            audioSource = GetComponent<AudioSource>();
            Application.targetFrameRate = 120;

            Launch();
            //randomizing sprite
            
            ////randomizing direction
            //direction.x = values[Random.Range(0, values.Length)];
            //direction.y = values[Random.Range(0, values.Length)];
        }

        // Update is called once per frame
        void Update()
        {
            //Debug.Log("updated called");
            if (Input.GetKeyDown(KeyCode.Space))
            {
                gameManager.ResetGame();
                Launch();
            }
            transform.position += ballDirection * Time.deltaTime * speed;

        }
        public void Launch()
        {
            ballDirection = directions[Random.Range(0, directions.Length)];
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            Debug.Log("my name : " + gameObject.name + "other object :" +
               collision.gameObject.name);

            if (collision.gameObject.CompareTag("P1_point"))
            {
                gameManager.AddP1Point();
                //reset and launch the ball
                transform.position = Vector3.zero;
                ballDirection = Vector3.zero;
                if (!gameManager.CheckWinCondition())
                {
                    Launch();
                }
                return;
            }
            if (collision.gameObject.CompareTag("P2_point"))
            {
                gameManager.AddP2Point();
               
                //reset and launch the ball
                transform.position = Vector3.zero;
                ballDirection = Vector3.zero;
                if (!gameManager.CheckWinCondition())
                {
                    Launch();
                }
                return;

            }

            Vector3 inVector = ballDirection;
            Vector3 normal;
            Vector3 reflected;

            Vector3 closest = collision.ClosestPoint(transform.position);
            normal = transform.position - closest;
            normal = normal.normalized;
            reflected = Vector3.Reflect(inVector, normal);
            ballDirection = reflected;

            dummy.position = closest;
            audioSource.Play();
            //Debug.Break();
        }
    }

}

