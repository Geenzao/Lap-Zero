using UnityEngine;

// À mettre sur chaque checkpoint (un collider avec "Is Trigger" coché).
public class Checkpoint : MonoBehaviour
{
    public RaceManager raceManager;
    public float respawnAngle;      // direction de la voiture au respawn (rotation Y)

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            raceManager.CheckpointReached(this);
        }
    }
}
