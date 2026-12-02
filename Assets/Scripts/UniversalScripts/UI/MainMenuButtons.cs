using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuButtons : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene("Sort The Sheep");
    }

    public void OnApplicationQuit()
    {
        Application.Quit();
    }
}
