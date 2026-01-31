using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Generic object pool for performance optimization
/// Prevents garbage collection from Instantiate/Destroy
/// </summary>
public class ObjectPool<T> where T : Component
{
    private readonly T prefab;
    private readonly Queue<T> available = new Queue<T>();
    private readonly HashSet<T> active = new HashSet<T>();
    private readonly Transform parent;
    private readonly int maxSize;

    public int AvailableCount => available.Count;
    public int ActiveCount => active.Count;
    public int TotalCount => available.Count + active.Count;

    /// <summary>
    /// Create object pool
    /// </summary>
    /// <param name="prefab">Object to pool</param>
    /// <param name="initialSize">Pre-instantiated objects</param>
    /// <param name="maxSize">Max pool size (0 = unlimited)</param>
    /// <param name="parent">Parent transform for organization</param>
    public ObjectPool(T prefab, int initialSize = 10, int maxSize = 0, Transform parent = null)
    {
        this.prefab = prefab;
        this.maxSize = maxSize;
        this.parent = parent;

        // Pre-populate pool
        for (int i = 0; i < initialSize; i++)
        {
            CreateNewObject();
        }
    }

    /// <summary>Get object from pool</summary>
    public T Get()
    {
        T obj;

        if (available.Count > 0)
        {
            // Reuse existing
            obj = available.Dequeue();
        }
        else if (maxSize == 0 || TotalCount < maxSize)
        {
            // Create new if under limit
            obj = CreateNewObject();
        }
        else
        {
            // Pool exhausted and at max size
            Debug.LogWarning($"Pool exhausted! Max size: {maxSize}");
            return null;
        }

        obj.gameObject.SetActive(true);
        active.Add(obj);
        return obj;
    }

    /// <summary>Get object at specific position/rotation</summary>
    public T Get(Vector3 position, Quaternion rotation)
    {
        T obj = Get();
        if (obj != null)
        {
            obj.transform.position = position;
            obj.transform.rotation = rotation;
        }
        return obj;
    }

    /// <summary>Return object to pool</summary>
    public void Return(T obj)
    {
        if (obj == null) return;

        if (!active.Remove(obj))
        {
            Debug.LogWarning($"Trying to return object that wasn't from this pool!");
            return;
        }

        obj.gameObject.SetActive(false);

        // Reset to parent
        if (parent != null)
        {
            obj.transform.SetParent(parent);
        }

        available.Enqueue(obj);
    }

    /// <summary>Return all active objects to pool</summary>
    public void ReturnAll()
    {
        // Copy to array to avoid modification during iteration
        T[] activeArray = new T[active.Count];
        active.CopyTo(activeArray);

        foreach (T obj in activeArray)
        {
            Return(obj);
        }
    }

    /// <summary>Clear and destroy all objects</summary>
    public void Clear()
    {
        foreach (T obj in available)
        {
            if (obj != null)
                Object.Destroy(obj.gameObject);
        }

        foreach (T obj in active)
        {
            if (obj != null)
                Object.Destroy(obj.gameObject);
        }

        available.Clear();
        active.Clear();
    }

    private T CreateNewObject()
    {
        T obj = Object.Instantiate(prefab, parent);
        obj.gameObject.SetActive(false);
        available.Enqueue(obj);
        return obj;
    }
}