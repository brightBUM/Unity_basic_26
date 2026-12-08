using UnityEngine;

namespace Pong
{
    public class Paddle : MonoBehaviour
    {
        public float paddleSpeed = 3f;
        public int id = 1; //p1(w&s) or p2(up & down)
        float yInput;
        float yLimit = 4;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
        
        }
    
        // Update is called once per frame
        void Update()
        {
           
    
            //float input 
            //get axis returns -1 to 1 
            //returns 0 for no input
            if (id == 1)
            {
                yInput = Input.GetAxis("Vertical_P1");
    
            }
            if (id==2)
            {
                yInput = Input.GetAxis("Vertical_P2");
    
            }
            //Debug.Log("y input : " + yInput);
            transform.position += Vector3.up * yInput * paddleSpeed *Time.deltaTime;
            //clamp
            var yValue = transform.position.y;
            yValue = Mathf.Clamp(yValue, -yLimit, yLimit);
            transform.position = new Vector3(transform.position.x, yValue, transform.position.z);
        }
    }
}

