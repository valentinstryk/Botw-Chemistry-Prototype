using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;


namespace DefaultNamespace
{
    public class Water : MonoBehaviour
    {
        void OnTriggerStay(Collider other)
        {
            var material = other.GetComponentInParent<MaterialDesc>();
            if (other.CompareTag("Fire"))
            {
                Debug.Log("TRUE");
                Destroy(other.gameObject);
            }

            if (material == null)

                return;

            Destroy(material.GetComponent<Fire>());
        }
    }
}