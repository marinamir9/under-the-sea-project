
using UnityEngine;

public class FishMove : MonoBehaviour
{
    public float speed = 2f;

    private int direction = 1;
    private float leftLimit;
    private float rightLimit;
    private SpriteRenderer fishSprite;
    private Camera cam;

    void Start()
    {
        cam = Camera.main;
        fishSprite = GetComponent<SpriteRenderer>();

        float distance = Mathf.Abs(cam.transform.position.z);

        leftLimit = cam.ViewportToWorldPoint(
            new Vector3(0, 0.5f, distance)).x;

        rightLimit = cam.ViewportToWorldPoint(
            new Vector3(1, 0.5f, distance)).x;

        float halfWidth = fishSprite.bounds.extents.x;

        leftLimit += halfWidth;
        rightLimit -= halfWidth;
    }

    void Update()
    {
        transform.position += Vector3.right *
            direction * speed * Time.deltaTime;

        if (transform.position.x >= rightLimit)
        {
            direction = -1;
            fishSprite.flipX = true;
        }
        else if (transform.position.x <= leftLimit)
        {
            direction = 1;
            fishSprite.flipX = false;
        }
    }
}
