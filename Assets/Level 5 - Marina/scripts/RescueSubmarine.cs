using UnityEngine;

public class RescueSubmarine : MonoBehaviour
{
    public GameObject winPanel;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            winPanel.SetActive(true); 
            Time.timeScale = 0f; 
        }
    }
}