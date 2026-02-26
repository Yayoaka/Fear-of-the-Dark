using UnityEngine;

public class DataDownload : MonoBehaviour
{
    [Header("Interaction")]
    public float maxDistance = 3f;
    public KeyCode downloadKey = KeyCode.E;

    [Header("Download")]
    public float downloadTime = 3f;

    [Header("UI")]
    public GameObject downloadUI;
    
    [Header("Door")]
    public GameObject door;
    
    [Header("Audio")]
    public AudioSource doorAudio;

    private float timer = 0f;
    private bool isDownloading = false;

    void Start()
    {
        downloadUI.SetActive(false);
    }

    void Update()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        bool lookingAtScreen = Physics.Raycast(ray, out hit, maxDistance)
                               && hit.collider.CompareTag("Screen");

        if (lookingAtScreen)
        {
            downloadUI.SetActive(true);

            if (Input.GetKey(downloadKey))
            {
                timer += Time.deltaTime;
                isDownloading = true;

                if (timer >= downloadTime)
                {
                    DownloadComplete();
                }
            }
            else
            {
                ResetDownload();
            }
        }
        else
        {
            downloadUI.SetActive(false);
            ResetDownload();
        }
    }

    void DownloadComplete()
    {
        Debug.Log("Téléchargement terminé !");
    
        downloadUI.SetActive(false);

        if (doorAudio != null)
            doorAudio.Play();

        if (door != null)
            door.SetActive(false);

        enabled = false;
    }


    void ResetDownload()
    {
        if (isDownloading)
        {
            timer = 0f;
            isDownloading = false;
        }
    }
}