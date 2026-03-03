using UnityEngine;

public enum PotionType
{
    Potion1,
    Potion2,
    Poison
}

public class Potion : MonoBehaviour
{
    public PotionType potionType;
    public float fallSpeed = 5f;
    public int score = 1;
    private PotionSpawner spawner;
    private Camera mainCam;
    private float baseSpeed;
    private float speedBonus = 0f;

    void Awake()
    {
        mainCam = Camera.main;
        baseSpeed = fallSpeed;
    }


    public void Initialize(PotionSpawner owner)
    {
        spawner = owner;
    }

    void Update()
    {
        if (GameManager.Instance.CurrentState != GameManager.GameState.Playing)
            return;

        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime);

        if (IsBelowScreen())
        {
            OnMissed();
            spawner.ReturnToPool(this);
        }

    }

    public void SetSpeedBonus(float bonus)
    {
        speedBonus = bonus;
        fallSpeed = baseSpeed + speedBonus;
    }

    protected virtual void OnMissed()
    {
        GameManager.Instance.RegisterMiss();
    }

    protected virtual void OnCollected()
    {
        GameManager.Instance.OnPotionCollected(this);
    }

    public void ReturnToPool()
    {
        spawner.ReturnToPool(this);
    }

    bool IsBelowScreen()
    {
        Vector3 viewportPos = mainCam.WorldToViewportPoint(transform.position);
        return viewportPos.y < -0.1f;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        PotMovement pot = collision.GetComponent<PotMovement>();
        if (pot != null)
        {
            OnCollected();
            if (potionType == PotionType.Potion1)
                SoundManager.Instance.PlaySound(SoundType.Potion1Collect);
            else if (potionType == PotionType.Potion2)
                SoundManager.Instance.PlaySound(SoundType.Potion2Collect);
            else
            {
                SoundManager.Instance.PlaySound(SoundType.PoisonExplosion);
            }
        }
    }

}
