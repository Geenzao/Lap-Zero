using System.Collections.Generic;
using UnityEngine;

// Position et rotation de la voiture à un instant donné.
[System.Serializable]
public class GhostFrame
{
    public Vector3 position;
    public Quaternion rotation;
}

// Tout ce qu'on sauvegarde dans le fichier JSON.
[System.Serializable]
public class GhostData
{
    public float bestTime;
    public List<GhostFrame> frames = new List<GhostFrame>();
}
