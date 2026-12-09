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

    private void SpawnToTarget()
    {
        while (Objects.Count < SpawnCount)
        {
            Objects.Add(Spawner.SpawnObject());
            SubscribeOnEvent();
        }
    }

    protected virtual void SubscribeOnEvent() { }
}
