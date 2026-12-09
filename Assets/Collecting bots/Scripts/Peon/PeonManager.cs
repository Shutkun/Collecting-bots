using System;
using System.Linq;
using UnityEngine;

public class PeonManager : ObjectManager<Peon>
{
    [SerializeField] private ResourceRegistry _resourceRegistry;
    [SerializeField] private Transform _dropZone;
    [SerializeField] private Transform _waitingZone;

    public event Action<int> PeonCountChanged;

    private void Update()
    {
        SendPeonResource();
    }

    public void Returning(Peon peon)
    {
        Debug.Log("Return");
        peon.Returning(_dropZone.position);
    }

    public void SetFreeState(Peon peon)
    {
        Debug.Log("Freee");
        peon.SetStateFree(_waitingZone.position);
    }

    protected override void SubscribeOnEvent()
    {
        PeonCountChanged?.Invoke(Objects.Count);
    }

    private void SendPeonResource()
    {
        Peon peon = Objects.FirstOrDefault(x => x.State == PeonStates.Free);

        if (peon == null || _resourceRegistry.TryGetFree(out Resource resource) == false)
        {
            return;
        }

        peon.GoToResource(resource);
    }
}
