using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private const string PLAYER_PREFS_BEST_SCORE = "BestScore";

    public event EventHandler OnStateChanged;
    public event EventHandler OnScoreChanged;

    private enum State
    {
        CountdownToStart,
        GamePlaying,
        GamePaused,
        GameOver,
    }

    [SerializeField] private float countdownTimerMax = 3f;

    private State state;
    private float countdownTimer;
    private float gamePlayingTimer;
    private int score;
    private bool isNewBest;

    private void Awake()
    {
        Instance = this;
        Application.targetFrameRate = 60;
        StartCountdown();
    }

    private void Start()
    {
        GameInput.Instance.OnPauseAction += GameInput_OnPauseAction;
    }

    private void GameInput_OnPauseAction(object sender, EventArgs e)
    {
        if (state == State.GamePaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    private void Update()
    {
        switch (state)
        {
            case State.CountdownToStart:
                countdownTimer -= Time.deltaTime;
                if (countdownTimer <= 0f)
                {
                    SetState(State.GamePlaying);
                }
                break;

            case State.GamePlaying:
                gamePlayingTimer += Time.deltaTime;
                break;
        }
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            PauseGame();
        }
    }

    public void PauseGame()
    {
        if (state != State.GamePlaying && state != State.CountdownToStart) return;

        Time.timeScale = 0f;
        SetState(State.GamePaused);
    }

    public void ResumeGame()
    {
        if (state != State.GamePaused) return;

        StartCountdown();
    }

    public void AddScore(int amount)
    {
        if (state != State.GamePlaying) return;

        score += amount;
        OnScoreChanged?.Invoke(this, EventArgs.Empty);
    }

    public void GameOver()
    {
        if (state != State.GamePlaying) return;

        isNewBest = score > GetBestScore();

        if (isNewBest)
        {
            PlayerPrefs.SetInt(PLAYER_PREFS_BEST_SCORE, score);
            PlayerPrefs.Save();
        }

        SetState(State.GameOver);
    }

    private void StartCountdown()
    {
        countdownTimer = countdownTimerMax;
        Time.timeScale = 1f;
        SetState(State.CountdownToStart);
    }

    private void SetState(State newState)
    {
        state = newState;
        OnStateChanged?.Invoke(this, EventArgs.Empty);
    }

    public bool IsCountdownToStartActive()
    {
        return state == State.CountdownToStart;
    }

    public bool IsGamePlaying()
    {
        return state == State.GamePlaying;
    }

    public bool IsGamePaused()
    {
        return state == State.GamePaused;
    }

    public bool IsGameOver()
    {
        return state == State.GameOver;
    }

    public float GetCountdownTimer()
    {
        return countdownTimer;
    }

    public float GetGamePlayingTimer()
    {
        return gamePlayingTimer;
    }

    public int GetScore()
    {
        return score;
    }

    public bool IsNewBest()
    {
        return isNewBest;
    }

    public static int GetBestScore()
    {
        return PlayerPrefs.GetInt(PLAYER_PREFS_BEST_SCORE, 0);
    }
}
