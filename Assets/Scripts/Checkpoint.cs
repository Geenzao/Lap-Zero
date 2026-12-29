using UnityEngine;

// À mettre sur chaque checkpoint (un collider avec "Is Trigger" coché).
public class Checkpoint : MonoBehaviour
{
    public RaceManager raceManager;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            raceManager.CheckpointReached(this);
        }
    }
}
