using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

namespace DefaultNamespace
{
    public class Fire : MonoBehaviour
    {
        [SerializeField] private float range;
        [SerializeField] private float damage;
        [SerializeField] private LayerMask targetMask;

        void OnTriggerEnter(Collider other)
        {
            if (!other.GetComponentInParent<Wood>()) return;
            Debug.Log("Поджог начался");
            StartCoroutine(IgniteRoutine(other.GetComponentInParent<Wood>()));
        }

        void OnTriggerExit(Collider other)
        {
            if (!other.GetComponentInParent<Wood>()) return;
            Debug.Log("Поджог закончили");
            StopAllCoroutines();
        }

        void OnDrawGizmos()
        {
            Gizmos.DrawWireSphere(transform.position, range);
        }


        IEnumerator IgniteRoutine(Wood wood)
        {
            yield return new WaitForSeconds(2f);
            wood.isBurning = true;
        }
    }
}