namespace DefaultNamespace
{
    public class Tree : Wood
    {
        public ItemStateManager StateMachine { get; set; }
        public ItemIdleState IdleState { get; set; }
        public ItemBurningState BurningState { get; set; }

        private void Awake()
        {
            StateMachine = new ItemStateManager();
            IdleState = new ItemIdleState(this, StateMachine);
            BurningState = new ItemBurningState(this, StateMachine);
        }

        private void Start()
        {
            StateMachine.Initialize(IdleState);
        }
    }
}