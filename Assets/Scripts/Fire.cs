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
            stopFire = false;
            _isCoroutineRunning = false;
            range = 1.79f;
        }


        void OnTriggerStay(Collider other)
        {
            var material = other.GetComponentInParent<MaterialDesc>();
            if (material == null || !material.IsFlammable || material.IsMaterialBurning() ||
                _isCoroutineRunning) return;
            StartCoroutine(IgniteRoutine(material));
        }

        void OnTriggerExit(Collider other)
        {
            var material = other.GetComponentInParent<MaterialDesc>();
            if (material == null || !material.IsFlammable || !material.IsMaterialBurning()) return;
            StopCoroutine(IgniteRoutine(material));
        }

        /* void StopFire(MaterialDesc material)
         {
             StartCoroutine(StopFireRoutine(material));
         }

         /*  IEnumerator StopFireRoutine(MaterialDesc material)
           {
               if (!material.IsFlammable) yield break;
               stopFire = true;
               yield return new WaitForSeconds(2f);
               _isCoroutineRunning = false;
               stopFire = false;
           }

   */
        IEnumerator IgniteRoutine(MaterialDesc material)
        {
            if (stopFire || material.IsMaterialBurning()) yield break;
            _isCoroutineRunning = true;
            yield return new WaitForSeconds(1.2f);

            material.AddComponent<Fire>();
        }

        // void OnEnable() => Water.StopCoroutine += StopFire;
        //void OnDisable() => Water.StopCoroutine -= StopFire;
    }
}