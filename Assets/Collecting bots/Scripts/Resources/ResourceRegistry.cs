using System;
using System.Collections.Generic;
using UnityEngine;

public class ResourceRegistry : MonoBehaviour
{
    private readonly List<Resource> _free = new List<Resource>();
    private readonly List<Resource> _busy = new List<Resource>();

    public event Action ResourceRemoved;

    public bool TryRegister(Resource resource)
    {
        if(resource == null || _free.Contains(resource) || _busy.Contains(resource))
        {
            return false;
        }

        _free.Add(resource);
        return true;
    }

    public bool TryGetFree(out  Resource resource)
    {
        resource = null;

        for (int i = 0; i < _free.Count; i++)
        {
            resource = _free[i];

            if (resource == null) 
            {
                _free.RemoveAt(i);
                i--;
                continue;
            }

            _free.RemoveAt(i);
            _busy.Add(resource);
            return true;
        }

        return false;
    }

    public void Remove(Resource resource)
    {
        bool removedFromFree = _free.Remove(resource);
        bool removedFromBusy = _busy.Remove(resource);

        if (removedFromFree || removedFromBusy)
        {
            ResourceRemoved?.Invoke();
        }
    }
}
