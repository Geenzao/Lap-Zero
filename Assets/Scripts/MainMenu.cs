using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Écran titre : affiche le record et lance le circuit.
public class MainMenu : MonoBehaviour
{
    public TMP_Text bestTimeText;

    void Start()
    {
        GhostData data = SaveSystem.Load();

        if (data == null)
        {
            bestTimeText.text = "Pas encore de record";
        }
        else
        {
            bestTimeText.text = "Record : " + HUDManager.FormatTime(data.bestTime);
        }
    }

    public void Play()
    {
        SceneManager.LoadScene("Circuit");
    }

    // Ne fait rien dans l'éditeur, seulement dans le jeu compilé
    public void Quit()
    {
        Application.Quit();
    }
}
