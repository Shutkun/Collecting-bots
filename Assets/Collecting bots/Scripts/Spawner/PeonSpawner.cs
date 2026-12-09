using UnityEngine;

public class PeonSpawner : Spawner<Peon>
{
    [SerializeField] private PeonManager _manager;

    protected override void SubscribeOnEvent(Peon peon)
    {
        peon.ResourceTaked += _manager.Returning;
        peon.FinishedWork += _manager.SetFreeState;
    }

    protected override void UnsubscribeOnEvent(Peon peon)
    {
        peon.ResourceTaked += _manager.Returning;
        peon.FinishedWork -= _manager.SetFreeState;
    }
}
