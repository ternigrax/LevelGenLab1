using UnityEngine;
using System.Collections.Generic;

public class LevelGeneratorInfinite : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject[] platformPrefabs;

    [Header("Generation Settings")]
    public float stepDistance = 2.5f;
    public float generationThreshold = 10f; // когда до края осталось 10 метров - строим новую
    public float removeThreshold = 15f;     // удаляем платформу, если она отстала на 15 метров

    [Header("References")]
    public Transform player; // Ссылка на игрока, чтобы знать, где он находится

    private List<GameObject> spawnedPlatforms = new List<GameObject>();

    private void Start()
    {
        if (player == null) return;

        // Генерируем первые 3 платформы БЕЗОПАСНЫМИ (ровно в центре, без препятствий)
        for (int i = 0; i < 3; i++)
        {
            GenerateNextPlatform(true);
        }

        // Генерируем еще 5 обычных случайных платформ
        for (int i = 0; i < 5; i++)
        {
            GenerateNextPlatform(false);
        }
    }

    private void Update()
    {
        if (player == null) return;
        float playerZ = player.position.z;
        float lastPlatformZ = spawnedPlatforms[spawnedPlatforms.Count - 1].transform.position.z;

        // Если расстояние от игрока до последней платформы меньше порога - строим еще одну
        if (lastPlatformZ - playerZ < generationThreshold)
        {
            GenerateNextPlatform(false);
        }

        // Удаление старых платформ, оставшихся далеко позади
        if (spawnedPlatforms.Count > 0 && spawnedPlatforms[0].transform.position.z < playerZ - removeThreshold)
        {
            Destroy(spawnedPlatforms[0]);
            spawnedPlatforms.RemoveAt(0);
        }
    }

    
    private void GenerateNextPlatform(bool isSafe = false)
    {
        float zPos = (spawnedPlatforms.Count == 0) ? 0f : spawnedPlatforms[spawnedPlatforms.Count - 1].transform.position.z + stepDistance;

        float xPos = 0f;
        int prefabIndex = 0;

        // Если платформа НЕ безопасная, тогда включаем рандом
        if (!isSafe)
        {
            xPos = Random.Range(-1.5f, 1.5f); // Твой рандом по X
            prefabIndex = Random.value < 0.3f ? 1 : 0; // Шанс препятствия
        }

        Vector3 position = new Vector3(xPos, 0f, zPos);
        GameObject newPlatform = Instantiate(platformPrefabs[prefabIndex], position, Quaternion.identity);
        spawnedPlatforms.Add(newPlatform);
    }
}