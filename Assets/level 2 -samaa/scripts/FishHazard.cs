using UnityEngine;

public class FishHazard : MonoBehaviour
{
    public float speed = 2.5f;
    public float minX = -8f, maxX = 8f;
    public float minY = -3f, maxY = 3f;

    Vector2 dir;

    void Start()
    {
        dir = Random.insideUnitCircle.normalized;
    }

    void Update()
    {
        Vector3 p = transform.position;

        p += (Vector3)(dir * speed * Time.deltaTime);

        if (p.x < minX || p.x > maxX)
        {
            dir.x *= -1;
            p.x = Mathf.Clamp(p.x, minX, maxX);
        }

        if (p.y < minY || p.y > maxY)
        {
            dir.y *= -1;
            p.y = Mathf.Clamp(p.y, minY, maxY);
        }

        transform.position = p;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            other.gameObject.SetActive(false);
            Time.timeScale = 0;
        }
    }
}