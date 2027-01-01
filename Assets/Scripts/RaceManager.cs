using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Gère le déroulement de la course : décompte, chrono, checkpoints et arrivée.
public class RaceManager : MonoBehaviour
{
    public enum RaceState { Countdown, Racing, Finished }

    [Header("Objets de la scène")]
    public CarController car;
    public CameraFollow cameraFollow;
    public Transform startPoint;
    public GhostRecorder ghostRecorder;
    public GhostPlayer ghostPlayer;
    public float fallHeight = -5f;  // en dessous, la voiture est tombée

    [Header("Checkpoints dans l'ordre, l'arrivée en dernier")]
    public Checkpoint[] checkpoints;

    [Header("Infos de la course (à ne pas modifier)")]
    public RaceState state;
    public int countdown;
    public int nextCheckpoint;      // numéro du prochain checkpoint à franchir
    public float raceTime;
    public float bestTime;          // 0 = pas encore de record

    private ResettableObstacle[] obstacles;

    void Start()
    {
        // On cherche tous les obstacles de la scène une seule fois
        obstacles = FindObjectsByType<ResettableObstacle>(FindObjectsSortMode.None);

        LoadRecord();
        ghostPlayer.Hide();

        PlaceCarAtStart();
        StartCoroutine(CountdownRoutine());
    }

    void Update()
    {
        if (state == RaceState.Racing)
        {
            raceTime += Time.deltaTime;
            ghostPlayer.MoveTo(raceTime);

            if (RespawnPressed() || car.transform.position.y < fallHeight)
            {
                Respawn();
            }
        }

        // On ne peut pas recommencer pendant le décompte
        if (state != RaceState.Countdown && RestartPressed())
        {
            Restart();
        }
    }

    // Le décompte 3-2-1 a lieu une seule fois, au lancement du circuit
    IEnumerator CountdownRoutine()
    {
        state = RaceState.Countdown;
        car.canDrive = false;

        for (countdown = 3; countdown > 0; countdown--)
        {
            Debug.Log(countdown);
            yield return new WaitForSeconds(1f);
        }

        StartRace();
    }

    void StartRace()
    {
        raceTime = 0f;
        nextCheckpoint = 0;
        state = RaceState.Racing;
        car.canDrive = true;

        ghostRecorder.StartRecording();
        ghostPlayer.Show();
        Debug.Log("GO !");
    }

    // Recommence tout de suite, sans décompte
    public void Restart()
    {
        PlaceCarAtStart();

        foreach (ResettableObstacle obstacle in obstacles)
        {
            obstacle.ResetObstacle();
        }

        StartRace();
    }

    void PlaceCarAtStart()
    {
        car.ResetCar(startPoint.position, startPoint.rotation);
        cameraFollow.ResetCamera();
    }

    // Retour au dernier checkpoint franchi : le chrono continue
    void Respawn()
    {
        if (nextCheckpoint == 0)
        {
            PlaceCarAtStart();
            return;
        }

        Checkpoint last = checkpoints[nextCheckpoint - 1];
        Vector3 position = last.transform.position;
        position.y = startPoint.position.y;     // au niveau de la route

        car.ResetCar(position, Quaternion.Euler(0f, last.respawnAngle, 0f));
        cameraFollow.ResetCamera();
    }

    bool RestartPressed()
    {
        Keyboard keyboard = Keyboard.current;
        Gamepad gamepad = Gamepad.current;

        if (keyboard != null && keyboard.rKey.wasPressedThisFrame) return true;
        if (gamepad != null && gamepad.buttonNorth.wasPressedThisFrame) return true;
        return false;
    }

    bool RespawnPressed()
    {
        Keyboard keyboard = Keyboard.current;
        Gamepad gamepad = Gamepad.current;

        if (keyboard != null && keyboard.backspaceKey.wasPressedThisFrame) return true;
        if (gamepad != null && gamepad.buttonEast.wasPressedThisFrame) return true;
        return false;
    }

    // Appelée par un checkpoint quand la voiture le traverse
    public void CheckpointReached(Checkpoint checkpoint)
    {
        if (state != RaceState.Racing) return;

        // Si ce n'est pas le checkpoint attendu, on l'ignore
        if (checkpoint != checkpoints[nextCheckpoint]) return;

        nextCheckpoint++;
        Debug.Log("Checkpoint " + nextCheckpoint + "/" + checkpoints.Length + " : " + raceTime.ToString("F2") + " s");

        // Le dernier checkpoint de la liste est l'arrivée
        if (nextCheckpoint == checkpoints.Length)
        {
            FinishRace();
        }
    }

    void FinishRace()
    {
        state = RaceState.Finished;
        car.canDrive = false;
        Debug.Log("Arrivée ! Temps : " + raceTime.ToString("F2") + " s");
        List<GhostFrame> frames = ghostRecorder.StopRecording();
        ghostPlayer.Hide();

        if (bestTime == 0f || raceTime < bestTime)
        {
            Debug.Log("Nouveau record !");
            SaveRecord(frames);
        }
    }

    void SaveRecord(List<GhostFrame> frames)
    {
        bestTime = raceTime;
        ghostPlayer.SetFrames(frames);

        GhostData data = new GhostData();
        data.bestTime = bestTime;
        data.frames = frames;
        SaveSystem.Save(data);
    }

    void LoadRecord()
    {
        GhostData data = SaveSystem.Load();
        if (data == null) return;

        bestTime = data.bestTime;
        ghostPlayer.SetFrames(data.frames);
    }

    // Clic droit sur le composant dans l'Inspector pour lancer cette fonction.
    // À utiliser si on modifie le circuit : l'ancien record n'a plus de sens.
    [ContextMenu("Effacer le record")]
    void DeleteRecord()
    {
        SaveSystem.Delete();
        bestTime = 0f;
        ghostPlayer.SetFrames(null);
        ghostPlayer.Hide();
    }
}
