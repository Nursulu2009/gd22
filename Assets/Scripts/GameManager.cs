using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public int lives = 3;

    public bool isGameOver = false; // ← ВОТ ЭТА СТРОКА ОБЯЗАТЕЛЬНА

    public GameObject[] hearts3D;
    public GameObject gameOverScreen;

    void Start()
    {
        UpdateHearts();
        gameOverScreen.SetActive(false);
    }

    public void LoseLife()
    {
        if (isGameOver) return;

        lives--;
        UpdateHearts();

        if (lives <= 0)
        {
            GameOver();
        }
    }

    void UpdateHearts()
    {
        for (int i = 0; i < hearts3D.Length; i++)
        {
            hearts3D[i].SetActive(i < lives);
        }
    }

    void GameOver()
    {
        isGameOver = true; // ← ВАЖНО
        Time.timeScale = 0f;
        gameOverScreen.SetActive(true);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
