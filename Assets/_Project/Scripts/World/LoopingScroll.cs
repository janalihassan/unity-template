using UnityEngine;

public class LoopingScroll : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    [SerializeField] private float tileWidth = 20.48f;

    private float startX;
    private float scrolledDistance;

    private void Awake()
    {
        startX = transform.position.x;
    }

    private void Update()
    {
        scrolledDistance += speed * Time.deltaTime;

        float x = startX - Mathf.Repeat(scrolledDistance, tileWidth);
        transform.position = new Vector3(x, transform.position.y, transform.position.z);
    }
}
