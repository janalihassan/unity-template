using UnityEngine;

[CreateAssetMenu()]
public class DifficultySO : ScriptableObject
{
    public float startSpeed = 3f;
    public float maxSpeed = 9f;
    public float startSpawnInterval = 1.2f;
    public float minSpawnInterval = 0.4f;
    public float secondsToMax = 60f;

    public float GetSpeed(float gamePlayingTimer)
    {
        return Mathf.Lerp(startSpeed, maxSpeed, GetProgress(gamePlayingTimer));
    }

    public float GetSpawnInterval(float gamePlayingTimer)
    {
        return Mathf.Lerp(startSpawnInterval, minSpawnInterval, GetProgress(gamePlayingTimer));
    }

    private float GetProgress(float gamePlayingTimer)
    {
        return Mathf.Clamp01(gamePlayingTimer / secondsToMax);
    }
}
