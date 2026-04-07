using UnityEngine;
using System.Collections.Generic;

public class LevelGenerator : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject[] platformPrefabs; // 0 Ч обычна€, 1 Ч преп€тствие

    [Header("Generation Settings")]
    public int levelLength = 10;
    public float stepDistance = 2.5f;
    public float startZ = 0f;
    [Range(0f, 1f)]
    public float obstacleChance = 0.3f;

    private List<GameObject> spawnedPlatforms = new List<GameObject>();

    private void Start()
    {
        GenerateLevel();
    }

    private void GenerateLevel()
    {
        for (int i = 0; i < levelLength; i++)
        {
            float zPos = startZ + i * stepDistance;
            Vector3 position = new Vector3(0f, 0f, zPos);

            // ¬ыбор типа платформы: перва€ всегда обычна€
            int prefabIndex = 0;
            if (i > 0 && Random.value < obstacleChance)
            {
                prefabIndex = 1; // преп€тствие
            }

            GameObject newPlatform = Instantiate(platformPrefabs[prefabIndex], position, Quaternion.identity);
            spawnedPlatforms.Add(newPlatform);
        }
    }
}