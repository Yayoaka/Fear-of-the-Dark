using UnityEngine;

public class FearManager : MonoBehaviour
{
    public static FearManager Instance;

    [Header("Fear Settings")]
    [SerializeField] float maxFear = 60f;
    [SerializeField] float fearIncreaseRate = 5f;
    [SerializeField] float fearDecreaseRate = 10f;

    float currentFear;
    bool isInLight;
    
    void Awake()
    {
        Instance = this;
        currentFear = 0f;
    }

    void Update()
    {
        UpdateFear();
    }

    void UpdateFear()
    {
        Debug.Log(currentFear);
        if (isInLight)
            currentFear -= fearDecreaseRate * Time.deltaTime;
        else
            currentFear += fearIncreaseRate * Time.deltaTime;

        currentFear = Mathf.Clamp(currentFear, 0f, maxFear);
    }

    public void SetLightState(bool value)
    {
        isInLight = value;
    }

    public float GetFearNormalized()
    {
        return currentFear / maxFear;
    }

    public bool IsCritical()
    {
        return currentFear >= maxFear;
    }

}

