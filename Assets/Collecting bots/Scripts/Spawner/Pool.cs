using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

public class Pool<T> where T : MonoBehaviour
{
    private T _prefab;
    private Stack<T> _objects = new Stack<T>();

    public Pool(T prefab)
    {
        _prefab = prefab;
    }

    public T Get()
    {
        if (_objects.Count == 0)
        {
            Create();
        }

        return _objects.Pop();
    }

    public void Release(T obj)
    {
        obj.gameObject.SetActive(false);
        _objects.Push(obj);
    }

    private void Create()
    {
        var obj = Object.Instantiate(_prefab);
        Release(obj);
    }
}
