using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Game State")]
    public bool isGamePaused = false;
    public bool isInDream = false;
    public bool isDayActive = true;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        Debug.Log("GameManager started.");
    }

    public void PauseGame()
    {
        isGamePaused = true;
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        isGamePaused = false;
        Time.timeScale = 1f;
    }

    public void EnterDream()
    {
        isInDream = true;
        isDayActive = false;
        Debug.Log("Entered dream sequence.");
    }

    public void ExitDream()
    {
        isInDream = false;
        isDayActive = true;
        Debug.Log("Exited dream sequence.");
    }
}