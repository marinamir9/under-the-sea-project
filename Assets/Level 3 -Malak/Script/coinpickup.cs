using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    [SerializeField] private AudioClip coinClip;
    private bool collected = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        bool isPlayer = collision.CompareTag("Player") || collision.transform.root.CompareTag("Player");
        if (!isPlayer || collected)
        {
            return;
        }

        collected = true;

        if (coinClip != null)
        {
            AudioSource.PlayClipAtPoint(coinClip, transform.position);
        }

        if (ScoreManager.instance != null)
        {
            ScoreManager.instance.AddScore(1);
        }

        StarfishGlow[] stars = FindObjectsByType<StarfishGlow>(FindObjectsSortMode.None);
        foreach (StarfishGlow star in stars)
        {
            star.Glow();
        }

        Destroy(gameObject);
    }
}