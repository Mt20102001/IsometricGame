using System.Collections.Generic;
using TunDeThuong;
using UnityEngine;

public class ControllersManager : MonoBehaviour
{
    private List<BaseManager> managers = new List<BaseManager>();

    public bool IsInitialized { get; private set; }

    void Awake()
    {
        if (managers == null)
            managers = new List<BaseManager>();

        foreach (BaseManager manager in this.gameObject.GetComponentsInChildren<BaseManager>(true))
        {
            manager.Initialize();
            managers.Add(manager);
        }

        IsInitialized = true;
    }


    void Update()
    {
        if (!IsInitialized)
            return;

        if (managers.Count <= 0)
            return;

        foreach (var manager in managers)
        {
            manager.CustomUpdate(Time.deltaTime);
        }
    }
}
