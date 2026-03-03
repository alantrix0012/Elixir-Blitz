using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System;

[System.Serializable]
public class WeightedPotion
{
    public Potion potionPrefab;
    [Range(0, 100)]
    public int spawnPercentage;

    [HideInInspector]
    public List<Potion> pool;
}

public class PotionSpawner : MonoBehaviour
{
    public WeightedPotion[] potionPrefabs;

    public int poolSizePerType = 10;
    [Range(0, 3)]
    public float spawnMinInterval = 1;
    [Range(0, 3)]
    public float spawnMaxInterval = 2;

    private Camera mainCam;
    private float timer;
    private float[] laneX = new float[3];
    private bool initialized = false;
    [SerializeField] private float speedIncreaseInterval = 10f;
    [SerializeField] private float speedIncreaseAmount = 0.5f;
    private float currentSpeedBonus = 0f;
    private float nextSpawnTime;


    void Start()
    {
        mainCam = Camera.main;
    }

    void Update()
    {
        if (GameManager.Instance.CurrentState != GameManager.GameState.Playing)
            return;

        timer += Time.deltaTime;

        if (timer >= nextSpawnTime)
        {
            SpawnPotion();
            timer = 0f;
            nextSpawnTime = UnityEngine.Random.Range(spawnMinInterval, spawnMaxInterval);
        }
    }


    public void InitializeSpawner()
    {
        nextSpawnTime = UnityEngine.Random.Range(spawnMinInterval, spawnMaxInterval);

        if (!initialized)
        {
            CalculateLanePositions();
            CreatePools();
            StartCoroutine(IncreaseSpeedOverTime());
            initialized = true;
        }

        timer = 0f;
    }

    public void ResetSpawner()
    {
        timer = 0f;

        foreach (var type in potionPrefabs)
        {
            foreach (Potion p in type.pool)
            {
                p.gameObject.SetActive(false);
            }
        }
    }

    private IEnumerator IncreaseSpeedOverTime()
    {
        while (true)
        {
            yield return new WaitForSeconds(speedIncreaseInterval);

            if (GameManager.Instance.CurrentState != GameManager.GameState.Playing)
                continue;

            currentSpeedBonus += speedIncreaseAmount;
            currentSpeedBonus = Mathf.Min(currentSpeedBonus, 4f);

            foreach (var type in potionPrefabs)
            {
                foreach (Potion p in type.pool)
                {
                    if (p.gameObject.activeInHierarchy)
                    {
                        p.SetSpeedBonus(currentSpeedBonus);
                    }
                }
            }
        }
    }


    void CreatePools()
    {
        foreach (var type in potionPrefabs)
        {
            type.pool = new List<Potion>();

            for (int i = 0; i < poolSizePerType; i++)
            {
                GameObject obj = Instantiate(type.potionPrefab.gameObject, transform);
                Potion potion = obj.GetComponent<Potion>();
                potion.Initialize(this);

                obj.SetActive(false);
                type.pool.Add(potion);
            }
        }
    }

    void SpawnPotion()
    {
        WeightedPotion selectedType = GetWeightedPotionType();
        if (selectedType == null) return;

        Potion potion = GetInactiveFromPool(selectedType);
        if (potion == null) return;

        int randomLane = UnityEngine.Random.Range(0, 3);

        Vector3 spawnPos = new Vector3(
            laneX[randomLane],
            GetSpawnY(),
            0
        );

        potion.transform.position = spawnPos;
        potion.SetSpeedBonus(currentSpeedBonus);
        potion.gameObject.SetActive(true);
    }

    WeightedPotion GetWeightedPotionType()
    {
        int totalWeight = 0;

        foreach (var type in potionPrefabs)
            totalWeight += type.spawnPercentage;

        int randomValue = UnityEngine.Random.Range(0, totalWeight);
        int currentWeight = 0;

        foreach (var type in potionPrefabs)
        {
            currentWeight += type.spawnPercentage;

            if (randomValue < currentWeight)
                return type;
        }

        return null;
    }

    Potion GetInactiveFromPool(WeightedPotion type)
    {
        foreach (Potion p in type.pool)
        {
            if (!p.gameObject.activeInHierarchy)
                return p;
        }
        return null;
    }

    public void ReturnToPool(Potion potion)
    {
        potion.gameObject.SetActive(false);
    }

    void CalculateLanePositions()
    {
        laneX[0] = ViewportToWorldX(0.2f);
        laneX[1] = ViewportToWorldX(0.5f);
        laneX[2] = ViewportToWorldX(0.8f);
    }

    float ViewportToWorldX(float viewportX)
    {
        Vector3 viewportPos = new Vector3(viewportX, 1.1f, 0);
        return mainCam.ViewportToWorldPoint(viewportPos).x;
    }

    float GetSpawnY()
    {
        Vector3 viewportPos = new Vector3(0, 1.1f, 0);
        return mainCam.ViewportToWorldPoint(viewportPos).y;
    }
}
