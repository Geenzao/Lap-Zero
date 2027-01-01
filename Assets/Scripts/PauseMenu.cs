using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Menu pause : Échap au clavier, Start à la manette.
public class PauseMenu : MonoBehaviour
{
    public RaceManager raceManager;
    public GameObject pausePanel;
    public GameObject resumeButton;     // sélectionné à l'ouverture, pour la manette

    private bool isPaused;

    void Start()
    {
        Resume();
    }

    void Update()
    {
        if (!PausePressed()) return;

        if (isPaused)
        {
            Resume();
        }
        else if (raceManager.state != RaceManager.RaceState.Finished)
        {
            Pause();
        }
    }

    void Pause()
    {
        isPaused = true;
        pausePanel.SetActive(true);
        Time.timeScale = 0f;    // le temps du jeu s'arrête : physique, chrono et décompte
        EventSystem.current.SetSelectedGameObject(resumeButton);
    }

    // Les trois fonctions suivantes sont appelées par les boutons
    public void Resume()
    {
        isPaused = false;
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void RestartRace()
    {
        Resume();
        raceManager.Restart();
    }

    public void GoToMenu()
    {
        Time.timeScale = 1f;    // sinon le jeu resterait figé dans la scène suivante
        SceneManager.LoadScene("Menu");
    }

    bool PausePressed()
    {
        Keyboard keyboard = Keyboard.current;
        Gamepad gamepad = Gamepad.current;

        if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame) return true;
        if (gamepad != null && gamepad.startButton.wasPressedThisFrame) return true;
        return false;
    }
}
