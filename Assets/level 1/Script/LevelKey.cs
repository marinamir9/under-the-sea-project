using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelKey : MonoBehaviour
{
    public string nextSceneName = "Level2";   
    private bool used = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (used) return;

        if (other.CompareTag("Player"))
        {
            used = true;
            SceneManager.LoadScene(nextSceneName);
        }
    }
}