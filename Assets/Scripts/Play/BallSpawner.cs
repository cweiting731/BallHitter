using UnityEngine;

public class BallSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject normalBallPrefab;
    public GameObject purpleBallPrefab;

    [Header("Spawn Settings")]
    public float spawnIntervalMin = 1f;
    public float spawnIntervalMax = 2f;

    public float spawnRangeX = 0.4f;
    public float spawnRangeY = 0.3f;
    public float spawnZ = 2.5f;

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    System.Collections.IEnumerator SpawnRoutine()
    {
        while (true)
        {
            SpawnBall();

            float waitTime = Random.Range(spawnIntervalMin, spawnIntervalMax);
            yield return new WaitForSeconds(waitTime);
        }
    }

    void SpawnBall()
    {
        GameObject prefab;

        // 50% 機率生成紫球
        if (Random.value < 0.5f)
        {
            prefab = purpleBallPrefab;
        }
        else
        {
            prefab = normalBallPrefab;
        }

        // 設置生成位置為children物件
        // 在該位置隨機x, y +-5單位內，z固定
        float randomX = Random.Range(-0.5f, 0.5f);
        float randomY = Random.Range(0f, 0.5f);
        Vector3 spawnPos = new Vector3(transform.position.x + randomX, transform.position.y + randomY, transform.position.z);

        Instantiate(prefab, spawnPos, Quaternion.identity, transform);
    }

    public void StopSpawning()
    {
        StopAllCoroutines();
    }

    public void ClearBalls()
    {
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }
    }
}