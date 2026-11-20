using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GamePlayingUI : MonoBehaviour
{
    [SerializeField] private Button pauseButton;
    [SerializeField] private TextMeshProUGUI scoreText;

    private void Awake()
    {
        pauseButton.onClick.AddListener(() => {
            GameManager.Instance.PauseGame();
        });
    }

    private void Start()
    {
        GameManager.Instance.OnStateChanged += GameManager_OnStateChanged;
        GameManager.Instance.OnScoreChanged += GameManager_OnScoreChanged;
        UpdateScore();
        UpdateVisual();
    }

    private void GameManager_OnStateChanged(object sender, EventArgs e)
    {
        UpdateVisual();
    }

    private void GameManager_OnScoreChanged(object sender, EventArgs e)
    {
        UpdateScore();
    }

    private void UpdateScore()
    {
        scoreText.text = GameManager.Instance.GetScore().ToString();
    }

    private void UpdateVisual()
    {
        if (GameManager.Instance.IsGameOver())
        {
            Hide();
        }
        else
        {
            Show();
        }
    }

    private void Show()
    {
        gameObject.SetActive(true);
    }

    private void Hide()
    {
        gameObject.SetActive(false);
    }
}
