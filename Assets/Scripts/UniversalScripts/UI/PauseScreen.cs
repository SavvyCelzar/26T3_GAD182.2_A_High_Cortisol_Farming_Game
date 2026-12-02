using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;


public class PauseScreen : MonoBehaviour
{
   [SerializeField] private Canvas pauseCanvas;
   [SerializeField] private Button continueButton;
   [SerializeField] private Button quitButton;

    private AudioSource backgroundMusic;
    private AudioSource pauseEnabledSFX;
    private AudioSource pauseDisabledSFX;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1.0f;
        GetUIReferencesAndListeners();
        pauseCanvas.enabled = false; 
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Pause();
            backgroundMusic.Pause();
            pauseEnabledSFX.Play();
        }

    }

    private void GetUIReferencesAndListeners()
    {
        GameObject pauseScreen = GameObject.Find("PauseScreen");
        if (pauseScreen != null)
        {
            pauseCanvas = pauseScreen.GetComponent<Canvas>();   
        }
        GameObject resume = GameObject.Find("PSResumeButton"); // PS = Pause Screen; just differentiates it from the Game Over Screen's buttons that do the same things really
        if(resume != null)
        {
            continueButton = resume.GetComponent<Button>();
        }

        GameObject quit = GameObject.Find("PSQuitButton");
        if(quit != null)
        {
            quitButton = quit.GetComponent<Button>();
        }

        backgroundMusic = GameObject.Find("Background Music").GetComponent<AudioSource>();
        pauseEnabledSFX = GameObject.Find("PauseEnabledSFX").GetComponent<AudioSource>();
        pauseDisabledSFX = GameObject.Find("PauseDisabledSFX").GetComponent<AudioSource>();

        continueButton.onClick.AddListener(Resume);
        quitButton.onClick.AddListener(QuitToMenu);

    }

    private void Pause()
    {
        Time.timeScale = 0;
        pauseCanvas.enabled = true;
        pauseEnabledSFX.Play();
    }

    public void Resume()
    {
        Time.timeScale = 1;
        pauseCanvas.enabled = false;
        backgroundMusic.Play();
        pauseDisabledSFX.Play();
    }

    public void QuitToMenu()
    {
        SceneManager.LoadScene("MainMenu"); // Change the name to whatever we call the main menu later in development.
    }
}
