using System;
using System.Collections.Generic;
using UnityEngine;

public class ServiceLocator : MonoBehaviour
{
    public static ServiceLocator Instance;

    private readonly Dictionary<Type, object> _container = new();

    public void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void Register<T>(T instance) where T : class
    {
        _container[typeof(T)] = instance;
    }

    public void Get<T>(out T instance) where T : class
    {
        instance = _container[typeof(T)] as T;
    }
}