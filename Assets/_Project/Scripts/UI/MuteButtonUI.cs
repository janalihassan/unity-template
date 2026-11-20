using System;
using UnityEngine;
using UnityEngine.UI;

public class MuteButtonUI : MonoBehaviour
{
    [SerializeField] private Button muteButton;
    [SerializeField] private Image iconImage;
    [SerializeField] private Sprite soundOnSprite;
    [SerializeField] private Sprite soundOffSprite;

    private void Awake()
    {
        muteButton.onClick.AddListener(() => {
            SoundManager.Instance.ToggleMute();
        });
    }

    private void Start()
    {
        SoundManager.Instance.OnMuteChanged += SoundManager_OnMuteChanged;
        UpdateVisual();
    }

    private void SoundManager_OnMuteChanged(object sender, EventArgs e)
    {
        UpdateVisual();
    }

    private void UpdateVisual()
    {
        iconImage.sprite = SoundManager.Instance.IsMuted() ? soundOffSprite : soundOnSprite;
    }
}
