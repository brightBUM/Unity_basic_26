using UnityEngine;

public class Collectible : MonoBehaviour
{
    [SerializeField] AudioSource audioSourcePrefab;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            var audioSourceGO = Instantiate(audioSourcePrefab);
            audioSourceGO.Play();
            //add coin to the player inventory
            Destroy(this.gameObject);
        }
    }
}
