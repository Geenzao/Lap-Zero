using UnityEngine;

// La caméra suit la voiture par derrière et tourne avec un léger retard.
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float distance = 10f;
    public float height = 4f;
    public float lookHeight = 1.5f;     // on regarde un peu au-dessus du sol
    public float turnDelay = 0.15f;     // en secondes, retard de la caméra dans les virages

    private float currentAngle;
    private float angleVelocity;        // utilisée par SmoothDampAngle

    void Start()
    {
        ResetCamera();
    }

    // Replace la caméra tout de suite derrière la voiture
    public void ResetCamera()
    {
        currentAngle = target.eulerAngles.y;
        angleVelocity = 0f;
    }

    // LateUpdate : la voiture a déjà bougé quand on déplace la caméra
    void LateUpdate()
    {
        // On suit seulement la rotation gauche/droite de la voiture,
        // pour que la caméra ne bascule pas pendant les sauts
        currentAngle = Mathf.SmoothDampAngle(currentAngle, target.eulerAngles.y, ref angleVelocity, turnDelay);
        Quaternion rotation = Quaternion.Euler(0f, currentAngle, 0f);

        // La distance à la voiture reste toujours la même : pas de saccade à haute vitesse
        transform.position = target.position + rotation * new Vector3(0f, height, -distance);
        transform.LookAt(target.position + Vector3.up * lookHeight);
    }
}
