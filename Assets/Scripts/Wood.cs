using System.Collections;
using UnityEngine;

namespace DefaultNamespace
{
    [RequireComponent(typeof(Rigidbody))]
    public abstract class Wood : MaterialDesc

    {
        // public GameObject firePrefab;

        protected override void Awake()
        {
            base.Awake();
            IsFlammable = Desc.Flammable;
            IsConductivity = Desc.Conductive;
        }
    }
}