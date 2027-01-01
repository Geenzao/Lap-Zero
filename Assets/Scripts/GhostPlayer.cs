using System.Collections.Generic;
using UnityEngine;

// À mettre sur la voiture fantôme : rejoue le trajet de la meilleure course.
public class GhostPlayer : MonoBehaviour
{
    private List<GhostFrame> frames;

    public void SetFrames(List<GhostFrame> newFrames)
    {
        frames = newFrames;
    }

    // Affiche le fantôme, seulement s'il y a un trajet à rejouer
    public void Show()
    {
        bool hasGhost = frames != null && frames.Count > 0;
        gameObject.SetActive(hasGhost);

        if (hasGhost)
        {
            MoveTo(0f);
        }
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    // Place le fantôme là où était la voiture à ce moment de la course
    public void MoveTo(float time)
    {
        if (frames == null || frames.Count == 0) return;

        // Exemple : à 1,03 s, 1,03 / 0,02 = 51,5
        // donc on est à mi-chemin entre les images 51 et 52
        float exactIndex = time / Time.fixedDeltaTime;
        int index = Mathf.FloorToInt(exactIndex);

        // Le trajet est fini : le fantôme reste à l'arrivée
        if (index >= frames.Count - 1)
        {
            GhostFrame last = frames[frames.Count - 1];
            transform.SetPositionAndRotation(last.position, last.rotation);
            return;
        }

        // Interpolation entre les deux images, pour un mouvement fluide
        float t = exactIndex - index;
        GhostFrame a = frames[index];
        GhostFrame b = frames[index + 1];

        transform.position = Vector3.Lerp(a.position, b.position, t);
        transform.rotation = Quaternion.Slerp(a.rotation, b.rotation, t);
    }
}
