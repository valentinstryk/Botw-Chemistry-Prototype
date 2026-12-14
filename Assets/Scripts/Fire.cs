using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

namespace DefaultNamespace
{
    public class Fire : MonoBehaviour
    {
        [SerializeField] private float range;
        [SerializeField] private bool isWoodenEntry;
        [SerializeField] private bool stopFire = false;
        private bool _isCoroutineRunning = false;

        //[SerializeField] private Transform firePoint;
        //[SerializeField] private float damage;


        void Awake()
        {
            range = 1.79f;
        }


        void OnTriggerStay(Collider other)
        {
            if (!other.GetComponentInParent<MaterialDesc>()) return;
            if (stopFire || _isCoroutineRunning || !other.GetComponentInParent<MaterialDesc>().IsFlammable) return;
            StartCoroutine(IgniteRoutine(other.GetComponentInParent<MaterialDesc>()));
        }

        void OnTriggerExit(Collider other)
        {
            if (!other.GetComponentInParent<MaterialDesc>()) return;
            if (!other.GetComponentInParent<MaterialDesc>().IsFlammable) return;
            StopCoroutine(IgniteRoutine(other.GetComponentInParent<MaterialDesc>()));
        }

        void StopFire(MaterialDesc material)
        {
            if (!material.IsFlammable) return;
            stopFire = true;
        }

        IEnumerator IgniteRoutine(MaterialDesc material)
        {
            if (stopFire) yield break;
            _isCoroutineRunning = true;
            yield return new WaitForSeconds(2f);

            material.isBurning = true;
        }

        void OnEnable() => Water.StopCoroutine += StopFire;
        void OnDisable() => Water.StopCoroutine -= StopFire;
    }
}