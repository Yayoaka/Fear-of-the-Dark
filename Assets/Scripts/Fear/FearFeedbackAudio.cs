using UnityEngine;

public class FearFeedbackAudio : MonoBehaviour
{
    [Header("Audio Sources")]
    [SerializeField] AudioSource ambientFear;
    [SerializeField] AudioSource intenseFear;

    [Header("Audio Clips")]
    [SerializeField] AudioClip ambientFearClip;
    [SerializeField] AudioClip intenseFearClip;

    [Header("Volumes")]
    [SerializeField] float ambientMinVolume = 0.25f;
    [SerializeField] float ambientMaxVolume = 1f;
    [SerializeField] float intenseMaxVolume = 1f;

    [Header("Fear Thresholds")]
    [Range(0f, 1f)]
    [SerializeField] float intenseStartThreshold = 0.5f;
    
    [Range(0f, 1f)]
    [SerializeField] float ambientMaxThreshold = 0.7f;

    [Header("Fade / Smoothing")]
    [SerializeField] float fadeOutSpeed = 0.5f;

    bool forceCalm = false;

    float audioFear = 0f;

    void Start()
    {
        ambientFear.clip = ambientFearClip;
        ambientFear.loop = true;
        ambientFear.volume = ambientMinVolume;
        ambientFear.Play();

        intenseFear.clip = intenseFearClip;
        intenseFear.loop = true;
        intenseFear.volume = 0f;
        intenseFear.Play();
    }

    void Update()
    {
        float targetFear = forceCalm
            ? 0f
            : FearManager.Instance.GetFearNormalized();

        audioFear = Mathf.MoveTowards(
            audioFear,
            targetFear,
            fadeOutSpeed * Time.deltaTime
        );

        UpdateAudio(audioFear);
    }

    void UpdateAudio(float fear)
    {
        // AMBIENT (toujours actif)
        ambientFear.volume = Mathf.Lerp(
            ambientMinVolume,
            ambientMaxVolume,
            Mathf.InverseLerp(0f, ambientMaxThreshold, fear));

        // INTENSE (à partir du seuil)
        if (fear >= intenseStartThreshold)
        {
            float intenseFearNormalized = Mathf.SmoothStep(
                0f,
                1f,
                Mathf.InverseLerp(intenseStartThreshold, 1f, fear));

            intenseFear.volume = Mathf.Lerp(0f, intenseMaxVolume, intenseFearNormalized);
            intenseFear.pitch = Mathf.Lerp(1f, 1.3f, intenseFearNormalized);
        }
        else
        {
            intenseFear.volume = 0f;
            intenseFear.pitch = 1f;
        }
    }

    public void CalmDown()
    {
        forceCalm = true;
    }

    public void ResumeFear()
    {
        forceCalm = false;
    }
}
