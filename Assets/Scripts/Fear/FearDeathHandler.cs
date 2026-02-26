using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FearDeathHandler : MonoBehaviour
{
    [Header("UI")]
    public GameObject looseUI;

    bool hasTriggered = false;
    public static bool gameOverBlocked = false;
    public static bool isGameEnded = false;
    
    void Awake()
    {
        gameOverBlocked = false;
        isGameEnded = false;
    }
    
    void Update()
    {
        if (gameOverBlocked) return;
        
        if (!hasTriggered && FearManager.Instance.IsCritical())
        {
            hasTriggered = true;

            PlayerMovement playerMovement = FindObjectOfType<PlayerMovement>();
            if (playerMovement != null)
                playerMovement.canMove = false;
            MouseLook mouseLook = FindObjectOfType<MouseLook>();
            if (mouseLook != null)
                mouseLook.canLook = false;

            FindObjectOfType<FearFeedbackAudio>().CalmDown();

            looseUI.SetActive(true);
            isGameEnded = true;
            CursorManager.UnlockCursor();
            Time.timeScale = 1f;
            

            Debug.Log("Game Over");
        }
    }
}