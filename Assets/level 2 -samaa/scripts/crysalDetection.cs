using UnityEngine;

public class crystalDetection : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Destroy(gameObject);
            CrystalManager.crystalCount++;
        }
    }
}