using UnityEngine;
using UnityEngine.InputSystem;

public class UiManagerScript : MonoBehaviour
{
    [SerializeField] private GameObject youLoseUI;
    [SerializeField] private GameObject youWinUI;
    [SerializeField] private GameObject pauseMenuUI;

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
            if (pauseMenu.action.IsPressed() && !pauseIsActive)
            {
                pauseMenuUI.SetActive(true);
                Time.timeScale = 0f;
                pauseIsActive = true;
            }
            else if (pauseMenu.action.IsPressed() && pauseIsActive)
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

}
