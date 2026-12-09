using System;
using UnityEngine;

public class Scaner : MonoBehaviour
{
    [SerializeField] private float _radius;
    [Space]
    [SerializeField] private PlayerInputController _inputController;
    [SerializeField] private LayerMask _resourceLayer;
    [SerializeField] private ResourceRegistry _resourceRegistry;

    private void OnEnable()
    {
        _inputController.ScanAsked += DoScan;
    }

    private void OnDisable()
    {
        _inputController.ScanAsked -= DoScan;
    }

    private void DoScan()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, _radius, _resourceLayer);

        foreach (Collider collider in colliders)
        {
            if (collider.TryGetComponent<Resource>(out Resource resource))
            {
                _resourceRegistry.TryRegister(resource);
            }
        }
    }
}
