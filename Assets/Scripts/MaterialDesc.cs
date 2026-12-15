using UnityEngine;

namespace DefaultNamespace
{
    public abstract class MaterialDesc : MonoBehaviour
    {
        [field: SerializeField] public ChemistryDescription Desc { get; protected set; }
        //   [field: SerializeField] public GameObject BurnTrigger { get; protected set; }
        [field: SerializeField] public bool IsFlammable { get; protected set; }
        [field: SerializeField] public bool IsConductivity { get; protected set; }

        public ItemStateManager StateMachine { get; private set; }
        public ItemIdleState IdleState { get; private set; }
        public ItemBurningState BurningState { get; private set; }

        public bool isBurning;

        protected virtual void Awake()
        {
            StateMachine = gameObject.AddComponent<ItemStateManager>();
            IdleState = new ItemIdleState(this, StateMachine);
            BurningState = new ItemBurningState(this, StateMachine);
        }

        public virtual bool IsMaterialBurning()
        {
            return GetComponentInParent<Fire>() != null;
        }
    }
}