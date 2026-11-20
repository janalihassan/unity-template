using UnityEngine;

public class DemoCoin : MonoBehaviour
{
    private float fallSpeed;
    private float bottomY;

    private void Start()
    {
        bottomY = Camera.main.ViewportToWorldPoint(Vector3.zero).y - 1f;
    }

    private void Update()
    {
        if (!GameManager.Instance.IsGamePlaying()) return;

        transform.position += Vector3.down * fallSpeed * Time.deltaTime;

        if (transform.position.y < bottomY)
        {
            GameManager.Instance.GameOver();
        }
    }

    public void SetFallSpeed(float fallSpeed)
    {
        this.fallSpeed = fallSpeed;
    }
}
