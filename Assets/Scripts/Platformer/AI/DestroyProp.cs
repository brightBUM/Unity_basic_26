using UnityEngine;

public class DestroyProp : MonoBehaviour,IDamageable
{
    [SerializeField] GameObject brokenObject;
    [SerializeField] GameObject normalObject;


    public void TakeDamage(float damage)
    {
        //swaps the normal with broken sprite
        normalObject.SetActive(false);
        brokenObject.SetActive(true);
        //vfx , sfx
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
