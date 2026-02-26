using UnityEngine;

public class WinTrigger : MonoBehaviour
{
    [Header("UI")]
    public GameObject winUi;
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            WinGame();
            FindObjectOfType<FearFeedbackAudio>().CalmDown();

        }
    }

    void WinGame()
    {
        FearDeathHandler.gameOverBlocked = true;
        
        winUi.SetActive(true);
        FearDeathHandler.isGameEnded = true;
        CursorManager.UnlockCursor();
        Time.timeScale = 1f;

        Debug.Log("🎉 Victoire !");
        //Time.timeScale = 0f;
    }
}