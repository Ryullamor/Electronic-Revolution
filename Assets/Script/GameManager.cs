using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI scoreText;
    public int score;
    public float currentTime;
    private bool timeRunning = true;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Update()
    {
        if (timeRunning)
        {
            currentTime += Time.deltaTime;
            UpdateTimerUI();
        }
    }
    public void UpdateTimerUI()
    {
        int minutes = Mathf.FloorToInt(currentTime / 60);
        int seconds = Mathf.FloorToInt(currentTime % 60);
        timerText.text = minutes.ToString() + " : " + seconds.ToString();
    }
    public void ResetTimer()
    {
        currentTime = 0f;
        UpdateTimerUI();
    }
    public void PauseTimer(bool pause)
    {
        timeRunning = !pause;
    }
    public GameObject WinPanel;
    public GameObject LosePanel;

    private bool gameEnded = false;

    public void WinGame()
    {
        if (gameEnded) return;
        gameEnded = true;
        WinPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void LoseGame()
    {
        if (gameEnded) return;
        gameEnded = true;
        LosePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void Restart1()
    {
        SceneManager.LoadScene("Level1");
        Time.timeScale = 1;
    }
    public void Restart2()
    {
        SceneManager.LoadScene("Level2");
        Time.timeScale = 1;
    }public void Restart3()
    {
        SceneManager.LoadScene("Level3");
        Time.timeScale = 1;
    }public void Restart4()
    {
        SceneManager.LoadScene("Level4");
        Time.timeScale = 1;
    }
   public void Menu()
    {
      SceneManager.LoadScene("SampleScene");
   }
   public void AddScore(int value)
   {
      score += value;
      scoreText.text = score.ToString();
   }
}
