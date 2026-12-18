using System;
using TMPro;
using UnityEngine;

public class Cookie : MonoBehaviour , IInteractable
{
    public static event Action GetCookie;

    public void Interact()
    {
        GetCookie?.Invoke();
        gameObject.SetActive(false);
        Debug.Log("Интеракт в куки сработал");
    }

}
