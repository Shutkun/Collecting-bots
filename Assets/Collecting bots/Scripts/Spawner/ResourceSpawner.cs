using UnityEngine;

public class ResourceSpawner : Spawner<Resource>
{
    [SerializeField] private ResourceRegistry _registry;

    protected override void SubscribeOnEvent(Resource resource)
    {
        resource.Dropped += _registry.Remove;
        resource.Dropped += ReleaseObject;
    }

    protected override void UnsubscribeOnEvent(Resource resource)
    {
        resource.Dropped -= _registry.Remove;
        resource.Dropped -= ReleaseObject;
    }
}
