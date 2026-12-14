using UnityEngine;

public class Coin : Collectible
{
    protected override void CollectItem()
    {
        GameManager.Instance.AddCoins();
    }
}
