using UnityEngine;
using UnityEngine.UI;

public class ButtonClickSoundUI : MonoBehaviour
{
    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(() => {
            SoundManager.Instance.PlayButtonClickSound();
        });
    }
}
