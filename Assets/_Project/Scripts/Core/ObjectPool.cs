using System.Collections.Generic;
using UnityEngine;

public class ObjectPool<T> where T : Component, IPoolable
{
    private T prefab;
    private Queue<T> available = new Queue<T>();
    private List<T> active = new List<T>();

    public ObjectPool(T prefab)
    {
        this.prefab = prefab;
    }

    public T Get()
    {
        return null;
    }

    public void Release(T item)
    {
    }

    public void ReleaseAll()
    {
    }
}
