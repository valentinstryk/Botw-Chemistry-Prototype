using System.Collections;
using UnityEngine;

namespace DefaultNamespace
{
    [RequireComponent(typeof(Rigidbody))]
    public abstract class Wood : MaterialDesc

    {
        public ItemStateManager StateMachine { get; private set; }
        public ItemIdleState IdleState { get; private set; }
        public ItemBurningState BurningState { get; private set; }

        // public GameObject firePrefab;

        protected virtual void Awake()
        {
            IsFlammable = Desc.Flammable;
            IsConductivity = Desc.Conductive;

            StateMachine = gameObject.AddComponent<ItemStateManager>();
            IdleState = new ItemIdleState(this, StateMachine);
            BurningState = new ItemBurningState(this, StateMachine);
        }
    }
}