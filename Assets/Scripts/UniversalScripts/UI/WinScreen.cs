using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class WinScreen : MonoBehaviour
{
    public Canvas winCanvas;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button quitButton;

    public AudioSource WinSFX;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetUIReferencesAndListeners();
        winCanvas.enabled = false;
    }

    private void GetUIReferencesAndListeners()
    {
        GameObject winScreen = GameObject.Find("WinScreen");
        if (winScreen != null)
        {
            winCanvas = winScreen.GetComponent<Canvas>();
        }
        GameObject resume = GameObject.Find("WINContinueButton");
        if (resume != null)
        {
            continueButton = resume.GetComponent<Button>();
        }

        GameObject quit = GameObject.Find("WINQuitButton");
        if (quit != null)
        {
            quitButton = quit.GetComponent<Button>();
        }

        WinSFX = GameObject.Find("WinSFX").GetComponent<AudioSource>();

        continueButton.onClick.AddListener(Replay);
        quitButton.onClick.AddListener(QuitToMenu);
    }

    public void Replay()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu"); // Change the name to whatever we call the main menu later in development.
    }
}
