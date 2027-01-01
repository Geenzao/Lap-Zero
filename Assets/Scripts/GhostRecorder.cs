using System.Collections.Generic;
using UnityEngine;

// À mettre sur la voiture : enregistre son trajet pendant la course.
public class GhostRecorder : MonoBehaviour
{
    private List<GhostFrame> frames = new List<GhostFrame>();
    private bool isRecording;

    // FixedUpdate est appelé à intervalle régulier (toutes les 0,02 s),
    // donc le numéro de l'image suffit pour retrouver le temps
    void FixedUpdate()
    {
        if (isRecording)
        {
            AddFrame();
        }
    }

    public void StartRecording()
    {
        // Une nouvelle liste : l'ancienne est peut-être utilisée par le fantôme
        frames = new List<GhostFrame>();
        isRecording = true;
        AddFrame();
    }

    public List<GhostFrame> StopRecording()
    {
        isRecording = false;
        return frames;
    }

    void AddFrame()
    {
        GhostFrame frame = new GhostFrame();
        frame.position = transform.position;
        frame.rotation = transform.rotation;
        frames.Add(frame);
    }
}
