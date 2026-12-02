using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuButtons : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene("SortTheSheep");
    }

    public void OnApplicationQuit()
    {
        Debug.Log("Game Quit");
        Application.Quit();
    }
}
