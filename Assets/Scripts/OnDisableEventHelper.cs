using System;
using UnityEngine;

public class OnDisableEventHelper : MonoBehaviour 
{
    public static event Action<OnDisableEventHelper> OnCustomDisabled;

    private void OnDisable()
    {
        OnCustomDisabled?.Invoke(this);
    }
}
