using System;
using UnityEngine;

public class Hall : MonoBehaviour
{
    [SerializeField] private ResourceRegistry _registry;

    private int _deliveredCount;

    public event Action<int> Delivered;

    private void OnEnable()
    {
        _registry.ResourceRemoved += AddResource;
    }

    private void OnDisable()
    {
        _registry.ResourceRemoved -= AddResource; 
    }

    private void AddResource()
    {
        _deliveredCount++;
        Delivered?.Invoke(_deliveredCount);
    }
}