using UnityEngine;
using UnityEngine.Pool;

public class PooledObject : MonoBehaviour
{
    private IObjectPool<PooledObject> pool;

    public void SetPool(IObjectPool<PooledObject> pool)
    {
        this.pool = pool;
    }

    public void ReturnToPool()
    {
        pool.Release(this);
    }
}
