using System.Collections.Generic;
using UnityEngine;

public abstract class ObjectManager<T> : MonoBehaviour where T : MonoBehaviour
{
    [SerializeField] protected T Object;
    [SerializeField] protected Spawner<T> Spawner;
    [Space]
    [SerializeField] protected int SpawnCount;

    protected List<T> Objects = new List<T>();

    private void Start()
    {
        SpawnToTarget();
    }

    protected void SpawnToTarget()
    {
        Objects.RemoveAll(o => o == null || !o.gameObject.activeInHierarchy);

        while (Objects.Count < SpawnCount)
        {
            T obj = Spawner.SpawnObject();

            if (obj == null)
            {
                break;
            }

            Objects.Add(obj);
            SubscribeOnEvent();
        }

    }

    protected virtual void SubscribeOnEvent() { }
}
