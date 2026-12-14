
using UnityEngine;
using System.Collections;

public class StarfishGlow : MonoBehaviour
{
    private SpriteRenderer sr;
    private Color originalColor;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();

        if (sr != null)
            originalColor = sr.color;
    }

    public void Glow()
    {
        if (sr == null)
            return;

        StopAllCoroutines();
        StartCoroutine(GlowEffect());
    }

    IEnumerator GlowEffect()
    {
        for (int i = 0; i < 3; i++)
        {
            sr.color = Color.yellow;

            yield return new WaitForSeconds(0.25f);

            sr.color = originalColor;

            yield return new WaitForSeconds(0.25f);
        }
    }
}
