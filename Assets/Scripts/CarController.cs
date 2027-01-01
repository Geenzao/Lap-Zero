using UnityEngine;
using UnityEngine.InputSystem;

// Contrôle de la voiture avec un Rigidbody.
public class CarController : MonoBehaviour
{
    [Header("Vitesse")]
    public float acceleration = 15f;
    public float brakeForce = 30f;
    public float maxSpeed = 35f;        // en m/s (35 m/s = 126 km/h)
    public float maxReverseSpeed = 10f;

    [Header("Direction")]
    public float turnSpeed = 90f;       // en degrés par seconde
    public float driftTurnSpeed = 130f;
    public float steerSmooth = 6f;      // plus c'est grand, plus le volant réagit vite

    [Header("Adhérence")]
    public float normalGrip = 8f;       // plus c'est grand, moins la voiture glisse
    public float driftGrip = 1.5f;
    public float gripChangeSpeed = 12f; // vitesse de passage d'une adhérence à l'autre
    public float extraGravity = 10f;    // pour retomber plus vite après un saut

    [Header("Suspension")]
    public float springForce = 150f;    // force des ressorts
    public float springDamping = 20f;   // empêche la voiture de rebondir
    public float springLength = 0.13f;  // longueur du ressort sous la roue

    [Header("Roues")]
    public Transform wheelFrontLeft;
    public Transform wheelFrontRight;
    public Transform wheelRearLeft;
    public Transform wheelRearRight;
    public float wheelRadius = 0.37f;
    public float maxWheelAngle = 25f;

    [HideInInspector] public bool canDrive = true;  // modifié par le RaceManager

    private Rigidbody rb;
    private float gasInput;     // -1 = freiner / reculer, 1 = accélérer
    private float steerInput;   // -1 = gauche, 1 = droite
    private float currentSteer; // direction adoucie
    private float currentGrip;
    private bool isDrifting;
    private bool isGrounded;
    private float forwardSpeed;
    private float wheelSpin;

