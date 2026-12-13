using UnityEngine;

public class RockSpawner : MonoBehaviour
{
    public GameObject rockPrefab;
    public float spawnTime = 1.5f; 
    public float horizontalRange = 8f; 

    void Start()
    {
        InvokeRepeating("DropRock", 1f, spawnTime);
    }

    void DropRock()
    {
        float randomX = Random.Range(-horizontalRange, horizontalRange);
        Vector2 position = new Vector2(transform.position.x + randomX, transform.position.y);

        GameObject rock = Instantiate(rockPrefab, position, Quaternion.identity);
        Destroy(rock, 6f); 
    }
}