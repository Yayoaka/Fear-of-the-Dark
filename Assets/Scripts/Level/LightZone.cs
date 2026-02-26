using UnityEngine;

public class LightZone : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            FearManager.Instance.SetLightState(true);
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            FearManager.Instance.SetLightState(false);
    }
}

