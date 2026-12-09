using UnityEngine;

namespace DefaultNamespace
{
    public abstract class Wood : MonoBehaviour

    {
        [SerializeField] private ChemistryDescription desc;
        public bool IsFlammable { get; protected set; }
        public bool IsConductivity { get; protected set; }

        public bool isBurning;

        public ItemStateManager StateMachine { get; set; }
        public ItemIdleState IdleState { get; set; }
        public ItemBurningState BurningState { get; set; }

        protected virtual void Awake()
        {
            IsFlammable = desc.Flammable;
            IsConductivity = desc.Conductive;

            StateMachine = new ItemStateManager();
            IdleState = new ItemIdleState(this, StateMachine);
            BurningState = new ItemBurningState(this, StateMachine);
        }

        private void Start()
        {
            StateMachine.Initialize(IdleState);
        }

        private void Update()
        {
            StateMachine.CurrentItemState.UpdateState();
        }
    }
}