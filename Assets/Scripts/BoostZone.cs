using UnityEngine;

// Zone de boost : donne un coup d'accélération à la voiture qui la traverse.
public class BoostZone : MonoBehaviour
{
    public float boostPower = 15f;      // vitesse ajoutée, en m/s

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<CarController>().Boost(boostPower);
        }
    }
}
