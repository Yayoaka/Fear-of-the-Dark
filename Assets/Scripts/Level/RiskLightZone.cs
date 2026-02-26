using UnityEngine;
using System.Collections;

public class RiskLightZone : MonoBehaviour
{
    [Header("Light Settings")]
    [SerializeField] Light riskLight;
    [SerializeField] float lightOnDuration = 5f;
    [SerializeField] float lightOffDuration = 15f;

    bool firstEntry = true;
    Coroutine lightCoroutine;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && firstEntry)
        {
            firstEntry = false;

            lightCoroutine = StartCoroutine(LightCycle());
        }
    }

    IEnumerator LightCycle()
    {
        while (true)
        {
            riskLight.enabled = false;
            FearManager.Instance.SetLightState(false);
            yield return new WaitForSeconds(lightOffDuration);
            
            riskLight.enabled = true;
            FearManager.Instance.SetLightState(true);
            yield return new WaitForSeconds(lightOnDuration);
        }
    }
}