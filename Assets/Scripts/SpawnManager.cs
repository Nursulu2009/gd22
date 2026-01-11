using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] animalPrefabs;
    private float spawnRangeX = 10f;
    private float spawnRangeY = -3f;
    private float spawnPosZ = 30f;
    private float startDelay = 2f;

    [SerializeField] private float maxSpawnInterval = 3f;
    [SerializeField] private float minSpawnInterval = 1f;
    [SerializeField] private float minPossibleInterval = 0.3f; // минимальный интервал
    [SerializeField] private float intervalDecreaseAmount = 0.2f; // на сколько уменьшаем каждые 10 секунд
    [SerializeField] private float decreaseInterval = 10f; // каждые 10 секунд

    private GameManager gameManager;

    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
        StartCoroutine(SpawnAnimals());
        StartCoroutine(DecreaseSpawnIntervalOverTime());
    }

    void SpawnRandomAnimal()
    {
        int animalIndex = Random.Range(0, animalPrefabs.Length);
        float randomX = Random.Range(spawnRangeY, spawnRangeX);
        Vector3 spawnPos = new Vector3(randomX, 0, spawnPosZ);

        Instantiate(
            animalPrefabs[animalIndex],
            spawnPos,
            animalPrefabs[animalIndex].transform.rotation
        );
    }

    private IEnumerator SpawnAnimals()
    {
        yield return new WaitForSeconds(startDelay);

        while (gameManager != null && !gameManager.isGameOver)
        {
            SpawnRandomAnimal();

            // Случайный интервал между min и max
            float randomInterval = Random.Range(minSpawnInterval, maxSpawnInterval);
            yield return new WaitForSeconds(randomInterval);
        }
    }

    private IEnumerator DecreaseSpawnIntervalOverTime()
    {
        while (gameManager != null && !gameManager.isGameOver)
        {
            yield return new WaitForSeconds(decreaseInterval);

            // Уменьшаем интервалы, но не ниже минимального значения
            minSpawnInterval = Mathf.Max(minPossibleInterval, minSpawnInterval - intervalDecreaseAmount);
            maxSpawnInterval = Mathf.Max(minPossibleInterval, maxSpawnInterval - intervalDecreaseAmount);
        }
    }
}

