using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public string isRun = "isRun"; // اسم الـ Bool في الـ Animator لو موجود

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        // تقليل التزحلق تحت المية
        rb.linearDamping = 6f;
    }

    void Update()
    {
        float x = 0f;
        float y = 0f;
        bool moving = false;

        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
        {
            x = 1f;
            moving = true;
            sr.flipX = false; // تبص يمين بشكل طبيعي
        }
        else if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
        {
            x = -1f;
            moving = true;
            sr.flipX = true; // تتعكس عشان تبص شمال
        }

        if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
        {
            y = 1f;
            moving = true;
        }
        else if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
        {
            y = -1f;
            moving = true;
        }

        if (animator != null && !string.IsNullOrEmpty(isRun))
        {
            animator.SetBool(isRun, moving);
        }

        Vector2 dir = new Vector2(x, y).normalized;
        rb.linearVelocity = dir * moveSpeed;
    }
}