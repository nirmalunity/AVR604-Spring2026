using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class AsteroidManager : MonoBehaviour
{
    [SerializeField]
    private int m_startingAsteroids;

    [SerializeField]
    private int m_maximumAsteroids = 10;

    [SerializeField]
    private float m_asteroidSpawnDelay = 1f;

    [SerializeField]
    private List<GameObject> m_asteroidPrefabs;

    [SerializeField]
    private GameObject m_collectiblePrefab;

    [SerializeField]
    private int[] m_numToSpawnonDestroy;

    [SerializeField]
    private Rect m_SpawnArea;

    private int m_currentAsteroidCount;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawnInitialAsteroids());
    }

    private IEnumerator SpawnInitialAsteroids()
    {
        for (int i = 0; i < m_startingAsteroids; i++)
        {
            yield return new WaitForSeconds(m_asteroidSpawnDelay);

            Vector2 spawnPoint = GetSpawnPoint();
            SpawnRandomAsteroid(3, spawnPoint);
        }

        StartCoroutine(AsteroidSpawner());
    }

    private Vector2 GetSpawnPoint()
    {
        int side = Random.Range(0, 4);
        float x = 0;
        float y = 0;
        switch (side)
        {
            case 0:
                x = Random.Range(m_SpawnArea.xMin, m_SpawnArea.xMax);
                y = m_SpawnArea.yMax;
                break;
            case 1:

                x = m_SpawnArea.xMin;
                y = Random.Range(m_SpawnArea.yMin, m_SpawnArea.yMax);
                break;
            case 2:
                x = Random.Range(m_SpawnArea.xMin, m_SpawnArea.xMax);
                y = m_SpawnArea.yMin;
                break;
            case 3:
                x = m_SpawnArea.xMax;
                y = Random.Range(m_SpawnArea.yMin, m_SpawnArea.yMax);
                break;
        }
        return new Vector2(x, y);
    }

    private IEnumerator AsteroidSpawner()
    {
        while (m_currentAsteroidCount >= m_maximumAsteroids)
        {
            yield return new WaitForEndOfFrame();
        }
        Vector2 spawnPoint = GetSpawnPoint();

        /*   Vector2 spawnPoint = new Vector2(
              Random.Range(m_SpawnArea.xMin, m_SpawnArea.xMax),
              Random.Range(m_SpawnArea.yMin, m_SpawnArea.yMax)
          ); */

        yield return new WaitForSeconds(m_asteroidSpawnDelay);

        SpawnRandomAsteroid(3, spawnPoint);

        StartCoroutine(AsteroidSpawner());
    }

    private void SpawnRandomAsteroid(int size, Vector2 spawnPoint)
    {
        IEnumerable<GameObject> sizePrefabs = m_asteroidPrefabs.Where(
            (x) => x.GetComponent<AsteroidController>().Size == size
        );
        if (sizePrefabs == null || sizePrefabs.Count() <= 0)
        {
            Debug.LogError("No asteroid prefabs found for size: " + size);
            return;
        }
        int index = Random.Range(0, sizePrefabs.Count());
        GameObject asteroidToSpawn = Instantiate(sizePrefabs.ElementAt(index), transform);

        asteroidToSpawn.transform.position = spawnPoint;
        AsteroidController asteroidController = asteroidToSpawn.GetComponent<AsteroidController>();
        asteroidController.OnAsteroidDestroyed += HandleAsteroidDestroyed;
        if (size == 3)
        {
            m_currentAsteroidCount++;
        }
    }

    private void HandleAsteroidDestroyed(AsteroidController asteroid)
    {
        int size = asteroid.Size;
        Vector2 asteroidPosition = asteroid.transform.position;
        Destroy(asteroid.gameObject);
        GameEvents.Instance.AddToScore(1);
        if (size == 3)
        {
            m_currentAsteroidCount--;
        }
        size--;
        int numToSpawn = m_numToSpawnonDestroy[size];

        if (size > 0)
        {
            SpawnCollectible(asteroidPosition);

            for (int i = 0; i < numToSpawn; i++)
            {
                SpawnRandomAsteroid(size, (Random.insideUnitCircle * 5f) + asteroidPosition);
            }
        }
    }

    private void SpawnCollectible(Vector2 position)
    {
        if (Random.Range(0f, 1f) < 0.5f)
        {
            GameObject collectible = Instantiate(
                m_collectiblePrefab,
                position,
                Quaternion.identity
            );
            collectible.transform.position = position;
        }
    }

    // Update is called once per frame
    void Update() { }
}
