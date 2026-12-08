using UnityEngine;

namespace BrickBreaker
{
    public class Ball : MonoBehaviour
    {
        public float speed = 3f;
        public Vector3 ballDirection;
        public float yBound = 5.0f;
        public float xBound = 9.5f;
        public Transform dummy;
        public AudioSource audioSource;
        //public GameManager gameManager;
        public Transform paddle;
        Vector3[] directions = new Vector3[2]
        {
            new Vector3(1,1,0),
            new Vector3(-1,1,0),
           
        };
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            audioSource = GetComponent<AudioSource>();
            Application.targetFrameRate = 120;

            //Launch();
            //randomizing sprite

            ////randomizing direction
            //direction.x = values[Random.Range(0, values.Length)];
            //direction.y = values[Random.Range(0, values.Length)];
            GameManager.Instance.Reset += LockBall;
        }

        // Update is called once per frame
        void Update()
        {
            //Debug.Log("updated called");
            if (Input.GetKeyDown(KeyCode.Space))
            {
                //GameManager.Instance.RestartGame();
                Launch();
            }
            transform.position += ballDirection * Time.deltaTime * speed;

        }
        public void Launch()
        {
            ballDirection = directions[Random.Range(0, directions.Length)];
            this.transform.parent = null; //unparent
        }
        public void LockBall()
        {
            ballDirection = Vector3.zero;
            //parent to paddle
            this.transform.parent = paddle; //parent
            transform.localPosition = new Vector3(0.0f, 1.4f, 0.0f);
        }
        private void OnTriggerEnter2D(Collider2D collision)
        {
            Debug.Log("my name : " + gameObject.name + "other object :" +
               collision.gameObject.name);

            if (collision.gameObject.CompareTag("GameOver"))
            {
                
                //reset and launch the ball
                
                LockBall();
                //if (!gameManager.CheckWinCondition())
                //{
                //    Launch();
                //}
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

        private void OnDestroy()
        {
            GameManager.Instance.Reset -= LockBall;

        }
    }



}

