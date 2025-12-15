using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using TMPro;
using UnityEngine.UI;
using NUnit.Framework;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    public List<GameObject> targets;
    private float spawnRate = 1.0f;
    public TextMeshProUGUI scoreText;
    private int score;
   
    public TextMeshProUGUI gameOverText;
    public bool isGameActive;
    public Button restartButton;

    public GameObject titleScreen;
    public TextMeshProUGUI livesText;
    private int lives;

    public GameObject pauseScreen;
    private bool paused ;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // isGameActive = true;
        // score = 0;
        // StartCoroutine(SpawnTarget());

        // // scoreText.text = "Score: " + score;
        // UpdateScore(0);
        // gameOverText.gameObject.SetActive(true);
    }

    public void StartGame(int difficulty)
    {
        isGameActive = true;
        score = 0;
        StartCoroutine(SpawnTarget());

        // scoreText.text = "Score: " + score;
        UpdateScore(0);
        titleScreen.gameObject.SetActive(false);
        spawnRate /= difficulty;
        UpdateLives(3);

    }

    void ChangePaused()
    {
        // paused = !paused;
        if (!paused)
        {
            paused = true;
            // Time.timeScale = 0;
            pauseScreen.SetActive(true);
            Time.timeScale = 0;
        }
        else
        {
            paused = false;
            pauseScreen.gameObject.SetActive(false);
            Time.timeScale = 1;
        }
    }
    
    public void GameOver()
    {
        isGameActive = false;
        gameOverText.gameObject.SetActive(true);
        // StopAllCoroutines();
        restartButton.gameObject.SetActive(true);
    }

    IEnumerator SpawnTarget()
    {
        while (isGameActive)
        {
            // UpdateScore(5);
            yield return new WaitForSeconds(spawnRate);
            int index = Random.Range(0, targets.Count);
            Instantiate(targets[index]);
        }
    }
    public void UpdateScore(int scoreToAdd)
    {
        score += scoreToAdd;
        scoreText.text = "Score: " + score;
    }

    public void UpdateLives(int livesToAdd)
    {
        lives += livesToAdd;
        livesText.text = "Lives: " + lives;
        if (lives <= 0)
        {
            GameOver();
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.P))
        {
            ChangePaused();
        }
    }
}
