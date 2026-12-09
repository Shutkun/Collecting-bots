using UnityEngine;

public class ResourceSpawner : Spawner<Resource>
{
    [SerializeField] private ResourceRegistry _registry;

    protected override void SubscribeOnEvent(Resource obj)
    {
        obj.Droped += _registry.Remove;
        obj.Droped += ReleaseObject;
    }

    protected override void UnsubscribeOnEvent(Resource obj)
    {
        obj.Droped -= _registry.Remove;
        obj.Droped -= ReleaseObject;
    }
}
