using UnityEngine;
using TMPro;

public class CrystalManager : MonoBehaviour
{
    public static int crystalCount = 0;

    public TextMeshProUGUI crystalText;
    public GameObject door;

    private bool doorOpened = false;

    void Start()
    {
        door.SetActive(false);
    }

    void Update()
    {
        crystalText.text = "Crystals: " + crystalCount + "/4";

        if (crystalCount >= 4 && !doorOpened)
        {
            doorOpened = true;
            door.SetActive(true);
        }
    }
}