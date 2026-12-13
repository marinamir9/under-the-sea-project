using UnityEngine;

public class AirBubble : MonoBehaviour
{
    public float oxygenBonus = 25f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            
            OxygenSystem ox = FindFirstObjectByType<OxygenSystem>();
            if (ox != null)
            {
                ox.AddOxygen(oxygenBonus);
            }
            Destroy(gameObject);
        }
    }
}