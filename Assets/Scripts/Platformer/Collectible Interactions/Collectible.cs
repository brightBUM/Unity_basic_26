using UnityEngine;

public class Collectible : MonoBehaviour
{
    [SerializeField] AudioSource audioSourcePrefab;
    [SerializeField] GameObject vfxPrefab;
    protected void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            var audioSourceGO = Instantiate(audioSourcePrefab);
            audioSourceGO.Play();

            //spawn particle vfx

            CollectItem();
            Destroy(this.gameObject);
        }
    }

    protected virtual void CollectItem()
    {

    }
}
