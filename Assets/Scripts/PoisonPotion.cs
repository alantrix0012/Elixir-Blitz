using UnityEngine;

public class PoisonPotion : Potion
{
    protected override void OnCollected()
    {
        GameManager.Instance.GameOverWithDelay(1);
        ReturnToPool();
    }

    protected override void OnMissed()
    {
        // Do nothing (poison does not count as miss)
    }
}
