using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody),typeof(Collider))]
public class Resource : MonoBehaviour
{
    private Vector3 _initialScale;

    private Rigidbody _rigidbody;
    private Collider _collider;

    public event Action<Resource> Dropped;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _collider = GetComponent<Collider>();
        _initialScale = transform.localScale;
    }

    private void OnEnable()
    {
        transform.localScale = _initialScale;
        _collider.enabled = true;
    }

    public void PickUp(Transform holder)
    {
        _collider.enabled = false;
        _rigidbody.isKinematic = true;
        Relocate(holder);
    }

    public void Drop()
    {
        _collider.enabled = true;
        _rigidbody.isKinematic = false;
        Dropped?.Invoke(this);
    }

    private void Relocate(Transform holder)
    {
        transform.position = holder.position;
        transform.SetParent(holder, true);
    }
}
