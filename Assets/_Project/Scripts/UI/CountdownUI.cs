using System;
using TMPro;
using UnityEngine;

public class CountdownUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI countdownText;

    private int previousCountdownNumber;

    private void Start()
    {
        GameManager.Instance.OnStateChanged += GameManager_OnStateChanged;
        UpdateVisual();
    }

    private void GameManager_OnStateChanged(object sender, EventArgs e)
    {
        UpdateVisual();
    }

    private void Update()
    {
        int countdownNumber = Mathf.CeilToInt(GameManager.Instance.GetCountdownTimer());
        if (countdownNumber == previousCountdownNumber) return;

        previousCountdownNumber = countdownNumber;
        countdownText.SetText("{0}", countdownNumber);
        SoundManager.Instance.PlayCountdownSound();
    }

    private void UpdateVisual()
    {
        if (GameManager.Instance.IsCountdownToStartActive())
        {
            Show();
        }
        else
        {
            Hide();
        }
    }

    private void Show()
    {
        previousCountdownNumber = 0;
        gameObject.SetActive(true);
    }

    private void Hide()
    {
        gameObject.SetActive(false);
    }
}
