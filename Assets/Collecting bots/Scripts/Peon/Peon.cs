using System;
using UnityEngine;

public class Peon : MonoBehaviour
{
    [SerializeField] private PeonStates _state;
    [SerializeField] private Movement _movement;
    [SerializeField] private Transform _transportZone;

    public event Action<Peon> ResourceTaked;
    public event Action<Peon> FinishedWork;
    public PeonStates State => _state;
    public Resource CurrentResource { get; private set; }

    private void OnEnable()
    {
        _movement.Arrived += OnMovementArrived;
    }

    private void Start()
    {
        _state = PeonStates.Free;
    }

    private void OnDisable()
    {
        _movement.Arrived -= OnMovementArrived;
    }

    public void GoToResource(Resource resource)
    {
        CurrentResource = resource;
        _state = PeonStates.Working;
        _movement.SetTarget(resource.transform.position);
    }

    public void Returning(Vector3 target)
    {
        _state = PeonStates.Returning;
        _movement.SetTarget(target);
    }

    public void SetStateFree(Vector3 target)//!
    {
        _state = PeonStates.Free;
        _movement.SetTarget(target);
    }

    private void OnMovementArrived(Movement movement)
    {
        switch (_state)
        {
            case PeonStates.Working:
                CurrentResource.PickUp(_transportZone);
                ResourceTaked?.Invoke(this);
                Debug.Log("ResouceTaked");
                break;

            case PeonStates.Returning:
                CurrentResource.Drop();
                FinishedWork?.Invoke(this);
                Debug.Log("ResourceDroped");
                break;
        }
    }
}
