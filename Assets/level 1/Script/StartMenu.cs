using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenu : MonoBehaviour
{
    public string level1 = "Level1";

    public void PlayGame()
    {
        SceneManager.LoadScene(level1);
    }
}