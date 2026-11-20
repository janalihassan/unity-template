using System;
using UnityEngine;
using UnityEngine.Pool;

public class DemoSpawner : MonoBehaviour
{
    [SerializeField] private DifficultySO difficultySO;
    [SerializeField] private PooledObject coinPrefab;
    [SerializeField] private float spawnMargin = 1f;

    private IObjectPool<PooledObject> coinPool;
    private float spawnTimer;

    private void Awake()
    {
        coinPool = new ObjectPool<PooledObject>(
            createFunc: () =>
            {
                PooledObject coin = Instantiate(coinPrefab, transform);
                coin.SetPool(coinPool);
                return coin;
            },
            actionOnGet: (coin) => coin.gameObject.SetActive(true),
            actionOnRelease: (coin) => coin.gameObject.SetActive(false),
            collectionCheck: false,
            defaultCapacity: 10,
            maxSize: 30
        );
    }

    private void Start()
    {
        GameInput.Instance.OnTapAction += GameInput_OnTapAction;
    }

    private void GameInput_OnTapAction(object sender, GameInput.OnTapActionEventArgs e)
    {
        if (!GameManager.Instance.IsGamePlaying()) return;

        Vector2 worldPosition = Camera.main.ScreenToWorldPoint(e.screenPosition);
        Collider2D hit = Physics2D.OverlapPoint(worldPosition);
        if (hit != null && hit.TryGetComponent(out PooledObject coin))
        {
            coin.ReturnToPool();
            GameManager.Instance.AddScore(1);
        }
    }

    private void Update()
    {
        if (!GameManager.Instance.IsGamePlaying()) return;

        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f)
        {
            float gamePlayingTimer = GameManager.Instance.GetGamePlayingTimer();
            spawnTimer = difficultySO.GetSpawnInterval(gamePlayingTimer);
            SpawnCoin(difficultySO.GetSpeed(gamePlayingTimer));
        }
    }

    private void SpawnCoin(float fallSpeed)
    {
        Vector3 bottomLeft = Camera.main.ViewportToWorldPoint(Vector3.zero);
        Vector3 topRight = Camera.main.ViewportToWorldPoint(Vector3.one);
        float x = UnityEngine.Random.Range(bottomLeft.x + spawnMargin, topRight.x - spawnMargin);

        PooledObject coin = coinPool.Get();
        coin.transform.position = new Vector3(x, topRight.y + spawnMargin, 0f);
        coin.GetComponent<DemoCoin>().SetFallSpeed(fallSpeed);
    }
}
