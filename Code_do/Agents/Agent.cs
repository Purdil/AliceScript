using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public abstract class Agent : MonoBehaviour
{
    private Dictionary<Type, IComponent> _componentDict = new Dictionary<Type, IComponent>();
    public AgentWho _who { get; private set; }
    protected virtual void Awake()
    {
        _componentDict = GetComponentsInChildren<IComponent>().ToDictionary(compo => compo.GetType());
        InitializeComponnents();
    }

    protected void SetWho(AgentWho who)
    {
        _who = who;
    }

    protected virtual void InitializeComponnents()
    {
        foreach (IComponent compo in _componentDict.Values)
        {
            compo.Initialize(this);
        }
    }

    public T GetCompo<T>() where T : IComponent
    {
        Type type = typeof(T);
        return (T)_componentDict.GetValueOrDefault(type);

    }
}
