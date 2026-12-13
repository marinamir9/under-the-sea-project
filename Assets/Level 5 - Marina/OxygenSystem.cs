using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; 

public class OxygenSystem : MonoBehaviour
{
    public Slider oxygenSlider;
    public float maxOxygen = 100f;
    public float currentOxygen;
    public float decreaseSpeed = 5f;

    void Start()
    {
        currentOxygen = maxOxygen;
        oxygenSlider.maxValue = maxOxygen;
        oxygenSlider.value = maxOxygen;
    }

    void Update()
    {
        currentOxygen -= decreaseSpeed * Time.deltaTime;
        oxygenSlider.value = currentOxygen;

        if (currentOxygen <= 0)
        {
           
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public void AddOxygen(float amount)
    {
        currentOxygen += amount;
        if (currentOxygen > maxOxygen)
        {
            currentOxygen = maxOxygen;
        }
    }
}