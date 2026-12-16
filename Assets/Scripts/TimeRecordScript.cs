using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class TimeRecordScript : MonoBehaviour
{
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

        if (first <= 0f || newTime < first)
        {
            third = second;
            second = first;
            first = newTime;
        }
        else if (second == 0f || newTime < second)
        {
            third = second;
            second = newTime;
        }
        else if (third == 0f || newTime < third)
        {
            third = newTime;
        }

        PlayerPrefs.SetFloat("BestTime1", first);
        PlayerPrefs.SetFloat("BestTime2", second);
        PlayerPrefs.SetFloat("BestTime3", third);
        PlayerPrefs.Save();
    }

    public void UpdateLeaderboardUI()
    {
        float first = PlayerPrefs.GetFloat("BestTime1", 0f);
        float second = PlayerPrefs.GetFloat("BestTime2", 0f);
        float third = PlayerPrefs.GetFloat("BestTime3", 0f);

        if (firstPlaceText != null) firstPlaceText.text = "1st Place - " + FormatTime(first);
        if (secondPlaceText != null) secondPlaceText.text = "2nd Place - " + FormatTime(second);
        if (thirdPlaceText != null) thirdPlaceText.text = "3rd Place - " + FormatTime(third);
    }

    public static string FormatTime(float timeInSeconds)
    {
        if (timeInSeconds <= 0f) return "--:--";

        int minutes = Mathf.FloorToInt(timeInSeconds / 60f);
        int seconds = Mathf.FloorToInt(timeInSeconds % 60f);
        int centiseconds = Mathf.FloorToInt((timeInSeconds * 100f) % 100f);

        return string.Format("{0:00}:{1:00}.{2:00}", minutes, seconds, centiseconds);
    }

    public void ResetRecords()
    {
        PlayerPrefs.DeleteKey("BestTime1");
        PlayerPrefs.DeleteKey("BestTime2");
        PlayerPrefs.DeleteKey("BestTime3");
        PlayerPrefs.Save();
        UpdateLeaderboardUI();
    }
}
