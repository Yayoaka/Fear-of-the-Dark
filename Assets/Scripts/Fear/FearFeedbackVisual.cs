using UnityEngine;

public class FearFeedbackVisual : MonoBehaviour
{
    [SerializeField] UnityEngine.Rendering.Volume postProcess;
    float fear;
    
    void Update()
    {
        fear = FearManager.Instance.GetFearNormalized();
        postProcess.weight = Mathf.Lerp(0f, 1f, fear);
    }

}

