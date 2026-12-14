using UnityEngine;

public class Key : Collectible
{
    protected override void CollectItem()
    {
        GameManager.Instance.AddKeys();
    }
}
