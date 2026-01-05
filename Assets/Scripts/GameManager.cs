using UnityEngine;
using TMPro; // Needed for Text UI

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Game State")]
    public int score = 0;
    public int currentRound = 1;

    [Header("Setup")]
    public GameObject[] round1Items; // Drag 1st set here
    public GameObject[] round2Items; // Drag 2nd set here
    public TextMeshProUGUI scoreText; // Drag UI Text here

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        SetupRound();
    }

    void SetupRound()
    {
        score = 0;
        UpdateUI();

        if (currentRound == 1)
        {
            // Activate Group 1
            ToggleItems(round1Items, true);
            // HIDE Group 2
            ToggleItems(round2Items, false);
        }
        else
        {
            // Round 2: Activate EVERYTHING
            ToggleItems(round1Items, true); // Bring back old items
            ToggleItems(round2Items, true); // Show new items
        }
    }

    void ToggleItems(GameObject[] items, bool state)
    {
        foreach (var item in items) if(item != null) item.SetActive(state);
    }

    public void AddScore()
    {
        score++;
        UpdateUI();
        
        int goal = (currentRound == 1) ? 5 : 10;
        
        if (score >= goal)
        {
            if (currentRound == 1)
            {
                Debug.Log("Round 1 Clear! Starting Round 2...");
                currentRound = 2;
                SetupRound(); // Restart round logic immediately
            }
            else
            {
                Debug.Log("YOU WIN THE GAME!");
                scoreText.text = "YOU WON!";
            }
        }
    }

    void UpdateUI()
    {
        int goal = (currentRound == 1) ? 5 : 10;
        if (scoreText != null) scoreText.text = $"Shards: {score} / {goal}";
    }
}