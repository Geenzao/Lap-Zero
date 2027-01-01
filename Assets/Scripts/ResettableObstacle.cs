using UnityEngine;

// Obstacle que la voiture peut renverser.
// Il retourne à sa place quand le joueur recommence la course.
public class ResettableObstacle : MonoBehaviour
{
    private Rigidbody rb;
    private Vector3 startPosition;
    private Quaternion startRotation;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    public void ResetObstacle()
    {
        transform.SetPositionAndRotation(startPosition, startRotation);
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }
}
