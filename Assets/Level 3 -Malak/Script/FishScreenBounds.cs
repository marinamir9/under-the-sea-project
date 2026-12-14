
using UnityEngine;

public class FishScreenBounds : MonoBehaviour
{
    private Camera cam;
    private float halfWidth;

    void Start()
    {
        cam = Camera.main;

        halfWidth = GetComponent<SpriteRenderer>()
            .bounds.extents.x;
    }

    void Update()
    {
        Vector3 pos = transform.position;

        float left = cam.ViewportToWorldPoint(
            new Vector3(0, 0, 0)).x + halfWidth;

        float right = cam.ViewportToWorldPoint(
            new Vector3(1, 0, 0)).x - halfWidth;

        if (pos.x < left || pos.x > right)
        {
            pos.x = Mathf.Clamp(pos.x, left, right);
            transform.position = pos;
        }
    }
}
