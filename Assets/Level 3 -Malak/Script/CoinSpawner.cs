
using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    public GameObject coinPrefab;
    public float spawnInterval = 1.5f;

    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;

        InvokeRepeating(
            nameof(SpawnCoin),
            1f,
            spawnInterval
        );
    }

    void SpawnCoin()
    {
        if (coinPrefab == null || mainCamera == null)
            return;

        float randomX = Random.Range(0.05f, 0.95f);

        Vector3 spawnPosition =
            mainCamera.ViewportToWorldPoint(
                new Vector3(
                    randomX,
                    1.1f,
                    -mainCamera.transform.position.z
                )
            );

        spawnPosition.z = 0;

        Instantiate(
            coinPrefab,
            spawnPosition,
            Quaternion.identity
        );
    }
}