    // Awake s'exécute avant tous les Start : le RaceManager peut donc
    // utiliser la voiture dès son propre Start
    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        // Un centre de gravité bas évite que la voiture se retourne
        rb.centerOfMass = new Vector3(0f, 0.3f, 0f);
        currentGrip = normalGrip;
    }

    // On lit les touches dans Update...
    void Update()
    {
        ReadInputs();
        AnimateWheels();
    }

    // ...et on applique la physique dans FixedUpdate
    void FixedUpdate()
    {
        // Vitesse de la voiture vers l'avant (négative en marche arrière)
        forwardSpeed = Vector3.Dot(rb.linearVelocity, transform.forward);

        ApplySuspension();
        rb.AddForce(Vector3.down * extraGravity, ForceMode.Acceleration);

        // En l'air, le joueur ne contrôle plus la voiture
        if (isGrounded)
        {
            Move();
            Turn();
            ApplyGrip();
        }
    }

    void ReadInputs()
    {
        gasInput = 0f;
        steerInput = 0f;
        isDrifting = false;

        // Avant le départ et après l'arrivée, la voiture freine toute seule
        if (!canDrive)
        {
            if (forwardSpeed > 0.5f) gasInput = -1f;
            return;
        }

        // Les noms des touches suivent un clavier QWERTY :
        // wKey = Z et aKey = Q sur un clavier AZERTY
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) gasInput += 1f;
            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) gasInput -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) steerInput += 1f;
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) steerInput -= 1f;
            if (keyboard.spaceKey.isPressed) isDrifting = true;
        }

        Gamepad gamepad = Gamepad.current;
        if (gamepad != null)
        {
            gasInput += gamepad.rightTrigger.ReadValue() - gamepad.leftTrigger.ReadValue();
            steerInput += gamepad.leftStick.x.ReadValue();
            if (gamepad.buttonSouth.isPressed) isDrifting = true;
        }

        gasInput = Mathf.Clamp(gasInput, -1f, 1f);
        steerInput = Mathf.Clamp(steerInput, -1f, 1f);
    }

    // Il n'y a pas de collider sous les roues : la voiture est portée par 4 ressorts.
    // Comme rien ne frotte sur la route, elle n'accroche pas entre deux blocs.
    void ApplySuspension()
    {
        isGrounded = false;     // redevient vrai si au moins une roue touche le sol

        ApplySpring(wheelFrontLeft);
        ApplySpring(wheelFrontRight);
        ApplySpring(wheelRearLeft);
        ApplySpring(wheelRearRight);
    }

    void ApplySpring(Transform wheel)
    {
        // Rayon vers le bas, qui part au-dessus de la roue et ignore les triggers
        float startHeight = 0.6f;
        Vector3 start = wheel.position + transform.up * startHeight;
        float rayLength = startHeight + wheelRadius + springLength;
        RaycastHit hit;

        if (Physics.Raycast(start, -transform.up, out hit, rayLength,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            isGrounded = true;

            // Plus le sol est proche, plus le ressort est écrasé et pousse fort
            float compression = rayLength - hit.distance;
            float upSpeed = Vector3.Dot(rb.GetPointVelocity(start), transform.up);
            float force = compression * springForce - upSpeed * springDamping;

            // Un ressort pousse, mais ne tire jamais la voiture vers le sol.
            // Chaque roue porte un quart de la masse.
            if (force > 0f)
            {
                // Poussée perpendiculaire au sol : à plat, la voiture ne glisse pas toute seule
                rb.AddForceAtPosition(hit.normal * force * rb.mass / 4f, start);
            }
        }
    }

    void Move()
    {
        float force = 0f;

        if (gasInput > 0f && forwardSpeed < maxSpeed)
        {
            force = gasInput * acceleration;
        }
        else if (gasInput < 0f && forwardSpeed > 0.5f)
        {
            force = gasInput * brakeForce;      // on avance encore : on freine
        }
        else if (gasInput < 0f && forwardSpeed > -maxReverseSpeed)
        {
            force = gasInput * acceleration;    // on est arrêté : on recule
        }

        rb.AddForce(transform.forward * force, ForceMode.Acceleration);
    }

    void Turn()
    {
        // Le volant tourne progressivement au lieu de passer d'un coup de 0 à 1
        currentSteer = Mathf.MoveTowards(currentSteer, steerInput, steerSmooth * Time.fixedDeltaTime);

        // La voiture ne tourne pas à l'arrêt, et tourne à fond à partir de 10 m/s.
        // En marche arrière, la valeur est négative donc la direction s'inverse.
        float speedFactor = Mathf.Clamp(forwardSpeed / 10f, -1f, 1f);

        float currentTurnSpeed = isDrifting ? driftTurnSpeed : turnSpeed;
        float yawSpeed = currentSteer * currentTurnSpeed * speedFactor * Mathf.Deg2Rad;

        // On change seulement la rotation gauche/droite (axe Y de la voiture).
        // C'est le moteur physique qui tourne la voiture, donc le mouvement reste fluide.
        Vector3 localRotation = transform.InverseTransformDirection(rb.angularVelocity);
        localRotation.y = yawSpeed;
        rb.angularVelocity = transform.TransformDirection(localRotation);
    }

    void ApplyGrip()
    {
        // Vitesse à laquelle la voiture glisse sur le côté
        float sideSpeed = Vector3.Dot(rb.linearVelocity, transform.right);

        // On pousse dans le sens inverse pour réduire la glisse.
        // En dérapage la force est plus faible, donc la voiture glisse plus.
        // L'adhérence change progressivement pour éviter un à-coup.
        float wantedGrip = isDrifting ? driftGrip : normalGrip;
        currentGrip = Mathf.MoveTowards(currentGrip, wantedGrip, gripChangeSpeed * Time.fixedDeltaTime);
        rb.AddForce(-transform.right * sideSpeed * currentGrip, ForceMode.Acceleration);
    }

    void AnimateWheels()
    {
        // Distance parcourue / rayon = angle en radians, converti en degrés
        wheelSpin += forwardSpeed * Time.deltaTime / wheelRadius * Mathf.Rad2Deg;
        wheelSpin %= 360f;
        float wheelAngle = steerInput * maxWheelAngle;

        wheelFrontLeft.localRotation = Quaternion.Euler(wheelSpin, wheelAngle, 0f);
        wheelFrontRight.localRotation = Quaternion.Euler(wheelSpin, wheelAngle, 0f);
        wheelRearLeft.localRotation = Quaternion.Euler(wheelSpin, 0f, 0f);
        wheelRearRight.localRotation = Quaternion.Euler(wheelSpin, 0f, 0f);
    }

    // Appelée par une zone de boost. VelocityChange ajoute directement de la vitesse.
    // La voiture peut dépasser maxSpeed un moment, puis elle ralentit toute seule.
    public void Boost(float power)
    {
        rb.AddForce(transform.forward * power, ForceMode.VelocityChange);
    }

    // Replace la voiture à l'arrêt à un endroit donné
    public void ResetCar(Vector3 position, Quaternion rotation)
    {
        transform.SetPositionAndRotation(position, rotation);
        rb.position = position;
        rb.rotation = rotation;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        forwardSpeed = 0f;
        currentSteer = 0f;
        currentGrip = normalGrip;
    }

    // Servira à afficher la vitesse dans le HUD
    public float GetSpeedKmh()
    {
        return Mathf.Abs(forwardSpeed) * 3.6f;
    }
}
