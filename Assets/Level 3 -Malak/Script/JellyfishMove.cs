
using UnityEngine;

public class JellyfishMove : MonoBehaviour
{
    public float speed = 1.5f;
    public float height = 0.5f;

    private float startY;

    void Start()
    {
        startY = transform.position.y;
    }

    void Update()
    {
        float newY = startY +
            Mathf.Sin(Time.time * speed) * height;

        transform.position = new Vector3(
            transform.position.x,
            newY,
            transform.position.z
        );
    }
}
