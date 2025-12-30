using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Logic : MonoBehaviour
{
    public int playerScore;
    public Text score;
    public GameObject GameOverScene;
    public GameObject bird;
    public AudioSource sound;

    public void addScore()
    {
        playerScore++;
        score.text = playerScore.ToString();
        sound.Play();
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GameOver()
    {
        GameOverScene.SetActive(true);
    }
}
