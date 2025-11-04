using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{

    public void PlayGame()
    {
        SceneManager.LoadScene("GameScene"); // Reempazar 1 con el índice de la escena del juego
    }
    public void RulesGame()
    {
        SceneManager.LoadScene("RulesScene"); 
    }
    public void MenuGame()
    {
        SceneManager.LoadScene("MenuScene");
    }
    public void QuitGame()
    {
        Debug.Log("Quit Game");
        Application.Quit(); // En android cierra la aplicación

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
