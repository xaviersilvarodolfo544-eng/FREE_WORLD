using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public bool gameStarted = false;
    public bool gameOver = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void StartGame()
    {
        gameStarted = true;
        gameOver = false;
        Time.timeScale = 1f;
        Debug.Log("FREE WORLD iniciado!");
    }

    public void EndGame()
    {
        gameOver = true;
        gameStarted = false;
        Time.timeScale = 0f;
        Debug.Log("FIM DE JOGO!");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
        );
    }
}