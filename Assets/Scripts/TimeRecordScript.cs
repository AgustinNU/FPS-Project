using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class TimeRecordScript : MonoBehaviour
{
    public static int collectiblesInCurrentRun = 0;

    [Header("Top 3")]
    public TextMeshProUGUI firstPlaceText;
    public TextMeshProUGUI secondPlaceText;
    public TextMeshProUGUI thirdPlaceText;

    void OnEnable()
    {
        UpdateLeaderboardUI();
    }

    public static void SaveNewTime(float newTime)
    {
        float first = PlayerPrefs.GetFloat("BestTime1", 0f);
        float second = PlayerPrefs.GetFloat("BestTime2", 0f);
        float third = PlayerPrefs.GetFloat("BestTime3", 0f);
        int col1 = PlayerPrefs.GetInt("BestCol1", 0);
        int col2 = PlayerPrefs.GetInt("BestCol2", 0);
        int col3 = PlayerPrefs.GetInt("BestCol3", 0);

        int currentCol = collectiblesInCurrentRun;

        if (first <= 0f || newTime < first)
        {
            third = second; col3 = col2;
            second = first; col2 = col1;
            first = newTime; col1 = currentCol;
        }
        else if (second == 0f || newTime < second)
        {
            third = second; col3 = col2;
            second = newTime; col2 = currentCol;
        }
        else if (third == 0f || newTime < third)
        {
            third = newTime; col3 = currentCol;
        }

        PlayerPrefs.SetFloat("BestTime1", first);
        PlayerPrefs.SetFloat("BestTime2", second);
        PlayerPrefs.SetFloat("BestTime3", third);
        PlayerPrefs.SetInt("BestCol1", col1);
        PlayerPrefs.SetInt("BestCol2", col2);
        PlayerPrefs.SetInt("BestCol3", col3);

        PlayerPrefs.Save();
    }

    public void UpdateLeaderboardUI()
    {
        float first = PlayerPrefs.GetFloat("BestTime1", 0f);
        float second = PlayerPrefs.GetFloat("BestTime2", 0f);
        float third = PlayerPrefs.GetFloat("BestTime3", 0f);
        int col1 = PlayerPrefs.GetInt("BestCol1", 0);
        int col2 = PlayerPrefs.GetInt("BestCol2", 0);
        int col3 = PlayerPrefs.GetInt("BestCol3", 0);

        if (firstPlaceText != null) firstPlaceText.text = "1st Place - " + FormatRecord(first, col1);
        if (secondPlaceText != null) secondPlaceText.text = "2nd Place - " + FormatRecord(second, col2);
        if (thirdPlaceText != null) thirdPlaceText.text = "3rd Place - " + FormatRecord(third, col3);
    }

    public static string FormatRecord(float timeInSeconds, int collectedCount)
    {
        if (timeInSeconds <= 0f) return "--:--";

        int minutes = Mathf.FloorToInt(timeInSeconds / 60f);
        int seconds = Mathf.FloorToInt(timeInSeconds % 60f);
        int centiseconds = Mathf.FloorToInt((timeInSeconds * 100f) % 100f);

        string timeStr = string.Format("{0:00}:{1:00}.{2:00}", minutes, seconds, centiseconds);
        string colStr = " [" + collectedCount + "/3]";

        return timeStr + colStr;
    }

    public void ResetRecords()
    {
        PlayerPrefs.DeleteKey("BestTime1");
        PlayerPrefs.DeleteKey("BestTime2");
        PlayerPrefs.DeleteKey("BestTime3");
        PlayerPrefs.DeleteKey("BestCol1");
        PlayerPrefs.DeleteKey("BestCol2");
        PlayerPrefs.DeleteKey("BestCol3");
        PlayerPrefs.Save();
        UpdateLeaderboardUI();
    }
}
