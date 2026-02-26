using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] GameObject pauseUI;

    bool isPaused = false;

    void Update()
    {
        if (FearDeathHandler.isGameEnded)
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                Resume();
            else
                Pause();
        }
    }

    public void Pause()
    {
        isPaused = true;
        pauseUI.SetActive(true);

        Time.timeScale = 0f;

        SetPlayerControl(false);

        CursorManager.UnlockCursor();
    }

    public void Resume()
    {
        isPaused = false;
        pauseUI.SetActive(false);

        Time.timeScale = 1f;

        SetPlayerControl(true);

        CursorManager.LockCursor();
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    void SetPlayerControl(bool value)
    {
        PlayerMovement player = FindObjectOfType<PlayerMovement>();
        if (player != null)
            player.canMove = value;

        MouseLook look = FindObjectOfType<MouseLook>();
        if (look != null)
            look.canLook = value;
    }
}