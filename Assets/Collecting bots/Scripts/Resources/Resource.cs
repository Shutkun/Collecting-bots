using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Resource : MonoBehaviour
{
    private Vector3 _scaleBeforePickup;
    private Rigidbody _rigidbody;

    public event Action<Resource> Droped;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    public void PickUp(Transform obj)
    {
        _scaleBeforePickup = transform.localScale;

        _rigidbody.isKinematic = true;
        transform.localScale = _scaleBeforePickup / 2f;
        Relocate(obj);
    }

    public void Drop()
    {
        transform.localScale = _scaleBeforePickup;
        _rigidbody.isKinematic = false;
        Droped?.Invoke(this);
    }

    public void Relocate(Transform obj)
    {
        transform.position = transform.position;
        transform.SetParent(obj);
    }
}
