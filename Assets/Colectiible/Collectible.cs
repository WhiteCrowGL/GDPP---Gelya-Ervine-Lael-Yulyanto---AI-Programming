using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collectible : MonoBehaviour
{
    [SerializeField]
    public CollectibleType CollectibleType;
    public Action<Collectible> OnGet;

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            if (OnGet != null)
            {
                OnGet?.Invoke(this);
            }
        }
    }
}
