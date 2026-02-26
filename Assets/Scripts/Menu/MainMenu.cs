using UnityEngine;
using UnityEngine.SceneManagement;


public class MainMenu : MonoBehaviour
{
    void Start()
    {
        CursorManager.UnlockCursor();
    }
    
    public void StartGame()
    {
        SceneManager.LoadScene("Greyblock_level01");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
