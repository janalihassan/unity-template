using System;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    private const string PLAYER_PREFS_MUTED = "Muted";

    public event EventHandler OnMuteChanged;

    [SerializeField] private AudioClipRefsSO audioClipRefsSO;

    private AudioSource audioSource;
    private bool isMuted;

    private void Awake()
    {
        Instance = this;
        audioSource = GetComponent<AudioSource>();

        isMuted = PlayerPrefs.GetInt(PLAYER_PREFS_MUTED, 0) == 1;
        AudioListener.volume = isMuted ? 0f : 1f;
    }

    private void Start()
    {
        if (GameManager.Instance == null) return;

        GameManager.Instance.OnScoreChanged += GameManager_OnScoreChanged;
        GameManager.Instance.OnStateChanged += GameManager_OnStateChanged;
    }

    private void GameManager_OnScoreChanged(object sender, EventArgs e)
    {
        PlaySound(audioClipRefsSO.score);
    }

    private void GameManager_OnStateChanged(object sender, EventArgs e)
    {
        if (GameManager.Instance.IsGameOver())
        {
            PlaySound(audioClipRefsSO.gameOver);
        }
    }

    private void PlaySound(AudioClip audioClip)
    {
        audioSource.PlayOneShot(audioClip);
    }

    public void PlayButtonClickSound()
    {
        PlaySound(audioClipRefsSO.buttonClick);
    }

    public void PlayCountdownSound()
    {
        PlaySound(audioClipRefsSO.countdown);
    }

    public void ToggleMute()
    {
        isMuted = !isMuted;
        AudioListener.volume = isMuted ? 0f : 1f;

        PlayerPrefs.SetInt(PLAYER_PREFS_MUTED, isMuted ? 1 : 0);
        PlayerPrefs.Save();

        OnMuteChanged?.Invoke(this, EventArgs.Empty);
    }

    public bool IsMuted()
    {
        return isMuted;
    }
}
