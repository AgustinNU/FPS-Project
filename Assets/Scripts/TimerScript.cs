using TMPro;
using UnityEngine;

public class TimerScript : MonoBehaviour
{
    public GameControllerScript gameController;

    [Header("Timer Configuration")]
    [SerializeField] private float timeRemaining = 180f;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private string enemyTag = "Enemy";

    private bool isGameOver = false;

    void Update()
    {
        if (isGameOver) return;
        int enemiesAlive = GameObject.FindGameObjectsWithTag(enemyTag).Length;
        
        if (enemiesAlive == 0)
        {
            return;
        }

        if (timeRemaining > 0f)
        {
            timeRemaining -= Time.deltaTime;
            UpdateTimerDisplay(timeRemaining);
        }
        else
        {
            timeRemaining = 0f;
            UpdateTimerDisplay(timeRemaining);
            gameController.GameOver();
        }
    }

    private void UpdateTimerDisplay(float timeToDisplay)
    {
        if (timerText == null) return;

        int minutes = Mathf.FloorToInt(timeToDisplay / 60f);
        int seconds = Mathf.FloorToInt(timeToDisplay % 60f);

        timerText.text = string.Format("{00:00}:{01:00}", minutes, seconds);
    }

    public void ModifyTime(float secondsToAdd)
    {
        timeRemaining += secondsToAdd;

        if (timeRemaining < 0f)
        {
            timeRemaining = 0f;
        }
    }
}
