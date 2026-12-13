using UnityEngine;

public class Collectible : MonoBehaviour
{
    private bool collected = false;   // prevents counting the same piece twice

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Touched by: " + other.name + " | tag: " + other.tag);

        if (collected) return;

        if (other.CompareTag("Player"))
        {
            collected = true;
            GameManager.Instance.AddPiece();
            Destroy(gameObject);
        }
    }
}