using UnityEngine;

public class BoarAI : MonoBehaviour,IDamageable
{
    public float health = 100;
   
    public void TakeDamage(float damage)
    {
        //reduce health 
        health -= damage;
        //update healthbar
        //if no health , die
        if(health<=0)
        {
            Destroy(gameObject);
        }
        //death anim , vfx , sfx
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
