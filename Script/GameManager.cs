using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Map Pieces Settings")]
    public int totalPieces = 3;
    public TextMeshProUGUI counterText;

    [Header("Key")]
    public GameObject key;

    [HideInInspector] public int currentPuzzleStep = 1;
    [HideInInspector] public bool isPuzzleSolved = false;

    private int pieces = 0;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        ResetPuzzleState();

        if (key != null)
            key.SetActive(false);   // hide the key at the start
        else
            Debug.LogWarning("Assign the Key object to the Key field in GameManager.");

        UpdateUI();
    }

    public void ResetPuzzleState()
    {
        currentPuzzleStep = 1;
        isPuzzleSolved = false;
    }

    public void AddPiece()
    {
        if (pieces >= totalPieces) return;

        pieces++;
        UpdateUI();

        if (pieces >= totalPieces && key != null)
            key.SetActive(true);    // show the key when all pieces are collected
    }

    void UpdateUI()
    {
        if (counterText != null)
            counterText.text = "Map: " + pieces + "/" + totalPieces;
    }
}