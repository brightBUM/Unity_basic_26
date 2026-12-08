using UnityEngine;

namespace BrickBreaker
{
    public class Paddle : MonoBehaviour
    {
        public float paddleSpeed = 3f;
        float xInput;
        float xLimit = 8;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            GameManager.Instance.Reset += ResetPosition;
        }
    
        // Update is called once per frame
        void Update()
        {
            if (GameManager.Instance.gameOver)
                return;

            //float input 
            //get axis returns -1 to 1 
            xInput = Input.GetAxis("Horizontal");
            //Debug.Log("x input : " + xInput);
            transform.position += Vector3.right * xInput * paddleSpeed *Time.deltaTime;
            //clamp
            var xValue = transform.position.x;
            xValue = Mathf.Clamp(xValue, -xLimit, xLimit);
            transform.position = new Vector3(xValue, transform.position.y, transform.position.z);


        }

        public void ResetPosition()
        {
            transform.position = new Vector3(0, -3.75f, 0);
        }

        private void OnDestroy()
        {
            GameManager.Instance.Reset -= ResetPosition;

        }
    }
}

