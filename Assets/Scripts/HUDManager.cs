using TMPro;
using UnityEngine;

// Affiche les infos de la course à l'écran.
public class HUDManager : MonoBehaviour
{
    public RaceManager raceManager;
    public CarController car;

    [Header("Pendant la course")]
    public TMP_Text timeText;
    public TMP_Text bestTimeText;
    public TMP_Text speedText;
    public TMP_Text checkpointText;
    public TMP_Text countdownText;

    [Header("Écran de fin")]
    public GameObject finishPanel;
    public TMP_Text finalTimeText;
    public GameObject newRecordText;

    void Update()
    {
        timeText.text = FormatTime(raceManager.raceTime);
        speedText.text = Mathf.RoundToInt(car.GetSpeedKmh()) + " km/h";
        checkpointText.text = "Checkpoint " + raceManager.nextCheckpoint + "/" + raceManager.checkpoints.Length;

        if (raceManager.bestTime > 0f)
        {
            bestTimeText.text = "Record " + FormatTime(raceManager.bestTime);
        }
        else
        {
            bestTimeText.text = "Record --:--.--";
        }

        UpdateCountdown();
        UpdateFinishPanel();
    }

    void UpdateCountdown()
    {
        if (raceManager.state == RaceManager.RaceState.Countdown)
        {
            countdownText.text = raceManager.countdown.ToString();
        }
        else if (raceManager.state == RaceManager.RaceState.Racing && raceManager.raceTime < 1f)
        {
            countdownText.text = "GO !";
        }
        else
        {
            countdownText.text = "";
        }
    }

    void UpdateFinishPanel()
    {
        bool isFinished = raceManager.state == RaceManager.RaceState.Finished;

        finishPanel.SetActive(isFinished);
        newRecordText.SetActive(raceManager.newRecord);
        finalTimeText.text = "Temps : " + FormatTime(raceManager.raceTime);
    }

    // Transforme des secondes en texte. Exemple : 75,5 devient 01:15.50
    public static string FormatTime(float time)
    {
        int hundredths = Mathf.FloorToInt(time * 100f);
        int minutes = hundredths / 6000;
        int seconds = hundredths / 100 % 60;

        return minutes.ToString("00") + ":" + seconds.ToString("00") + "." + (hundredths % 100).ToString("00");
    }
}
