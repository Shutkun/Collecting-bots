using UnityEngine;

[RequireComponent(typeof(Collider))]
public abstract class Spawner<T> : MonoBehaviour where T : MonoBehaviour
{
    [SerializeField] protected T Prefab;
    [SerializeField] protected Transform Container;
    [SerializeField] private Collider _spawnAreaCollider;
    [SerializeField] private Collider _floorCollider;
    [Space]
    [SerializeField] private float _clearanceRadius = 1.0f;
    [SerializeField] private int _maxAttempts = 100;

    public int ActiveObjectCount { get; private set;  }
    private Pool<T> _pool;

    protected virtual void Awake()
    {
        _pool = new Pool<T>(Prefab);
    }

    public T SpawnObject()
    {
        Vector3 position = SetPosition();
        T obj = _pool.Get();
        obj.transform.SetParent(Container,false);
        obj.gameObject.SetActive(true);

        Collider collider = obj.GetComponent<Collider>();

        if (collider != null)
        {
            position.y += collider.bounds.extents.y;
        }

        SubscribeOnEvent(obj);
        obj.transform.position = position;
        ActiveObjectCount++;

        return obj;
    }

    protected virtual Vector3 SetPosition()
    {
        Bounds bounds = _spawnAreaCollider.bounds;
        Vector3 center = transform.position;

        for (int i = 0; i < _maxAttempts; i++)
        {
            Vector3 point = new Vector3(
                Random.Range(bounds.min.x, bounds.max.x),
                center.y,
                Random.Range(bounds.min.z, bounds.max.z));

            Collider[] hits = Physics.OverlapSphere(point, _clearanceRadius);
            bool isFree = true;

            foreach (Collider hit in hits)
            {
                if (hit == _floorCollider || hit.isTrigger)
                {
                    continue;
                }

                isFree = false;
                break;
            }

            if (isFree)
            {
                return point;
            }
        }

        return center;
    }

    protected void ReleaseObject(T obj)
    {
        UnsubscribeOnEvent(obj);
        obj.transform.SetParent(Container, false);
        _pool.Release(obj);
        ActiveObjectCount--;
        Debug.Log(ActiveObjectCount);
    }

    protected virtual void SubscribeOnEvent(T obj) { }
    protected virtual void UnsubscribeOnEvent(T obj) { }
}
