using UnityEngine;

public class Gem : Collectible
{
    protected override void CollectItem()
    {
        GameManager.Instance.AddGems();
    }
}
