using UnityEngine;

public class KeyDrop : MonoBehaviour
{
    public float startHeightOffset = 6f;   // how high above its final spot the key starts
    public float fallSpeed = 4f;

    private Vector3 targetPos;
    private bool hasTarget = false;
    private bool falling = false;

    void Awake()
    {
        targetPos = transform.position;   // final position = where you placed the key in the scene
        hasTarget = true;
    }

    void OnEnable()
    {
        if (!hasTarget) return;

        transform.position = targetPos + Vector3.up * startHeightOffset;
        falling = true;
    }

    void Update()
    {
        if (!falling) return;

        transform.position = Vector3.MoveTowards(transform.position, targetPos, fallSpeed * Time.deltaTime);

        if (transform.position == targetPos)
            falling = false;
    }
}