using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UiManagerScript : MonoBehaviour
{
    [SerializeField] private GameObject youLoseUI;
    [SerializeField] private GameObject youWinUI;
    [SerializeField] private GameObject pauseMenuUI;

    //[SerializeField] private Button retryButton;
    //[SerializeField] private Button menuButton;
    //[SerializeField] private Button quitButton;

    [SerializeField] private InputActionReference pauseMenu;

    private bool pauseIsActive = false;
    private bool endGameui = false;


    void Start()
    {
        youLoseUI.SetActive(false);
        youWinUI.SetActive(false);
        pauseMenuUI.SetActive(false);
    }

    private void Update()
    {
        if (!endGameui)
        {
            if (pauseMenu.action.WasPressedThisFrame() && !pauseIsActive)
            {
                pauseMenuUI.SetActive(true);
                Time.timeScale = 0f;
                pauseIsActive = true;
            }
            else if (pauseMenu.action.WasPressedThisFrame() && pauseIsActive)
            {
                pauseMenuUI.SetActive(false);
                Time.timeScale = 1f;
                pauseIsActive = false;
            }
        }
        
    }

    public void ShowWin()
    {
        youWinUI.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ShowLose()
    {
        youLoseUI.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("SampleScene");
    }

    public void QuitMenu()
    {
        SceneManager.LoadScene("Splashscreens");
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit");
    }
}
