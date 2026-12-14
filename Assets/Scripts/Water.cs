using System;
using UnityEngine;

namespace DefaultNamespace
{
    public class Water : MonoBehaviour
    {
        public static event Action<Wood> StopCoroutine;

        void OnTriggerEnter(Collider other)
        {
            if (!other.GetComponent<Wood>()) return;
            other.GetComponent<Wood>().isBurning = false;
            StopCoroutine?.Invoke(other.GetComponent<Wood>());
        }
    }
}