using UnityEngine;
using UnityEngine.SceneManagement;

public class JOGARJOGO : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void StartGame()
    {
        SceneManager.LoadSceneAsync("JOGO");
    }

    public void QuitGame()
    {
        Application.Quit();
    }


}
