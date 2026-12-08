using UnityEngine;

namespace RPS
{
public class Player : MonoBehaviour
{   
    // 0 - rock
    // 1 - paper
    // 2 - scissor
    public int id = 0;
    public float speed = 3f;
    public Vector3 direction;
    public float yBound = 5.0f;
    public float xBound = 9.5f;

    public AudioSource audioSource;
    public Sprite[] sprites;
    public int[] values = { 0,1,-1};
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        Application.targetFrameRate = 120;

        //randomizing sprite
        int randomInt = Random.Range(0, 3);
        GetComponent<SpriteRenderer>().sprite = sprites[randomInt];
        this.id = randomInt;

        //randomizing direction
        direction.x = values[Random.Range(0, values.Length)];
        direction.y = values[Random.Range(0, values.Length)];
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log("updated called");
        
        
        if(transform.position.y >= yBound || transform.position.y <= -yBound)
        {
            direction.y = -direction.y;
            audioSource.Play();
        }  
       
        if (transform.position.x >= xBound || transform.position.x <= -xBound)
        {
            direction.x = -direction.x;
            audioSource.Play();
        }
        transform.position += direction * Time.deltaTime * speed;

    }

   
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Debug.Log("my name : " + gameObject.name + "other object :" +
        //   collision.gameObject.name);  

        var otherPlayer = collision.gameObject.GetComponent<Player>();

        if(this.id==0 && otherPlayer.id==1)
        {
            //other object wins
            //convert to other object
            this.id = 1;
        }
        if (this.id == 1 && otherPlayer.id == 2)
        {
            //other object wins
            //convert to other object
            this.id = 2;
        }
        if (this.id == 2 && otherPlayer.id == 0)
        {
            //other object wins
            //convert to other object
            this.id = 0;
            
        }
        GetComponent<SpriteRenderer>().sprite = sprites[id];
    }
}
}

